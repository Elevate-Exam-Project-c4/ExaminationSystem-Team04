using Org.BouncyCastle.Tls;
using System.Security.Claims;

namespace exam_system.Common.User;

public class UserContext(IHttpContextAccessor httpContext) : IUserContext
{

    public CurrentUser? GetCurrentUser() 
    {
        var user = httpContext?.HttpContext?.User;
        if (user == null)
        {
            throw new InvalidOperationException("user context is not present");

        }
        if (user.Identity == null || !user.Identity.IsAuthenticated)
        {
            return null;
        }

        var value = user.FindFirst(x => x.Type == ClaimTypes.NameIdentifier)!.Value;

        if(!Guid.TryParse(value,out var userId))
        {
            throw new UnauthorizedAccessException("Invalid user id claim.");
        }

        return new CurrentUser(userId);

    }
}

public interface IUserContext
{
    public CurrentUser? GetCurrentUser();
}
