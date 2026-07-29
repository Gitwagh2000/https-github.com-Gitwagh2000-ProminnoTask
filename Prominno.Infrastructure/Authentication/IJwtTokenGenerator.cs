using Prominno.Domain.Entities;

namespace Prominno.Infrastructure.Authentication
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(User user);
    }
}

