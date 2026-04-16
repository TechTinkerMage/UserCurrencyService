using MediatR;
using UserService.Domain.Interfaces;

namespace UserService.Application.Commands.RemoveFavorite;

public record RemoveFavoriteCommand(
    int UserId,
    int CurrencyId) : IRequest<Unit>;

public class RemoveFavoriteHandler : IRequestHandler<RemoveFavoriteCommand, Unit>
{
    private readonly IUserRepository _userRepository;

    public RemoveFavoriteHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Unit> Handle(RemoveFavoriteCommand request, CancellationToken cancellationToken)
    {
        await _userRepository.RemoveFavoriteAsync(request.UserId, request.CurrencyId);
        return Unit.Value;
    }
}
