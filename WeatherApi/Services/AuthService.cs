namespace WeatherApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepositorycs _userRepositorycs;
        private readonly JWT _jwt;

        public AuthService(IUserRepositorycs userRepositorycs, IOptions<JWT> jwt)
        {
            _userRepositorycs = userRepositorycs;
            _jwt = jwt.Value;
        }
        public async Task<AuthModel> RegisterAsync(RegisterModel model)
        {
            if(await _userRepositorycs.GetByEmailAsync(model.Email) is not null) 
            {
                return new AuthModel { Message = "UserName is already registerd! " };
            }

            var user = new ApplicationUser
            {
                UserName = model.UserName,
                Email = model.Email,
                FristName = model.FirstName,
                LastName = model.LastName,
            };

            var JwtSecurityToken = await CreateJwtToken(user);

            return new AuthModel
            {
                Email = user.Email,
                ExpiresOn = JwtSecurityToken.ValidTo,
                IsAuthenticated = true,
                Token = new JwtSecurityTokenHandler().WriteToken(JwtSecurityToken),
                UserName = user.UserName,
            };

        }

        public async Task<AuthModel> LogInAsync(LogInModel model)
        {
            var authModel = new AuthModel();

            var user = await _userRepositorycs.GetByEmailAsync(model.Email);

            if (user is null)
            {
                authModel.Message = "Email Or Password is incorrect!";
                return authModel;
            }

            var JwtSecurityToken = await CreateJwtToken(user);
            authModel.IsAuthenticated = true;
            authModel.Token = new JwtSecurityTokenHandler().WriteToken(JwtSecurityToken);
            authModel.Email = user.Email;
            authModel.UserName = user.UserName;
            authModel.ExpiresOn = JwtSecurityToken.ValidTo;
            return authModel;
        }

        private async Task<JwtSecurityToken> CreateJwtToken(ApplicationUser user)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("uid", user.Id.ToString())
                
            };
            var SymmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.key));
            var SigningCredentials = new SigningCredentials(SymmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            var JwtSecurityToken = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims = claims,
                expires: DateTime.Now.AddDays(_jwt.DurationInDays),
                signingCredentials: SigningCredentials
                );

            return JwtSecurityToken;
        }
    }
}
