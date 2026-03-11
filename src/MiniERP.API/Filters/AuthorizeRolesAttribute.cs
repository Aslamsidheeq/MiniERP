using Microsoft.AspNetCore.Authorization;

namespace MiniERP.API.Filters;

public sealed class AuthorizeRolesAttribute : AuthorizeAttribute
{
    public AuthorizeRolesAttribute(params string[] roles)
    {
        Roles = string.Join(',', roles);
    }
}
