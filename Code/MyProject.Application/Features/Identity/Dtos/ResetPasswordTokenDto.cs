namespace MyProject.Application.Features.Identity.Dtos;

public record ResetPasswordTokenDto(
    string Email,
    string EncoddedToken);