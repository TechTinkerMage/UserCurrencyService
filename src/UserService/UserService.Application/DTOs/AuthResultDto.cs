namespace UserService.Application.DTOs;

public record AuthResultDto(
    string Token,
    int UserId,
    string UserName);
