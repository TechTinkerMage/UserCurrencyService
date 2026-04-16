using MediatR;
using UserService.Application.DTOs;
using UserService.Application.Interfaces;
using UserService.Domain.Entities;
using UserService.Domain.Interfaces;

namespace UserService.Application.Commands.Register;

public record RegisterCommand(
    string Name,
    string Password) : IRequest<AuthResultDto>;

public class RegisterHandler : IRequestHandler<RegisterCommand, AuthResultDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public RegisterHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<AuthResultDto> Handle(
        RegisterCommand request,
        CancellationToken cancellationToken)
    {
        var existing = await _userRepository.GetByNameAsync(request.Name);
        if (existing != null)
            throw new InvalidOperationException("User with this name already exists");

        var user = new User
        {
            Name = request.Name,
            PasswordHash = _passwordHasher.Hash(request.Password)
        };

        user = await _userRepository.CreateAsync(user);
        var (token, _, _) = _tokenService.GenerateToken(user.Id, user.Name);

        return new AuthResultDto(
            Token: token,
            UserId: user.Id,
            UserName: user.Name);
    }
}
