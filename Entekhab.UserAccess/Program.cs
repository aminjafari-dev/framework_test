using Entekhab.Core.Persistence.Interfaces;
using Entekhab.Core.Persistence.Services;
using Entekhab.Host.Web.Extensions;
using Entekhab.Services.UserAccess.Logic;
using Entekhab.Services.UserAccess.Logic.Interface;
using Entekhab.Services.UserAccess.Services;
using Entekhab.Services.UserAccess.Services.Interface;
using Microsoft.AspNetCore.Mvc;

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
builder.Services.AddScoped<IUserAccountLogic, UserAccountLogic>();
builder.Services.AddScoped<IProfileStorageService, ProfileStorageService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "User Access API V1"));

app.UseCors("AllowAll");
app.UseRouting();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
