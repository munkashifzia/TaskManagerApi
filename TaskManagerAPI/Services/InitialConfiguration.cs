using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using ViewModel.Configuration;

namespace TaskManager.API.Services
{
    public static class InitialConfiguration
    {
        public static void SetJwt(WebApplicationBuilder builder)
        {
            IConfiguration configuration = builder.Configuration;
            var jwtappSettings = configuration.GetSection("Jwt");
            builder.Services.Configure<JwtSettings>(jwtappSettings);

            var jsonSettings = jwtappSettings.Get<JwtSettings>();
            var key = Encoding.ASCII.GetBytes(jsonSettings.Key);

            builder.Services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(x =>
            {
            x.RequireHttpsMetadata = false;
            x.SaveToken = true;
            x.TokenValidationParameters = new TokenValidationParameters
            {
                ValidIssuer = jsonSettings.Issuer,
                ValidAudience = jsonSettings.Audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,
                IssuerSigningKey = new SymmetricSecurityKey(key),
            };
            });
        }
    }
}
