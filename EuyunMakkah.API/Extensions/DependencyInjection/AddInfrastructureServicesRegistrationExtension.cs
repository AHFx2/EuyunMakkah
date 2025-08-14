using EuyunMakkah.Data.EntityFrameworkCore.Context;
using EuyunMakkah.Data.Repositroies;
using EuyunMakkah.Data.UnitOfWork;
using EuyunMakkah.Domain.Common.IRepositories;
using EuyunMakkah.Domain.Common.IUnitOfWork;
using EuyunMakkah.Service.DetectedImg.DTOs;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace EuyunMakkah.API.Extensions.DependencyInjection
{
    public static class AddInfrastructureServicesRegistrationExtension
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            #region Register fluentValidators
            //services.AddValidatorsFromAssemblyContaining<AddDetectedImageDTO>();
            #endregion

            #region Register Identity

            //services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
            //{
            //    options.Password.RequireDigit = true;
            //    options.Password.RequireUppercase = false;
            //    options.User.RequireUniqueEmail = true;
            //}).AddEntityFrameworkStores<ApplicationDbContext>()
            //    .AddDefaultTokenProviders();
            #endregion

            #region Register Ef Core

            services.AddDbContext<AppDbContext>(option =>
            {
                option.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });
            #endregion

            #region Custom Repostiories
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IDetectedImageReposiotry, DetectedImageReposiotry>();
            #endregion 

            return services;
        }
    }
}