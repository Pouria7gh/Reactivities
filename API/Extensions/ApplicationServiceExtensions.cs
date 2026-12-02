using Application.Activities;
using Application.Core;
using Microsoft.EntityFrameworkCore;
using Presistence;
using FluentValidation;
using Application.Common;
using Application.Interfaces;
using Infrastructure.Security;
using Infrastructure.Photos;
using AutoMapper;
using Npgsql;

namespace API.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config)
    {
        string url = config.GetConnectionString("Default");
        var uri = new Uri(url);
        var userInfo = uri.UserInfo.Split(":", 2);
        var connectionStringBuilder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port == -1 ? 5432 : uri.Port,
            Database = uri.AbsolutePath.TrimStart('/'),
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = Uri.UnescapeDataString(userInfo[1]),
            SslMode = SslMode.Require
        };

        services.AddDbContext<DataContext>(options =>
        {
            options.UseNpgsql(connectionStringBuilder.ConnectionString);
        });
        services.AddCors(options =>
        {
            options.AddPolicy("CorsPolicy", policy =>
            {
                policy.AllowAnyMethod()
                    .AllowAnyHeader()
                    .WithOrigins(config["ClientAppUrl"])
                    .AllowCredentials();
            });
        });
        services.AddValidatorsFromAssembly(typeof(Edit.Validator).Assembly);
        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(typeof(List).Assembly);
            config.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        services.AddSingleton<IUserAccessor, UserAccessor>();
        services.AddSingleton(provider => new MapperConfiguration(cnf =>
        {
            cnf.AddProfile(new MappingProfiles(provider.GetService<IUserAccessor>()));
        }).CreateMapper());
        services.AddSwaggerGen();
        services.AddHttpContextAccessor();
        services.AddScoped<IPhotoAccessor, PhotoAccessor>();
        services.Configure<CloudinarySettings>(config.GetSection("Cloudinary"));
        services.AddSignalR();

        return services;
    }
}
