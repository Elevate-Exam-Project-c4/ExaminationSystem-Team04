 using System.Security.Claims;

namespace exam_system.Common.User;

public class UserContext(IHttpContextAccessor httpContext) : IUserContext
{

    public CurrentUser? GetCurrentUser() 
    {
        var user = httpContext.HttpContext?.User;
        
        if (user == null || user.Identity == null || !user.Identity.IsAuthenticated)
        {
            return null;
        }

        var value = user.FindFirstValue(ClaimTypes.NameIdentifier);

        return  Guid.TryParse(value , out var userId) && userId != Guid.Empty
             ? new CurrentUser(userId) : null;

    }
}

public interface IUserContext
{
    public CurrentUser? GetCurrentUser();
}
