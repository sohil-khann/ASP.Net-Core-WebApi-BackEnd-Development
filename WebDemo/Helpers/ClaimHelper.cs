using System.Security.Claims;

namespace WebDemo.Helpers
{
    public static class ClaimHelper
    {
        public static int GetUserId(ClaimsPrincipal user)
        {
            string? userIdValue = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdValue))
            {
                return 0;
            }

            return int.Parse(userIdValue);
        }
    }
}
