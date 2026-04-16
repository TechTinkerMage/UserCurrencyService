using FluentAssertions;
using Moq;
using UserService.Application.Commands.Register;
using UserService.Application.Interfaces;
using UserService.Domain.Entities;
using UserService.Domain.Interfaces;
using Xunit;

namespace UserService.UnitTests;

public class RegisterHandlerTests
{
    private readonly Mock<IUserRepository> _userRepoMock = new();
    private readonly Mock<IPasswordHasher> _hasherMock = new();
    private readonly Mock<ITokenService> _tokenServiceMock = new();
    private readonly RegisterHandler _handler;

    public RegisterHandlerTests()
    {
        _handler = new RegisterHandler(
            _userRepoMock.Object,
            _hasherMock.Object,
            _tokenServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ValidRequest_ReturnsAuthResult()
    {
        var command = new RegisterCommand(
            Name: "testuser",
            Password: "password123");

        _userRepoMock
            .Setup(r => r.GetByNameAsync("testuser"))
            .ReturnsAsync((User?)null);
        _hasherMock
            .Setup(h => h.Hash("password123"))
            .Returns("hashed_password");
        _userRepoMock
            .Setup(r => r.CreateAsync(It.IsAny<User>()))
            .ReturnsAsync((User u) => { u.Id = 1; return u; });
        _tokenServiceMock
            .Setup(t => t.GenerateToken(1, "testuser"))
            .Returns(("jwt_token", "jti_123", DateTime.UtcNow.AddHours(1)));

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Token.Should().Be("jwt_token");
        result.UserId.Should().Be(1);
        result.UserName.Should().Be("testuser");
    }

    [Fact]
    public async Task Handle_UserAlreadyExists_ThrowsInvalidOperation()
    {
        var command = new RegisterCommand(
            Name: "existinguser",
            Password: "password123");

        _userRepoMock
            .Setup(r => r.GetByNameAsync("existinguser"))
            .ReturnsAsync(new User { Id = 1, Name = "existinguser" });

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*already exists*");
    }

    [Fact]
    public async Task Handle_ValidRequest_HashesPassword()
    {
        var command = new RegisterCommand(
            Name: "newuser",
            Password: "mypassword");

        _userRepoMock
            .Setup(r => r.GetByNameAsync("newuser"))
            .ReturnsAsync((User?)null);
        _hasherMock
            .Setup(h => h.Hash("mypassword"))
            .Returns("hashed");
        _userRepoMock
            .Setup(r => r.CreateAsync(It.IsAny<User>()))
            .ReturnsAsync((User u) => { u.Id = 2; return u; });
        _tokenServiceMock
            .Setup(t => t.GenerateToken(2, "newuser"))
            .Returns(("token", "jti", DateTime.UtcNow.AddHours(1)));

        await _handler.Handle(command, CancellationToken.None);

        _hasherMock.Verify(
            h => h.Hash("mypassword"),
            Times.Once);
        _userRepoMock.Verify(
            r => r.CreateAsync(It.Is<User>(u => u.PasswordHash == "hashed")),
            Times.Once);
    }
}
