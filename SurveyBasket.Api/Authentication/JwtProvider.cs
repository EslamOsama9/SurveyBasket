using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SurveyBasket.Api.Authentication;

public class JwtProvider(IOptions<JwtOptions> jwtOptions) : IJwtProvider
{
    public JwtOptions _jwtOptions { get; } = jwtOptions.Value;

    public (string token, int expiresIn) GenerateToken(ApplicationUser user)
    {
        Claim[] claims = [
                new(JwtRegisteredClaimNames.Sub, user.Id),
                new(JwtRegisteredClaimNames.Email, user.Email!),
                new(JwtRegisteredClaimNames.GivenName, user.FirstName),
                new(JwtRegisteredClaimNames.FamilyName, user.LastName),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            ];
        // دلوقتى هعمل generate ل key هيكون مسؤول عن ال encoded لل token
        // وبرضو هو نفس ال key المسؤول عن ال decoded

        var symmetricSecurityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwtOptions.Key)
            );

        //"qOI6PkUxbs01Tc65cFGFSazs4AIaqoSv"

        var signingCredentials = new SigningCredentials(symmetricSecurityKey
            , SecurityAlgorithms.HmacSha256);

        //var expiresIn = 30;

        var expirationDate = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpiryMinutes);

        var token = new JwtSecurityToken(
                issuer: _jwtOptions.Issuer,
                audience: _jwtOptions.Audience,
                claims: claims,
                expires: expirationDate,
                signingCredentials: signingCredentials
            );
        return (token: new JwtSecurityTokenHandler().WriteToken(token),
            expiresIn: _jwtOptions.ExpiryMinutes * 60);

        //issuer: "SurveyBasketApp", audience: "SurveyBasketAppUsers"
    }
}
