using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NexusInventory.Application.Common.Interfaces;
using NexusInventory.Infrastructure.Persistence.Context;

namespace NexusInventory.Infrastructure.ExternalServices.Ollama;

public partial class OllamaService(
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration,
    DapperContext dapperContext,
    ILogger<OllamaService> logger
) : IOllamaService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private const string SystemPrompt = """
        Você é um assistente de dados para o sistema NexusInventory.
        Responda perguntas sobre os dados gerando consultas SQL MySQL seguras e apresentando os resultados.

        SCHEMA DO BANCO:
        - users(id, username, full_name, role, is_active, created_at)
        - inventory_items(id, name, category[TOOL|CHEMICAL|CONSUMABLE], unit, quantity, minimum_stock, location, is_active)
        - inventory_movements(id, movement_type[ENTRY|EXIT], reason[PURCHASE|LOAN|CONSUMPTION|RETURN|ADJUSTMENT], performed_by, performed_at)
        - movement_items(id, movement_id, item_id, quantity, unit_cost, borrower_name, expected_return_at, returned_at)

        VIEWS DISPONÍVEIS (prefira usá-las):
        - vw_current_balance: id, name, category, unit, current_quantity, minimum_stock, location, stock_status[OK|LOW_STOCK|OUT_OF_STOCK], last_updated
        - vw_movement_report: movement_id, movement_type, reason, performed_at, performed_by, performed_by_name, item_id, item_name, category, quantity, unit, unit_cost, borrower_name, expected_return_at, returned_at
        - vw_tool_loans_open: movement_item_id, tool_name, quantity, borrower_name, expected_return_at, loaned_at, loaned_by, overdue_days
        - vw_most_used_tools: tool_name, total_exits, total_quantity_out, last_exit_at (mês atual)

        REGRAS OBRIGATÓRIAS:
        1. Gere SOMENTE SELECT. NUNCA gere INSERT, UPDATE, DELETE, DROP, ALTER, TRUNCATE, CREATE.
        2. Sempre coloque LIMIT 100 nas queries para evitar sobrecarga.
        3. Responda SEMPRE em português brasileiro.
        4. Use o formato exato abaixo — sem texto fora dele:

        SQL: <sua query sql aqui>
        RESPOSTA: <resposta humanizada e amigável em português>
        """;

    public async Task<string> AskAsync(string question, CancellationToken cancellationToken = default)
    {
        var settings = configuration.GetSection("OllamaSettings");
        var baseUrl  = settings["BaseUrl"]!;
        var model    = settings["Model"]!;
        var timeout  = int.Parse(settings["TimeoutSeconds"] ?? "120");

        try
        {
            var rawResponse = await CallOllamaStreamingAsync(baseUrl, model, question, timeout, cancellationToken);
            var sql         = ExtractSql(rawResponse);

            if (string.IsNullOrWhiteSpace(sql) || !IsSafeSelect(sql))
                return ExtractResposta(rawResponse) ?? "Não foi possível gerar uma consulta para esta pergunta.";

            var results = await ExecuteSelectAsync(sql);

            if (!results.Any())
                return "Não foram encontrados dados para esta consulta.";

            return await FormatResultsStreamingAsync(baseUrl, model, question, results, timeout, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro no OllamaService ao processar: {Question}", question);
            return "Ocorreu um erro ao processar sua pergunta. Tente novamente.";
        }
    }

    private async Task<string> CallOllamaStreamingAsync(
        string baseUrl, string model, string userMessage,
        int timeoutSeconds, CancellationToken ct)
    {
        var client = httpClientFactory.CreateClient("Ollama");
        client.Timeout = TimeSpan.FromSeconds(timeoutSeconds);

        var payload = new OllamaChatRequest(model,
        [
            new OllamaMessage("system", SystemPrompt),
            new OllamaMessage("user",   userMessage)
        ]);

        var json = JsonSerializer.Serialize(payload);
        using var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
        using var req  = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/api/chat") { Content = httpContent };
        using var resp = await client.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);
        resp.EnsureSuccessStatusCode();

        return await ReadNdjsonAsync(resp, ct);
    }

    private async Task<IEnumerable<dynamic>> ExecuteSelectAsync(string sql)
    {
        using var conn = dapperContext.CreateConnection();
        return await conn.QueryAsync(sql);
    }

    private async Task<string> FormatResultsStreamingAsync(
        string baseUrl, string model, string originalQuestion,
        IEnumerable<dynamic> results, int timeout, CancellationToken ct)
    {
        var resultJson = JsonSerializer.Serialize(results);
        var prompt = $"""
            Pergunta original: {originalQuestion}

            Resultados da consulta (JSON):
            {resultJson}

            Apresente esses resultados em português brasileiro de forma clara e amigável.
            Se for uma lista, use bullet points. Se for um único valor, responda diretamente.
            Não mencione SQL ou termos técnicos de banco de dados.
            """;

        var client = httpClientFactory.CreateClient("Ollama");
        client.Timeout = TimeSpan.FromSeconds(timeout);

        var payload = new OllamaChatRequest(model, [new OllamaMessage("user", prompt)]);
        var json    = JsonSerializer.Serialize(payload);
        using var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
        using var req  = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/api/chat") { Content = httpContent };
        using var resp = await client.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);
        resp.EnsureSuccessStatusCode();

        return await ReadNdjsonAsync(resp, ct);
    }

    // Reads Ollama NDJSON stream (stream:true) — concatenates all content tokens
    private static async Task<string> ReadNdjsonAsync(HttpResponseMessage response, CancellationToken ct)
    {
        var sb = new StringBuilder();
        await using var stream = await response.Content.ReadAsStreamAsync(ct);
        using var reader = new StreamReader(stream);

        while (await reader.ReadLineAsync(ct) is { } line)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var chunk = JsonSerializer.Deserialize<OllamaChatResponse>(line, JsonOptions);
            if (chunk?.Message?.Content is { Length: > 0 } content)
                sb.Append(content);
        }

        return sb.ToString();
    }

    private static string ExtractSql(string response)
    {
        var match = SqlBlockRegex().Match(response);
        return match.Success ? match.Groups[1].Value.Trim().Trim('`') : string.Empty;
    }

    private static string? ExtractResposta(string response)
    {
        var match = RespostaBlockRegex().Match(response);
        return match.Success ? match.Groups[1].Value.Trim() : null;
    }

    private static bool IsSafeSelect(string sql)
    {
        var upper    = sql.Trim().ToUpperInvariant();
        if (!upper.StartsWith("SELECT") && !upper.StartsWith("WITH")) return false;

        var forbidden = new[] { "INSERT", "UPDATE", "DELETE", "DROP", "ALTER", "TRUNCATE", "CREATE", "EXEC", "EXECUTE" };
        return !forbidden.Any(kw => upper.Contains(kw));
    }

    [GeneratedRegex(@"SQL:\s*(.*?)(?=RESPOSTA:|$)", RegexOptions.Singleline | RegexOptions.IgnoreCase)]
    private static partial Regex SqlBlockRegex();

    [GeneratedRegex(@"RESPOSTA:\s*(.*?)$", RegexOptions.Singleline | RegexOptions.IgnoreCase)]
    private static partial Regex RespostaBlockRegex();
}
