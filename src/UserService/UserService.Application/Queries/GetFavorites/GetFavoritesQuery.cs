using MediatR;
using UserService.Domain.Entities;
using UserService.Domain.Interfaces;

namespace UserService.Application.Queries.GetFavorites;

public record GetFavoritesQuery(int UserId) : IRequest<List<int>>;

public class GetFavoritesHandler : IRequestHandler<GetFavoritesQuery, List<int>>
{
    private readonly IUserRepository _userRepository;

    public GetFavoritesHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<List<int>> Handle(
        GetFavoritesQuery request,
        CancellationToken cancellationToken)
    {
        var favorites = await _userRepository.GetFavoritesAsync(request.UserId);
        return favorites
            .Select(f => f.CurrencyId)
            .ToList();
    }
}
