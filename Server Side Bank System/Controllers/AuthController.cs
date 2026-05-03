using BankSystem;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Server_Side_Bank_System.DTOs.Auth;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Reflection.PortableExecutable;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Server_Side_Bank_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : Controller
    {

        // this is for logging purposes only, we will log to the database in the central method
        private readonly ILogger<AuthController> _logger;

        public AuthController(ILogger<AuthController> logger)
        {
            _logger = logger;
        }

        // ===============================
        // CENTRAL LOGGING METHOD
        // ===============================
        private void LogToDb(int? userId, string level, string message, string action)
        {
            var log = new BankSystem.Logs
            {
                UserID = userId ?? 0,
                Level = level,
                Message = message,
                Action = action,
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                RequestPath = HttpContext.Request.Path,
                StatusCode = HttpContext.Response?.StatusCode ?? 0,
                CreatedAt = DateTime.UtcNow
            };

            log.AddNewLog();
        }

      

        // ===============================
        // LOGIN
        // ===============================
        [HttpPost("login")]
        [EnableRateLimiting("AuthLimiter")]
        public IActionResult Login([FromBody] LoginRequestForm request)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            var userDto = BankSystem.User.GetAll()
                .Find(s => s.Email == request.Email);

            // ❌ Email not found
            if (userDto == null)
            {
                _logger.LogWarning("Login failed (email not found). Email={Email}, IP={IP}", request.Email, ip);

                LogToDb(
                    0,
                    "Warning",
                    $"Login failed (email not found). Email={request.Email}, IP={ip}",
                    "Login"
                );

                return Unauthorized("Invalid credentials");
            }

            var user = BankSystem.User.GetById(userDto.Id);

            if (user == null)
            {
                _logger.LogWarning("Login failed (user not found by ID). Email={Email}, IP={IP}", request.Email, ip);

                LogToDb(
                    0,
                    "Warning",
                    $"Login failed (user not found by ID). Email={request.Email}, IP={ip}",
                    "Login"
                );

                return Unauthorized("Invalid credentials");
            }

            // ❌ Wrong password
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                _logger.LogWarning("Login failed (bad password). Email={Email}, IP={IP}", request.Email, ip);

                LogToDb(
                    user.Id,
                    "Warning",
                    "Login failed (bad password)",
                    "Login"
                );


          
              

                return Unauthorized("Invalid credentials");
            }

            // ===============================
            // SUCCESS LOGIN
            // ===============================
            var accessToken = GenerateAccessToken(user);
            var refreshToken = GenerateRefreshToken();
            var hash = BCrypt.Net.BCrypt.HashPassword(refreshToken);

            BankDataLayer.RefreshTokenDto.RefreshTokenData.Add(

                user.Id,
                hash,
                DateTime.UtcNow.AddDays(7)

            );

            return Ok(new TokenResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            });
        }

        // ===============================
        // REFRESH TOKEN
        // ===============================
        [HttpPost("refresh")]
        [EnableRateLimiting("AuthLimiter")]
        public IActionResult Refresh([FromBody] RefreshRequestForm request)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                LogToDb(
                    0,
                    "Warning",
                    "Invalid refresh request",
                    "Refresh Token"
                );

                return Unauthorized("Invalid refresh request");
            }

            var tokens = BankDataLayer.RefreshTokenDto.RefreshTokenData.GetValidTokens();

            var token = tokens.FirstOrDefault(t =>
                BCrypt.Net.BCrypt.Verify(request.RefreshToken, t.TokenHash));

            if (token == null)
            {
                _logger.LogWarning("Invalid refresh token attempt. IP={IP}", ip);

                LogToDb(
                    0,
                    "Warning",
                    $"Invalid refresh token attempt. IP={ip}",
                    "Refresh Token"
                );

                return Unauthorized("Invalid refresh token");
            }

            BankDataLayer.RefreshTokenDto.RefreshTokenData.Revoke(token.Id);

            var userDto = BankSystem.User.GetAll()
                .FirstOrDefault(u => u.Id == token.UserId);

            if (userDto == null)
                return Unauthorized("User not found");

            var user = BankSystem.User.GetById(userDto.Id);

            if (user == null)
                return Unauthorized("User not found");

            var newAccessToken = GenerateAccessToken(user);

            var newRefreshToken = GenerateRefreshToken();
            var newHash = BCrypt.Net.BCrypt.HashPassword(newRefreshToken);

            BankDataLayer.RefreshTokenDto.RefreshTokenData.Add(
                user.Id,
                newHash,
                DateTime.UtcNow.AddDays(7)
            );

            return Ok(new TokenResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            });
        }

        // ===============================
        // JWT HELPERS
        // ===============================

        private string GenerateAccessToken(BankSystem.User user)
        {
            var secretKey = Environment.GetEnvironmentVariable("JWTKEY");

            if (string.IsNullOrEmpty(secretKey))
                throw new Exception("JWTKEY missing");

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.RoleName)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "BankApi",
                audience: "BankApiUsers",
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static string GenerateRefreshToken()
        {
            var bytes = new byte[64];

            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);

            return Convert.ToBase64String(bytes);
        }
    }
}