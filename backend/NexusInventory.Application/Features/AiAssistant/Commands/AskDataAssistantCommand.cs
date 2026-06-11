using MediatR;
using NexusInventory.Application.Common.Interfaces;
using NexusInventory.Application.DTOs.Reports;

namespace NexusInventory.Application.Features.AiAssistant.Commands;

public record AskDataAssistantCommand(string Question) : IRequest<AiChatResponse>;

public class AskDataAssistantCommandHandler(IOllamaService ollamaService)
    : IRequestHandler<AskDataAssistantCommand, AiChatResponse>
{
    public async Task<AiChatResponse> Handle(
        AskDataAssistantCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
            return new AiChatResponse("Por favor, faça uma pergunta.", false);

        var answer = await ollamaService.AskAsync(request.Question, cancellationToken);

        return new AiChatResponse(answer, true);
    }
}
