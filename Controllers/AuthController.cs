using Bookworm.Dto;
using Bookworm.Model;
using Bookworm.Security;
using Bookworm.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Bookworm.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IShelfService _shelfService;
        private readonly ICartService _cartService;
        private readonly IRentalService _rentalService;
        private readonly IJwtService _jwtService;
        // your custom interface
        private readonly IPasswordHasher _passwordHasher;
        public AuthController(
            IUserService userService,
            IShelfService shelfService,
            ICartService cartService,
            IRentalService rentalService,
            IJwtService jwtService,
            IPasswordHasher passwordHasher
        )
        {
            _userService = userService;
            _shelfService = shelfService;
            _cartService = cartService;
            _rentalService = rentalService;
            _jwtService = jwtService;
            _passwordHasher = passwordHasher;
        }

        // ---------- SIGN UP ----------
        [HttpPost("signup")]
        public async Task<IActionResult> Signup([FromBody] User user)
        {
            if (await _userService.ExistsByEmailAsync(user.UserEmail))
                return BadRequest(new { message = "Email already exists" });

            if (await _userService.ExistsByPhoneAsync(user.UserPhone))
                return BadRequest(new { message = "Phone already exists" });

            if (string.IsNullOrEmpty(user.Role.ToString()))
                user.Role = Role.USER;

            user.UserPassword = _passwordHasher.HashPassword(user.UserPassword);
            var savedUser = await _userService.CreateUserAsync(user);

            await _shelfService.CreateOrUpdateShelfAsync(new Shelf { UserId = savedUser.UserId });
            await _cartService.SaveCartAsync(new Cart { UserId = savedUser.UserId });

            return Ok(new { message = "User registered successfully with shelf and cart" });
        }

        // ---------- LOGIN ----------
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDTO request)
        {
            Console.WriteLine("hellooooo");
            var user = await _userService.GetUserByEmailAsync(request.Email);
            if (user == null || !_passwordHasher.VerifyPassword(user.UserPassword, request.Password))
                return Unauthorized(new { message = "Invalid email or password" });

            var accessToken = _jwtService.GenerateAccessToken(user.UserEmail, user.Role.ToString());
            var refreshToken = _jwtService.GenerateRefreshToken(user.UserEmail);

            Console.WriteLine("start");
            await _rentalService.CheckExpiryAsync(user);
            Console.WriteLine("end");

            return Ok(new
            {
                message = "Login successful",
                accessToken,
                refreshToken,
                role = user.Role
            });
        }

        // ---------- REFRESH TOKEN ----------
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromQuery] string refreshToken)
        {
            var principal = _jwtService.ValidateToken(refreshToken, validateLifetime: true);
            if (principal == null || principal.FindFirst("typ")?.Value != "refresh")
                return Unauthorized(new { message = "Invalid or expired refresh token" });

            var email = principal.Identity?.Name ?? principal.FindFirst("sub")?.Value;
            if (string.IsNullOrEmpty(email))
                return Unauthorized(new { message = "Invalid token" });

            var user = await _userService.GetUserByEmailAsync(email);
            if (user == null)
                return Unauthorized(new { message = "User not found" });

            var newAccessToken = _jwtService.GenerateAccessToken(email, user.Role.ToString());

            return Ok(new
            {
                accessToken = newAccessToken,
                role = user.Role
            });
        }

        // ---------- LOGOUT ----------
        [Authorize]
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            // In JWT-based auth, client deletes token. Server doesn't invalidate unless you implement blacklist.
            return Ok(new { message = "Logout successful. Please delete your token on the client side." });
        }
    }
}
