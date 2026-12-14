using exam_system.Domain.Entities.Identity;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace exam_system.Common.Interfaces.JWTService
{
    public interface IJwtService
    {
        string GenerateAccessToken(ApplicationUser user);
    }
}
