using DevSphere.Shared.Infrastructure.Auth;
using Microsoft.Extensions.Configuration;

namespace DevSphere.Auth.Api.Services;

public class TokenService : JwtTokenService
{
    public TokenService(IConfiguration configuration) : base(configuration) { }
}
