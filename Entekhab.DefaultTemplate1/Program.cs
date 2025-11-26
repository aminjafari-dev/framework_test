using Entekhab.Core.Persistence.Interfaces;
using Entekhab.Core.Persistence.Services;
using Entekhab.Framework.Extensions;
using Microsoft.AspNetCore.Mvc;

// Program.cs: Bootstraps Entekhab service with mandatory fluent extensions and middleware pipeline.
var builder = WebApplication.CreateBuilder(args)
    .ApplicationSettingConfiguration()
    .AddLocalizationConfig()
    .UseMongoDb()
    .AddLogicService()
    .AddJwtAuthorization()
    .AddRedisCacheExtension()
    .AddRabbitMQConnection()
    .AddSwagger()
    .AddSessionConfig()
    .WebConfiguration();

builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
});

builder.Services.AddHealthChecks();

builder.Services.AddScoped(typeof(IPersistence<,>), typeof(PersistenceService<,>));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("AllowAll");
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
