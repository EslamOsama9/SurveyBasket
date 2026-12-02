using Microsoft.AspNetCore.Identity;
using SurveyBasket.Api.Authentication;

namespace SurveyBasket.Api.Services;

public class AuthService(UserManager<ApplicationUser> userManager,
    IJwtProvider jwtProvider) : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly IJwtProvider _jwtProvider = jwtProvider;
     
    public async Task<AuthResponse?> GetTokenAsync(string email, string password,
        CancellationToken cancellationToken = default)
    {
        //check user?
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null) return null;

        //check password
        var isValidPassword = await _userManager.CheckPasswordAsync(user, password);

        if (!isValidPassword) return null;

        //generate JWT token

        var (token, expiresIn) = _jwtProvider.GenerateToken(user);

        //return new AuthResponse()
        return new AuthResponse(user.Id, user.Email,
            user.FirstName, user.LastName,
            token
            , expiresIn);
    }
}
