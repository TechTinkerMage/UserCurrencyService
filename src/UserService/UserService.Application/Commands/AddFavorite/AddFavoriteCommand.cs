using MediatR;
using UserService.Domain.Interfaces;

namespace UserService.Application.Commands.AddFavorite;

public record AddFavoriteCommand(
    int UserId,
    int CurrencyId) : IRequest<Unit>;

public class AddFavoriteHandler : IRequestHandler<AddFavoriteCommand, Unit>
{
    private readonly IUserRepository _userRepository;

    public AddFavoriteHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Unit> Handle(AddFavoriteCommand request, CancellationToken cancellationToken)
    {
        await _userRepository.AddFavoriteAsync(request.UserId, request.CurrencyId);
        return Unit.Value;
    }
}
