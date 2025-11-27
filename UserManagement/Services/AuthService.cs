using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using UserManagement.Data;
using UserManagement.Entities;
using UserManagement.Interfaces;
using UserManagement.Responses;

namespace UserManagement.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _cfg;

        public AuthService(AppDbContext db, IConfiguration cfg)
        {
            _db = db;
            _cfg = cfg;
        }

        public async Task<TokenResponse> LoginAsync(string usernameOrEmail, string password, CancellationToken ct)
        {
            var user = await _db.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Username == usernameOrEmail || u.Email == usernameOrEmail, ct);

            if (user is null || !VerifyPassword(password, user.PasswordHash, user.PasswordSalt))
                throw new UnauthorizedAccessException("Invalid credentials");

            var accessToken = GenerateAccessToken(user);
            var refreshToken = await CreateRefreshTokenAsync(user, ct);
            return new TokenResponse(accessToken, refreshToken);
        }

        public async Task<TokenResponse> RefreshAsync(string refreshToken, CancellationToken ct)
        {
            var rt = await _db.RefreshTokens.Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Token == refreshToken, ct);

            if (rt is null || rt.RevokedAt != null || rt.ExpiresAt < DateTime.UtcNow)
                throw new UnauthorizedAccessException("Invalid refresh token");

            var user = rt.User!;
            var newAccess = GenerateAccessToken(user);
            var newRefresh = await RotateRefreshTokenAsync(rt, ct);
            return new TokenResponse(newAccess, newRefresh);
        }

        private string GenerateAccessToken(User user)
        {
            var jwt = _cfg.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
            new Claim(JwtRegisteredClaimNames.Email, user.Email)
        };
            claims.AddRange(user.UserRoles.Select(ur => new Claim(ClaimTypes.Role, ur.Role.Name)));

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(int.Parse(jwt["AccessTokenMinutes"]!)),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private async Task<string> CreateRefreshTokenAsync(User user, CancellationToken ct)
        {
            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            var rt = new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Token = token,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(int.Parse(_cfg["Jwt:RefreshTokenDays"]!))
            };
            _db.RefreshTokens.Add(rt);
            await _db.SaveChangesAsync(ct);
            return token;
        }

        private async Task<string> RotateRefreshTokenAsync(RefreshToken old, CancellationToken ct)
        {
            old.RevokedAt = DateTime.UtcNow;
            var newToken = await CreateRefreshTokenAsync(old.User!, ct);
            old.ReplacedByToken = newToken;
            await _db.SaveChangesAsync(ct);
            return newToken;
        }

        private static bool VerifyPassword(string password, string hash, string salt)
        {
            using var hmac = new HMACSHA256(Convert.FromBase64String(salt));
            var computed = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(password)));
            return hash == computed;
        }

        public static (string hash, string salt) HashPassword(string password)
        {
            var saltBytes = RandomNumberGenerator.GetBytes(32);
            using var hmac = new HMACSHA256(saltBytes);
            var hash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(password)));
            var salt = Convert.ToBase64String(saltBytes);
            return (hash, salt);
        }
    }
}
