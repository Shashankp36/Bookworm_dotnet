using Bookworm.Model;

using Bookworm.Services;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace Bookworm.Configuration
{
    public class SessionUserProvider
    {
        private readonly IUserService _userService;
        public SessionUserProvider(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<User?> GetCurrentUserAsync(HttpContext http)
        {
            var userEmail = http.User.FindFirstValue(ClaimTypes.Name)
                            ?? http.User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (string.IsNullOrEmpty(userEmail)) return null;
            return await _userService.GetUserByEmailAsync(userEmail);
        }
    }
}
