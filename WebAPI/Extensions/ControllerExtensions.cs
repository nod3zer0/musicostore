using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace MusicoStore.Extensions;

public static class ControllerExtensions
{
    public static int? GetActorUserId(this ControllerBase controller)
    {
        if (controller?.User?.Identity?.IsAuthenticated != true)
        {
            return null;
        }

        var userIdStr = controller.User.FindFirstValue(ClaimTypes.NameIdentifier);

        return int.TryParse(userIdStr, out var userId)
            ? userId
            : null;
    }
}
