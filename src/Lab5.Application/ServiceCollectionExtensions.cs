using Lab5.Application.Abstractions.Persistence;
using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Contracts.History;
using Lab5.Application.Contracts.Sessions;
using Lab5.Application.Services;
using Lab5.Domain.ValueObjects;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Lab5.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection collection, IConfiguration configuration)
    {
        collection.AddScoped<IAccountService, AccountService>();
        collection.AddScoped<IHistoryService, HistoryService>();
        string password = configuration.GetSection("SystemPassword").Value ?? "Password123";
        collection.AddScoped<ISessionService>(sp =>
        {
            IPersistenceContext context = sp.GetRequiredService<IPersistenceContext>();
            return new SessionService(context, new Password(password));
        });

        return collection;
    }
}