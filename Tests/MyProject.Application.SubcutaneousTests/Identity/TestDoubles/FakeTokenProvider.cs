namespace MyProject.Application.SubcutaneousTests.Identity.TestDoubles;

using System.Security.Claims;
using MyProject.Application.Common.Interfaces;
using MyProject.Application.Features.Identity.Dtos;
using MyProject.Domain.Common.Results;

internal sealed class FakeTokenProvider : ITokenProvider
{
    public Result<TokenDto> TokenResult { get; set; } = new TokenDto
    {
        AccessToken = "access",
        RefreshToken = "refresh",
        ExpiresOnUtc = DateTime.UtcNow.AddMinutes(15)
    };

    public ClaimsPrincipal? Principal { get; set; }

    public Task<Result<TokenDto>> GenerateJwtTokenAsync(AppUserDto user, CancellationToken ct)
        => Task.FromResult(TokenResult);

    public ClaimsPrincipal? GetPrincipalFromExpiredToken(string ExpiredAccessToken)
        => Principal;
}
