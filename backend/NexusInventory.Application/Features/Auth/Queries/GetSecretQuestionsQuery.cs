using MediatR;
using NexusInventory.Application.Common.Exceptions;
using NexusInventory.Application.DTOs.Auth;
using NexusInventory.Domain.Interfaces;

namespace NexusInventory.Application.Features.Auth.Queries;

public record GetSecretQuestionsQuery(string Username) : IRequest<IEnumerable<SecretQuestionDto>>;

public class GetSecretQuestionsQueryHandler(IUserRepository userRepository)
    : IRequestHandler<GetSecretQuestionsQuery, IEnumerable<SecretQuestionDto>>
{
    public async Task<IEnumerable<SecretQuestionDto>> Handle(
        GetSecretQuestionsQuery request,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByUsernameAsync(request.Username)
            ?? throw new NotFoundException("Usuário", request.Username);

        var questions = await userRepository.GetRandomQuestionsForUserAsync(user.Id, count: 1);

        return questions.Select(q => new SecretQuestionDto(q.Id, q.Question));
    }
}
