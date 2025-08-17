using EuyunMakkah.Service.DetectedImg;
using EuyunMakkah.Service.DetectedImg.Interfaces;
using EuyunMakkah.Service.ImagesHandelr;
using Mapster;

namespace EuyunMakkah.API.Extensions.DependencyInjection
{
    public static class AddApplicationServicesRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            //#region UserServices Registration
            //services.AddScoped<IIdentityService, IdentityService>();
            //#endregion

            #region Mappster
            TypeAdapterConfig.GlobalSettings.Scan(typeof(DetectedImageMappingConfiguration).Assembly);
            #endregion

            #region Custom Services
            services.AddScoped<IDetectedImageService, DetectedImageService>();
            services.AddScoped<ImageService>();
            #endregion

            //#region JWT Registration

            //var authOption = configuration.GetSection("JWT").Get<AuthOptions>();
            //services.AddSingleton(authOption);
            //services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            //    .AddJwtBearer(options =>
            //    {
            //        options.TokenValidationParameters = new TokenValidationParameters
            //        {
            //            ValidateIssuer = true,
            //            ValidateAudience = true,
            //            ValidateLifetime = true,
            //            ValidateIssuerSigningKey = true,
            //            ValidIssuer = authOption.Issuer,
            //            ValidAudience = authOption.Audience,
            //            ClockSkew = TimeSpan.Zero,
            //            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(authOption.SigningKey))
            //        };
            //    });

            //#endregion

            return services;
        }
    }
}