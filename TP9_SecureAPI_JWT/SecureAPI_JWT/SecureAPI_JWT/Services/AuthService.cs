
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SecureAPI_JWT.Helpers;
using SecureAPI_JWT.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SecureAPI_JWT.Services
{
    public class AuthService : IAuthService
    {
        // Déclaration des dépendances
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly JWT _jwt;

        // Constructeur
        public AuthService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IOptions<JWT> jwt)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _jwt = jwt.Value;
        }

        // Méthode RegisterAsync
        public async Task<AuthModel> RegisterAsync(RegisterModel model)
        {
            // Vérifier si l'email existe déjà
            if (await _userManager.FindByEmailAsync(model.Email) is not null)
            {
                return new AuthModel
                {
                    Message = "Email is already registered!"
                };
            }

            // Vérifier si le nom d'utilisateur existe déjà
            if (await _userManager.FindByNameAsync(model.Username) is not null)
            {
                return new AuthModel
                {
                    Message = "Username is already registered!"
                };
            }

            // Créer le nouvel utilisateur
            var user = new ApplicationUser
            {
                UserName = model.Username,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName
            };

            // Vérifier si le rôle User existe
            var roleExists = await _roleManager.RoleExistsAsync("User");

            if (!roleExists)
            {
                // Créer le rôle s'il n'existe pas
                var roleResult = await _roleManager.CreateAsync(
                    new IdentityRole("User"));

                if (!roleResult.Succeeded)
                {
                    return new AuthModel
                    {
                        Message = string.Join(", ",
                            roleResult.Errors.Select(e => e.Description))
                    };
                }
            }

            // Créer le compte utilisateur
            var result = await _userManager.CreateAsync(
                user, model.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ",
                    result.Errors.Select(e => e.Description));

                return new AuthModel
                {
                    Message = errors
                };
            }

            // Affecter le rôle User à l'utilisateur
            var addRoleResult = await _userManager.AddToRoleAsync(
                user, "User");

            if (!addRoleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);

                return new AuthModel
                {
                    Message = string.Join(", ",
                        addRoleResult.Errors.Select(e => e.Description))
                };
            }

            // Générer le JWT
            var jwtSecurityToken = await CreateJwtToken(user);

            // Récupérer les rôles de l'utilisateur
            var roles = await _userManager.GetRolesAsync(user);

            // Retourner les informations d'authentification
            return new AuthModel
            {
                Email = user.Email!,
                ExpiresOn = jwtSecurityToken.ValidTo,
                IsAuthenticated = true,
                Roles = roles.ToList(),
                Token = new JwtSecurityTokenHandler()
                    .WriteToken(jwtSecurityToken),
                Username = user.UserName!,
                Message = "Registration successful!"
            };
        }


        public async Task<AuthModel> GetTokenAsync(TokenRequestModel model)
        {
            var authModel = new AuthModel();

            // Rechercher l'utilisateur par son email
            var user = await _userManager.FindByEmailAsync(model.Email);

            // Vérifier l'existence de l'utilisateur et son mot de passe
            if (user is null || !await _userManager.CheckPasswordAsync(user, model.Password))
            {
                authModel.Message = "Email or Password is incorrect!";
                return authModel;
            }

            // Générer le JWT
            var jwtSecurityToken = await CreateJwtToken(user);

            // Récupérer les rôles de l'utilisateur
            var rolesList = await _userManager.GetRolesAsync(user);

            // Remplir le modèle d'authentification
            authModel.IsAuthenticated = true;

            authModel.Token = new JwtSecurityTokenHandler()
                .WriteToken(jwtSecurityToken);

            authModel.Email = user.Email!;

            authModel.Username = user.UserName!;

            authModel.ExpiresOn = jwtSecurityToken.ValidTo;

            authModel.Roles = rolesList.ToList();

            return authModel;
        }



        public async Task<string> AddRoleAsync(AddRoleModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);

            if (user is null || !await _roleManager.RoleExistsAsync(model.Role))
                return "Invalid user ID or Role";

            if (await _userManager.IsInRoleAsync(user, model.Role))
                return "User already assigned to this role";

            var result = await _userManager.AddToRoleAsync(user, model.Role);

            return result.Succeeded
                ? string.Empty
                : "Something went wrong";
        }


        // Méthode CreateJwtToken
        private async Task<JwtSecurityToken> CreateJwtToken(
            ApplicationUser user)
        {
            // Récupérer les claims de l'utilisateur
            var userClaims = await _userManager.GetClaimsAsync(user);

            // Récupérer les rôles de l'utilisateur
            var roles = await _userManager.GetRolesAsync(user);

            var roleClaims = new List<Claim>();

            foreach (var role in roles)
            {
                roleClaims.Add(new Claim("roles", role));
            }

            // Définir les claims du token
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName!),

                new Claim(JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString()),

                new Claim(JwtRegisteredClaimNames.Email, user.Email!),

                new Claim("uid", user.Id)
            }
            .Union(userClaims)
            .Union(roleClaims);

            // Créer la clé de sécurité
            var symmetricSecurityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwt.Key));

            // Définir les informations de signature
            var signingCredentials = new SigningCredentials(
                symmetricSecurityKey,
                SecurityAlgorithms.HmacSha256);

            // Générer le token
            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(_jwt.DurationInDays),
                signingCredentials: signingCredentials
            );

            return jwtSecurityToken;
        }
    }
}
