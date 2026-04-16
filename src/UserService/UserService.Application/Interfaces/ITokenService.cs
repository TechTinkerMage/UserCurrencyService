namespace UserService.Application.Interfaces;

public interface ITokenService
{
    (string Token, string Jti, DateTime ExpiresAt) GenerateToken(int userId, string userName);
}
