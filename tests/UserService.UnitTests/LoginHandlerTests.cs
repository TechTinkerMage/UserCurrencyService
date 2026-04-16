using FluentAssertions;
using Moq;
using UserService.Application.Commands.Login;
using UserService.Application.Interfaces;
using UserService.Domain.Entities;
using UserService.Domain.Interfaces;
using Xunit;

namespace UserService.UnitTests;

public class LoginHandlerTests
{
    private readonly Mock<IUserRepository> _userRepoMock = new();
    private readonly Mock<IPasswordHasher> _hasherMock = new();
    private readonly Mock<ITokenService> _tokenServiceMock = new();
    private readonly LoginHandler _handler;

    public LoginHandlerTests()
    {
        _handler = new LoginHandler(
            _userRepoMock.Object,
            _hasherMock.Object,
            _tokenServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCredentials_ReturnsAuthResult()
    {
        var command = new LoginCommand(
            Name: "testuser",
            Password: "password123");
        var user = new User { Id = 1, Name = "testuser", PasswordHash = "hashed" };

        _userRepoMock
            .Setup(r => r.GetByNameAsync("testuser"))
            .ReturnsAsync(user);
        _hasherMock
            .Setup(h => h.Verify("password123", "hashed"))
            .Returns(true);
        _tokenServiceMock
            .Setup(t => t.GenerateToken(1, "testuser"))
            .Returns(("jwt_token", "jti_123", DateTime.UtcNow.AddHours(1)));

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Token.Should().Be("jwt_token");
        result.UserId.Should().Be(1);
    }

    [Fact]
    public async Task Handle_UserNotFound_ThrowsUnauthorized()
    {
        var command = new LoginCommand(
            Name: "unknown",
            Password: "password");

        _userRepoMock
            .Setup(r => r.GetByNameAsync("unknown"))
            .ReturnsAsync((User?)null);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task Handle_WrongPassword_ThrowsUnauthorized()
    {
        var command = new LoginCommand(
            Name: "testuser",
            Password: "wrongpassword");
        var user = new User { Id = 1, Name = "testuser", PasswordHash = "hashed" };

        _userRepoMock
            .Setup(r => r.GetByNameAsync("testuser"))
            .ReturnsAsync(user);
        _hasherMock
            .Setup(h => h.Verify("wrongpassword", "hashed"))
            .Returns(false);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }
}
