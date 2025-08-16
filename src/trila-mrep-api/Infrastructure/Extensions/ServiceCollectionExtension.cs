using Application.Implementation.User;
using Application.Interfaces.Services;
using Domain.Contracts.Messaging;
using Domain.Contracts.Repositories;
using Domain.Contracts.Services;
using Domain.Entities;
using Domain.TemplateEngine;
using Infrastructure.Context;
using Infrastructure.Messaging;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Infrastructure.Services.Identity;
using Infrastructure.Services.Identity.Oauth.Google;
using Infrastructure.TemplateEngine;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            return services

                .AddScoped<IUserService, UserService>()
                .AddScoped<IMailSender, MailSender>()
                .AddScoped<IMailService, MailService>()
                .AddScoped<IRazorEngine, RazorEngine>()

            // Add Identity Service
                .AddScoped<IIdentityService, IdentityService>()
                .AddScoped<IPasswordHasher<User>, PasswordHasher<User>>()

                // Add mail sender and mail service
                .AddScoped<IMailSender, MailSender>()
                .AddScoped<IMailService, MailService>()
                .AddScoped<IRazorEngine, RazorEngine>()

                .AddScoped<IUnitOfWork, UnitOfWork>();

        }
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            return services

            .AddScoped<IUserRepository, UserRepository>();



        }

        public static IServiceCollection AddCustomIdentity(this IServiceCollection services, IConfiguration Configuration)
        {
                services.AddScoped<IGoogleService, GoogleService>();
                services.AddScoped<IIdentityService, IdentityService>();
                services.AddScoped<IUserStore<User>, UserStore>();
                services.AddScoped<IRoleStore<Role>, RoleStore>();
                services.AddIdentity<User, Role>()
                .AddDefaultTokenProviders();
            return services;
        }

        public static IServiceCollection AddDatabase(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(connectionString));
            return services;
        }


    }
}
