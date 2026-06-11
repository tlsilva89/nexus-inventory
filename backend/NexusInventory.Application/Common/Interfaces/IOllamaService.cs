namespace NexusInventory.Application.Common.Interfaces;

public interface IOllamaService
{
    Task<string> AskAsync(string question, CancellationToken cancellationToken = default);
}
