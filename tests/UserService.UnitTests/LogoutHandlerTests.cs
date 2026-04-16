using FluentAssertions;
using MediatR;
using Moq;
using UserService.Application.Commands.Logout;
using UserService.Domain.Interfaces;
using Xunit;

namespace UserService.UnitTests;

public class LogoutHandlerTests
{
    private readonly Mock<IRevokedTokenRepository> _revokedTokenRepoMock = new();
    private readonly LogoutHandler _handler;

    public LogoutHandlerTests()
    {
        _handler = new LogoutHandler(_revokedTokenRepoMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_RevokesToken()
    {
        var expiresAt = DateTime.UtcNow.AddHours(1);
        var command = new LogoutCommand(
            Jti: "jti_123",
            ExpiresAt: expiresAt);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().Be(Unit.Value);
        _revokedTokenRepoMock.Verify(
            r => r.AddAsync("jti_123", expiresAt),
            Times.Once);
    }

    [Fact]
    public async Task Handle_MultipleCalls_RevokesEachToken()
    {
        var command1 = new LogoutCommand(
            Jti: "jti_1",
            ExpiresAt: DateTime.UtcNow.AddHours(1));
        var command2 = new LogoutCommand(
            Jti: "jti_2",
            ExpiresAt: DateTime.UtcNow.AddHours(2));

        await _handler.Handle(command1, CancellationToken.None);
        await _handler.Handle(command2, CancellationToken.None);

        _revokedTokenRepoMock.Verify(
            r => r.AddAsync("jti_1", It.IsAny<DateTime>()),
            Times.Once);
        _revokedTokenRepoMock.Verify(
            r => r.AddAsync("jti_2", It.IsAny<DateTime>()),
            Times.Once);
    }
}
