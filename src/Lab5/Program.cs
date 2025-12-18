using Lab5.Application;
using Lab5.Infrastructure.Persistence;
using Lab5.Presentation.Web.Api;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddInfrastructurePersistence()
    .AddApplication(configuration: builder.Configuration)
    .AddPresentationHttp();

builder.Services.AddSwaggerGen().AddEndpointsApiExplorer();

WebApplication app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();