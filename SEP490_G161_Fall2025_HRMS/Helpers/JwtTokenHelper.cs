using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using SEP490_G161_Fall2025_HRMS.Models;

public static class JwtTokenHelper
{
    /// <summary>
    /// Tạo JWT token cho user, bao gồm roles và permissions từ DB.
    /// Có thể truyền thêm claim tùy chỉnh qua extraClaims.
    /// </summary>
    public static string GenerateJwtToken(User user, IConfiguration config, IEnumerable<Claim>? extraClaims = null)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user), "User cannot be null");

        if (config == null)
            throw new ArgumentNullException(nameof(config), "Configuration cannot be null");

        // Load JWT settings
        var jwtSettings = config.GetSection("Jwt");
        var keyString = jwtSettings["Key"];
        if (string.IsNullOrWhiteSpace(keyString))
            throw new InvalidOperationException("Jwt:Key is missing in configuration");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Create claims
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.Username ?? string.Empty),
            new Claim(ClaimTypes.Email, user.Email ?? string.Empty)
        };

       

        // Add extra claims nếu có
        if (extraClaims != null)
            claims.AddRange(extraClaims);

        // Expiration
        int expireMinutes = int.TryParse(jwtSettings["ExpiresMinutes"], out int t) ? t : 60;

        // Create JWT token
        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expireMinutes),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
