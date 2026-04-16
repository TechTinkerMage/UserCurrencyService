using MediatR;
using UserService.Domain.Interfaces;

namespace UserService.Application.Commands.Logout;

public record LogoutCommand(
    string Jti,
    DateTime ExpiresAt) : IRequest<Unit>;

public class LogoutHandler : IRequestHandler<LogoutCommand, Unit>
{
    private readonly IRevokedTokenRepository _revokedTokenRepository;

    public LogoutHandler(IRevokedTokenRepository revokedTokenRepository)
    {
        _revokedTokenRepository = revokedTokenRepository;
    }

    public async Task<Unit> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        await _revokedTokenRepository.AddAsync(request.Jti, request.ExpiresAt);
        return Unit.Value;
    }
}
