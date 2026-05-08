using Microsoft.AspNetCore.Authorization;

namespace Kahya.Infrastructure.Authorization;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class HasPermissionAttribute : AuthorizeAttribute
{
    private const string PermissionPrefix = "Permission:";

    public HasPermissionAttribute(string permission)
        : base($"{PermissionPrefix}{permission}")
    {
    }
}
