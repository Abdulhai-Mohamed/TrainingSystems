using DotNetEnv;
using Hangfire;
using Microsoft.AspNetCore.Mvc;
using NLog;
using NLog.Web;
using Services.Hangfire_Service;
using Services.Localization_Service;
using TrainingSystem.ActionFilters;
using TrainingSystem.Extensions;
using TrainingSystem.Extensions.Middlewares;

NLog.Logger logger = NLog.LogManager
    .Setup()
    .LoadConfigurationFromAppSettings()
    .GetCurrentClassLogger();
logger.Debug("start app");

// ✅ Load .env file (must come before CreateBuilder)
try
{
    Env.Load(); // looks for .env in root directory
    logger.Info("Loaded .env file successfully.");
}
catch (Exception ex)
{
    logger.Warn($"No .env file found or failed to load: {ex.Message}");
}

#region Create importantt Instances

WebApplicationBuilder webApplicationBuilder = WebApplication.CreateBuilder(args);

//create serviceProvider instance
ServiceProvider serviceProvider = webApplicationBuilder.Services.BuildServiceProvider();

//create IConfiguration instance
//IConfiguration iConfiguration = serviceProvider.GetRequiredService<IConfiguration>();
ConfigurationManager ConfigurationManager = webApplicationBuilder.Configuration;

//create IWebHostEnvironment instance
IWebHostEnvironment iWebHostEnvironment = serviceProvider.GetRequiredService<IWebHostEnvironment>();

//create IServiceCollection instance
IServiceCollection iServiceCollection = webApplicationBuilder.Services;

#endregion Create importantt Instances

#region Register Services

//1-Cors
iServiceCollection.RegisterCorsOrigin();

//2-logger
iServiceCollection.RegisterLoggerService(webApplicationBuilder);

//3-Api Versioning
iServiceCollection.RegisterApiVersioning();

//4-automapper
iServiceCollection.AddAutoMapper(typeof(Program).Assembly);

//5-IIS
iServiceCollection.RegisterIISIntegration();

//6-RepoManger
iServiceCollection.RegisterRepositoryManger();

//7-Caching
iServiceCollection.RegisterCaching();
iServiceCollection.RegisterHTTPHeaderCaching();

//8-swager
iServiceCollection.ConfigureSwagger();

//9-Global Action Filtring
iServiceCollection.AddScoped<ValidationFilterAttribute>();

iServiceCollection.AddScoped<ValidateCompanyExistsAttribute>();

iServiceCollection.AddScoped<ValidateEmployeeForCompanyExistsAttribute>();

//10-Identity
iServiceCollection.AddAuthentication();
iServiceCollection.RegisterIdentity();

//11-RegisterSecurityManagment
iServiceCollection.RegisterSecurityManagment();
//11-JWT
iServiceCollection.ConfigureJWT(ConfigurationManager);
//11-Authorization Policies
iServiceCollection.ConfigureAuthorizationPolicies();

//12-support validation filters and model state
iServiceCollection.Configure<ApiBehaviorOptions>(ApiBehaviorOptions =>
{
    ApiBehaviorOptions.SuppressModelStateInvalidFilter = true;
});

//13-sql context
iServiceCollection.RegisterSQLContext(ConfigurationManager);

//14-API
iServiceCollection
    .AddControllers(MvcOptions =>
    {
        MvcOptions.RespectBrowserAcceptHeader = true; //take in consider the information in the acceptHeader
        MvcOptions.ReturnHttpNotAcceptable = true; //return 406  for not supported content nogation for you app

        MvcOptions
            .CacheProfiles
            .Add(
                "TrainingSystem_cach_profile_name:131SecondsDuration",
                new CacheProfile //support cache for controller level
                {
                    Duration = 131
                }
            );
    })
    .AddNewtonsoftJson() //support patch method by add the NewtonsoftJson
    .AddXmlDataContractSerializerFormatters(); //support XML

//15-Mailing Service
iServiceCollection.RegisterMailingService(ConfigurationManager);

//16-SMS Service
iServiceCollection.RegisterSMSService(ConfigurationManager);

//17-Localization and Globalization Service
iServiceCollection.RegisterLocalizationService();

//18-Hangfire Service
iServiceCollection.RegisterHangfireService(ConfigurationManager);
//18-FileUplaod Service
iServiceCollection.RegisterIFileUplaodService();

#endregion Register Services

var app = webApplicationBuilder.Build();

#region Configure the HTTP request pipeline.

//1-error handling
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

//2-global error handling
app.ConfigureExceptionHandling(logger);
//3-global Status Code handling
app.ConfigureStatusCodeHandling();

//3-redirection
app.UseHttpsRedirection();

//4-Localization
var supportedCultures = new[] { "en-US", "ar-EG", "de-DE" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures);

app.UseRequestLocalization(localizationOptions);
app.UseMiddleware<LocalizationMiddleware>();

//4-Static Files
app.UseStaticFiles();

//5-cors
app.UseCors("CorsPolicy");

//6-Caching before routing
app.UseResponseCaching(); //by this we add the cache to response body, which add the age haeader in response headers, this age specifiy how old this resource, and when resource age >= maxage value in cash-control => the resource need to be cashed again
app.UseHttpCacheHeaders(); //override  UseResponseCaching

//7-Swagger
app.UseSwagger();
app.UseSwaggerUI(SwaggerUIOptions =>
{
    SwaggerUIOptions.SwaggerEndpoint(
        "/swagger/v1/swagger.json",
        "TrainingSystem Apis v1 by swagger"
    ); //v1 is SwaggerDocumentationNumberOne
    SwaggerUIOptions.SwaggerEndpoint(
        "/swagger/v2/swagger.json",
        "TrainingSystem Apis v2 by swagger"
    ); //v2 is SwaggerDocumentationNumberOne
});

//8-Routing
app.UseRouting();

//9-Authentication
app.UseAuthentication();

//10-Authorization
app.UseAuthorization();

//11-HangFire

app.UseHangfireDashboard("/HangfireDashborad", new DashboardOptions
{
    Authorization = new[] { new HangfireDashboardJwtAuthorizationFilter() }
});
//11-endpoint
app.UseEndpoints(iEndpointRouteBuilder =>
{
    iEndpointRouteBuilder.MapControllers();
    //iEndpointRouteBuilder.MapControllerRoute(
    //    name:"The default Route",
    //    pattern: "{controller=Companies}/{action=GetCompanies}/{id?}");
});

app.Run();

#endregion Configure the HTTP request pipeline.