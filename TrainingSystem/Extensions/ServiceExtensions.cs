using Contraacts;
using Entities;
using Entities.Models;
using Hangfire;
using Marvin.Cache.Headers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using NLog;
using NLog.Extensions.Logging;
using NLog.Web;
using Repository;
using Repository.SecurityManagment;
using Repository.SecurityManagment.CustomAuthprizationRequirments;
using Repository.SecurityManagment.EmailConfirmationPolicy;
using Services.FileUplaod_Service;
using Services.Hangfire_Service;
using Services.JWT_Service;
using Services.Localization_Service;
using Services.Logging_Service;
using Services.Mailing_Service;
using Services.SMS_Service;
using System.Globalization;
using System.Reflection;
using System.Text;

namespace TrainingSystem.Extensions
{
    public static class ServiceExtensions
    {
        //1-cors
        public static void RegisterCorsOrigin(this IServiceCollection services)
        {
            services.AddCors(CorsOptions =>
            {
                CorsOptions.AddPolicy(
                    "CorsPolicy",
                    CorsPolicyBuilder =>
                    {
                        //CorsPolicyBuilder.AllowAnyOrigin().AllowAnyMethod().AllowCredentials().AllowAnyHeader() //System.InvalidOperationException: 'The CORS protocol does not allow specifying a wildcard (any) origin and credentials at the same time. Configure the CORS policy by listing individual origins if credentials needs to be supported.'
                        CorsPolicyBuilder
                            .WithOrigins("http://localhost:8080")
                            .AllowAnyMethod()
                            .AllowCredentials()
                            .AllowAnyHeader();
                    }
                );
            });
        }

        //2-IIS
        public static void RegisterIISIntegration(this IServiceCollection services)
        {
            services.Configure<IISOptions>(options =>
            {
                //...................
            });
        }

        //3-Logging
        public static void RegisterLoggerService(this IServiceCollection services, WebApplicationBuilder webApplicationBuilder)
        {
            //   webApplicationBuilder.Logging.AddConfiguration(configuration: webApplicationBuilder.Configuration.GetSection("Logging"));
            webApplicationBuilder.Logging.ClearProviders();

            //2-
            //add the configuration specified in the Logging section of the appsettings.json
            webApplicationBuilder.Logging.AddConfiguration(configuration: webApplicationBuilder.Configuration.GetSection("Logging"));

            //3-
            //add them again
            webApplicationBuilder.Logging.AddConsole();
            webApplicationBuilder.Logging.AddDebug();
            // Add NLog as the Logging Provider
            //webApplicationBuilder.Logging.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Trace);

            LogManager.ThrowExceptions = true;
            LogManager.ThrowConfigExceptions = true;
            webApplicationBuilder.Logging.AddNLog();
            webApplicationBuilder.Logging.AddNLog();
            webApplicationBuilder.Host.UseNLog();

            services.AddScoped<ILoggerManger, LoggerManger>();
        }

        //4-sql dbcontext
        public static void RegisterSQLContext(
            this IServiceCollection services,
            IConfiguration config
        )
        {
            services.AddDbContextPool<RepositoryContext>(DbContextOptionsBuilder =>
            {
                var ConnectionString =
                config["SqlConnection"]
                ?? config.GetConnectionString("SqlConnection")
                ?? Environment.GetEnvironmentVariable("SQL_CONNECTION")
                ?? config["ConnectionStringDeploy"]
                ?? config.GetConnectionString("ConnectionStringDeploy")
                ?? Environment.GetEnvironmentVariable("CONNECTION_STRING_DEPLOY");

                DbContextOptionsBuilder.UseSqlServer(ConnectionString,
                    //get the namespace of classes which will be mapped to db
                    SqlServerDbContextOptionsBuilder =>
                        SqlServerDbContextOptionsBuilder.MigrationsAssembly("TrainingSystem")
                );
            });
        }

        //5-RepoManger
        public static void RegisterRepositoryManger(this IServiceCollection services)
        {
            services.AddScoped<ICompanyRepository, CompanyRepository>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IUpdateInfoRepository, UpdateInfoRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<IUploadedFilesRepository, UploadedFilesRepository>();
            services.AddScoped<IRepositoryManger, RepositoryManger>();
        }

        //6-Register Versioning Service
        public static void RegisterApiVersioning(this IServiceCollection services)
        {
            services
                .AddApiVersioning(ApiVersioningOptions =>
                {
                    ApiVersioningOptions.DefaultApiVersion = new ApiVersion(1, 0); //set the default version
                    ApiVersioningOptions.AssumeDefaultVersionWhenUnspecified = true; //enable a default version
                    ApiVersioningOptions.ReportApiVersions = true; //add the version in response header => api-supported-version:   , also note that if the version is set as deprecated => the header will be api-deprecaated-version:
                    //ApiVersioningOptions.ApiVersionReader = new HeaderApiVersionReader("api-version"); //this option make querystring versioning not wor
                })
                //for swagger
                .AddVersionedApiExplorer(ApiExplorerOptions =>
                {
                    ApiExplorerOptions.GroupNameFormat = "'v'VVV";
                    ApiExplorerOptions.SubstituteApiVersionInUrl = true;
                });
        }

        //7-Register Caching Service
        //this is first mechanisim of http cashing response => Expiraty approach by  age header
        public static void RegisterCaching(this IServiceCollection services) =>
            services.AddResponseCaching();

        //8-Register HTTP Header Caching Service
        //this is second mechanisim of http cashing response => Validation approach by  many headers like [ Expires, Last-Modified, ETag, Vary ]
        public static void RegisterHTTPHeaderCaching(this IServiceCollection services)
        {
            //register both expiraty and validation mechanisim by ine method:
            services.AddHttpCacheHeaders //override  AddResponseCaching
            (
                (ExpirationModelOptions) =>
                {
                    ExpirationModelOptions.MaxAge = 206;
                    ExpirationModelOptions.CacheLocation = CacheLocation.Private; //the cach doen in browser
                },
                (ValidationModelOptions) =>
                {
                    ValidationModelOptions.MustRevalidate = true;
                    //to validate the cached resource and check if it is modified or not
                    //we use the value of ETag header and set it as value to the querystring if-none-match = >
                    //if status code is 304 this mean the resource not modified
                }
            );
        }

        //9-Identity
        public static void RegisterIdentity(this IServiceCollection services)
        {
            IdentityBuilder builder = services.AddIdentityCore<ApplicationUser>(IdentityOptions =>
            {
                IdentityOptions.User.RequireUniqueEmail = true;
                IdentityOptions.Password.RequireDigit = true;
                IdentityOptions.Password.RequireLowercase = false;
                IdentityOptions.Password.RequireUppercase = false;
                IdentityOptions.Password.RequireNonAlphanumeric = false;
                IdentityOptions.Password.RequiredLength = 8;
                IdentityOptions.Lockout.MaxFailedAccessAttempts = 6;

                //Specifies the amount of the time the account should be locked. The default it 5 minutes.
                IdentityOptions.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(3);
                //IdentityOptions.Tokens.AuthenticatorTokenProvider = TokenOptions.DefaultAuthenticatorProvider;//2FA
            });
            services.Configure<DataProtectionTokenProviderOptions>(option =>
            {
                option.TokenLifespan = TimeSpan.FromMinutes(1); // Set the desired expiration time for all tokens
            });
            //This initial IdentityBuilder instance is used to configure various options for the
            //Identity service, such as password complexity requirements.
            //However, in order to fully register the Identity service with the dependency injection
            //container, a new IdentityBuilder instance must be created that includes both the user model
            //and the role model. That's where the second IdentityBuilder instance comes in.
            builder = new IdentityBuilder(builder.UserType, typeof(IdentityRole), builder.Services);
            services
                .AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<RepositoryContext>()
                .AddDefaultTokenProviders();
        }

        //10- SecurityManagment
        public static void RegisterSecurityManagment(this IServiceCollection services)
        {
            services.AddScoped<ISecurityManger, SecurityManger>();
            services.AddScoped<IAuthenticationManger, AuthenticationManger>();
            services.AddScoped<IAuthorizationManager, AuthorizationManager>();
        }

        //10-JWT
        public static void ConfigureJWT(
            this IServiceCollection services,
            IConfiguration IConfiguration
        )
        {
            //1-
            services.AddScoped<IJWTService, JWTService>();

            //2-
            IConfiguration JWtSettings = IConfiguration.GetSection("JWtSettings");
            //for dev we get the value from env variables by useing Iconfig, and for deploy we set value directly bc some hosting website not allow add env variables
            string secretKeyFromEnvVariables = IConfiguration["SECRET"] ?? "AbdoSecretJWTTokensKeyForTrainingSystem";

            //var z = JWtSettings.GetSection("validIssuer").Value;
            //var xx = JWtSettings.GetSection("validAudience").Value;
            services
                .AddAuthentication(AuthenticationOptions =>
                {
                    AuthenticationOptions.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    AuthenticationOptions.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(JwtBearerOptions =>
                {
                    JwtBearerOptions.Authority = "";
                    JwtBearerOptions.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = JWtSettings.GetSection("validIssuer").Value,
                        ValidateAudience = true,
                        ValidAudience = JWtSettings.GetSection("validAudience").Value,
                        ValidateLifetime = true,
                        // set clockskew to zero so tokens expire exactly at token expiration time (instead of 5 minutes later)
                        ClockSkew = TimeSpan.Zero,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey( //encode secretkey to array of bytes
                            Encoding.UTF8.GetBytes(secretKeyFromEnvVariables)
                        )
                    };
                });
        }

        //10-Authorization Policies
        public static void ConfigureAuthorizationPolicies(
            this IServiceCollection services)
        {
            //claim based autorization
            services.AddAuthorization(AuthorizationOptions =>
            {
                //Use AddPolicy() method to create the policy
                //The first parameter is the name of the policy and the second parameter is the policy itself
                //To satisfy this policy requirements, the logged -in user must pass ALL Requirements [ Claims/Roles/assertion ]

                //1-bulti-in Requirements [RequireRole,RequireClaim,RequireAssertion]

                AuthorizationOptions.AddPolicy(
                    "DeletePolicy",
                    AuthorizationPolicyBuilder => AuthorizationPolicyBuilder.RequireClaim("Delete Role", "True"));
                //ClaimType comparison is case in-sensitive where as ClaimValue comparison is case sensitive.

                AuthorizationOptions.AddPolicy("CountryPolicy", policy => policy.RequireClaim("Country", "USA", "India", "UK"));
                //To satisfy the following policy the loggedin user must have Country claim with a value of USA, India, or UK

                //Since, a role is also a claim of type role, we can also use a role with the new policy syntax:
                AuthorizationOptions.AddPolicy("AdminPolicy", policy => policy.RequireRole("Admin", "User"));

                //Create custom authorization policy using RequireAssertion

                AuthorizationOptions.AddPolicy("Admin3Policy", policy =>
                policy.RequireAssertion(AuthorizationHandlerContext =>

                    AuthorizationHandlerContext.User.IsInRole("Admin") &&
                    AuthorizationHandlerContext.User.HasClaim(claim => claim.Type == "Edit Role" && claim.Value == "true") ||
                    AuthorizationHandlerContext.User.IsInRole("Super Admin")
                ));
                AuthorizationOptions.AddPolicy("Admin2Policy", policy =>
                        policy.RequireAssertion(context =>

                        AuthorizeAccess(context)));

                bool AuthorizeAccess(AuthorizationHandlerContext context)
                {
                    return context.User.IsInRole("Admin") &&
                            context.User.HasClaim(claim => claim.Type == "Edit Role" && claim.Value == "true") ||
                            context.User.IsInRole("Super Admin");
                }

                //2-custom authorization Requirements[Handlers]
                //this policy pass if any of its 2 handlers sucsced ( admin and can edit or super admin)
                AuthorizationOptions.AddPolicy("PolicyWithCustom_AUTH_Requirements", policy =>
                       policy.AddRequirements(new ManageAdminRolesAndClaims__Requirement()));

                AuthorizationOptions.AddPolicy("EmailConfirmation", policy =>
       policy.AddRequirements(new EmailConfirmationRequirement()));
            });

            //Register Http Context Accessor
            services.AddHttpContextAccessor();

            // Register the first handler for 1st Requirement
            services.AddSingleton<IAuthorizationHandler, AdminWithEditClaim__Handler>();
            // Register the second handler for 1st Requirement
            services.AddSingleton<IAuthorizationHandler, SuperAdmin__Handler>();

            // Register the first handler for 2nd Requirement
            services.AddSingleton<IAuthorizationHandler, EmailConfirmationHandler>();
        }

        //11-swagger
        public static void ConfigureSwagger(this IServiceCollection services)
        {
            //services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(SwaggerGenOptions =>
            {
                //you shoud create a swagger documentation foreach version of your APIS(in case of you have many versions)
                //1-docmentaion1
                SwaggerGenOptions.SwaggerDoc(
                    "v1",
                    new OpenApiInfo //v1 is SwaggerDocumentationNumberOne
                    {
                        Title = "TrainingSystemApis v1",
                        Version = "version: 1",
                        Description = "Your API Description",
                        TermsOfService = new Uri("https://example.com/terms"),
                        Contact = new OpenApiContact
                        {
                            Name = "Abdul-Hai",
                            Email = "ABDULHAI.MOHAMED.SAMY@gmail.com",
                            Url = new Uri(
                                "https://www.linkedin.com/in/abdul-hai-mohamed-158205219/"
                            )
                        },
                        License = new OpenApiLicense
                        {
                            Name = "Training System Api LICENSE",
                            Url = new Uri("https://example.com/license")
                        }
                    }
                );
                //1-docmentaion2
                SwaggerGenOptions.SwaggerDoc(
                    "v2",
                    new OpenApiInfo //v2 is SwaggerDocumentationNumberOne
                    {
                        Title = "TrainingSystemApis v2",
                        Version = "version: 2",
                        Description = "Your API Description",
                        TermsOfService = new Uri("https://example.com/terms"),
                        Contact = new OpenApiContact
                        {
                            Name = "Abdul-Hai",
                            Email = "ABDULHAI.MOHAMED.SAMY@gmail.com",
                            Url = new Uri(
                                "https://www.linkedin.com/in/abdul-hai-mohamed-158205219/"
                            )
                        },
                        License = new OpenApiLicense
                        {
                            Name = "Training System Api LICENSE",
                            Url = new Uri("https://example.com/license")
                        }
                    }
                );

                //2-
                //The code block is responsible for including XML comments in the Swagger documentation generated for the project.
                //The comments are generated from the code comments added by the developer to classes, methods, and properties in the code.
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml"; //name of the XML file that contains the XML comments,The name of the XML file is based on the name of the executing assembly, which is the assembly that contains the code being executed.
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile); //represents the full path of the XML file
                SwaggerGenOptions.IncludeXmlComments(xmlPath); //the IncludeXmlComments method on the SwaggerGenOptions object to include the XML comments in the Swagger documentation. The method takes the full path of the XML file as a parameter. The XML comments are then used to generate the descriptions for the API endpoints and models in the Swagger documentation.

                //3-
                //AddSecurityDefinition() is a method used to define a security scheme that can be used to secure your API endpoints in Swagger.
                //The scheme is used to authenticate requests using JSON Web Tokens (JWTs) by placing the token in the Authorization header of the request with the "Bearer" prefix.

                SwaggerGenOptions.AddSecurityDefinition(
                    "Bearer",
                    new OpenApiSecurityScheme // Bearer: The name of the security scheme. This is the name that will be used when defining security requirements for individual operations in the API.  and it is defined as a type of API Key
                    { //OpenApiSecurityScheme: A class representing the details of the security scheme being defined.
                        In = ParameterLocation.Header, //In: The location of the token in the request. In this case, the token is expected to be in the "Authorization" header.
                        Name = "Authorization", //The name of the parameter that contains the token.
                        Description = "Place to add JWT with Bearer", // A description of the security scheme.
                        Scheme = "Bearer", //The name of the authentication scheme. In this case, "Bearer" is used to indicate that JWTs should be used for authentication.
                        Type = SecuritySchemeType.ApiKey //The type of the security scheme. In this case, the type is set to "ApiKey" to indicate that a token is being used for authentication.
                    }
                );

                //4-
                //After defining the security scheme using AddSecurityDefinition(), you can then apply it to individual operations or to the entire API using SwaggerGenOptions.AddSecurityRequirement(). This will require that any requests to the API include a valid JWT in the Authorization header with the "Bearer" prefix.
                SwaggerGenOptions.AddSecurityRequirement(
                    new OpenApiSecurityRequirement()
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Name = "Bearer",
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer"
                                }
                            },
                            new List<string>()
                        }
                    }
                );
            });
        }

        //12-mailing service
        public static void RegisterMailingService(
            this IServiceCollection services,
            IConfiguration config
        )
        {
            //The GetSection method is used to retrieve a configuration section named "EmailSettings"
            //from the appsettings.json configuration file. The configuration section is represented as
            //an object that can be deserialized into an instance of the EmailConfiguration class.
            //The Get method is then used to deserialize the configuration section into an instance
            ////of the EmailConfiguration class,
            //When the Get method is called on a configuration section, the configuration system deserializes the
            //configuration section into an instance of the specified class.
            //Deserialization is the process of converting data in a specific format (such as JSON or XML) into
            //a corresponding object in memory. In this case, the configuration system uses the JSON data
            //from the "EmailSettings" section of the appsettings.json file and deserializes it into an
            //instance of the EmailConfiguration class.The EmailConfiguration class likely has properties that
            //correspond to the keys in the "EmailSettings" configuration section. For example, if the
            //"EmailSettings" configuration section contains a key called "SmtpServer", the EmailConfiguration
            //class might have a property called SmtpServer of type string.
            //During deserialization, the configuration system reads the values of the keys in the
            //"EmailSettings" section and sets the corresponding properties of the EmailConfiguration object to
            //those values. The deserialized EmailConfiguration object is then returned from the Get method and
            //can be used to configure an email service.
            EmailConfiguration EmailConfigurationInstance = config
                .GetSection("EmailSettings")
                .Get<EmailConfiguration>();
            //Adds a singleton service of the type specified in IEmailConfiguration with an
            // instance specified in EmailConfigurationInstance to the  specified iServiceCollection
            services.AddScoped<IEmailConfiguration>(IServiceProvider => EmailConfigurationInstance);

            //there are 2 ways to map values from json files to c# classes
            //1-
            //EmailConfiguration EmailConfigurationInstance = config.GetSection("EmailSettings").Get<EmailConfiguration>();
            //services.AddScoped<IEmailConfiguration>(IServiceProvider => EmailConfigurationInstance);
            //then inject the interface insitance
            //private IEmailConfiguration _emailConfiguration;
            //public EmailService(IEmailConfiguration emailConfiguration )
            //{
            //    _emailConfiguration = emailConfiguration;
            //}
            //2-
            //webApplicationBuilder.Services.Configure<EmailConfiguration>(builder.Configuration.GetSection("EmailSettings"));
            //then inject instance of IOptions<EmailConfiguration>
            //private readonly EmailConfiguration _EmailConfiguration;
            //public SMSService(IOptions<EmailConfiguration> EmailConfiguration)
            //{
            //    _EmailConfiguration = EmailConfiguration.Value;
            //}

            // Adds a transient service of the type specified in IEmailService with an
            // implementation type specified in EmailService to the specified iServiceCollection.
            services.AddScoped<IEmailService, EmailService>();
        }

        //13-SMS service
        public static void RegisterSMSService(
            this IServiceCollection services,
            IConfiguration config
        )
        {
            services.Configure<SMSConfiguration>(config.GetSection("Twilio"));
            services.AddTransient<ISMSService, SMSService>();
        }

        //13-Localization & Globalization service
        public static void RegisterLocalizationService(this IServiceCollection services)
        {
            services.AddLocalization();

            services.AddSingleton<LocalizationMiddleware>();

            services.AddDistributedMemoryCache();
            services.AddSingleton<IStringLocalizerFactory, JsonStringLocalizerFactory>();

            services.Configure<RequestLocalizationOptions>(options =>
            {
                CultureInfo[] supportedCultures = new[]
                {
                    new CultureInfo("en-US"),
                    new CultureInfo("ar-EG"),
                    new CultureInfo("de-DE")
                };

                options.DefaultRequestCulture = new RequestCulture(culture: supportedCultures[0]);
                options.SupportedCultures = supportedCultures;
            });
        }

        //14-Hangfire service
        public static void RegisterHangfireService(
            this IServiceCollection services,
            IConfiguration config
        )
        {
            services.AddScoped<IHangfireService, HangfireService>();

            services.AddHangfireServer();

            var ConnectionString =
            config["SqlConnection"]
            ?? config.GetConnectionString("SqlConnection")
            ?? Environment.GetEnvironmentVariable("SQL_CONNECTION")
            ?? config["ConnectionStringDeploy"]
            ?? config.GetConnectionString("ConnectionStringDeploy")
            ?? Environment.GetEnvironmentVariable("CONNECTION_STRING_DEPLOY");

            services.AddHangfire(configuration => configuration
                    .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
                    .UseSimpleAssemblyNameTypeSerializer()
                    .UseRecommendedSerializerSettings()
         .UseSqlServerStorage(ConnectionString));
        }

        //15-FileUplaod Service
        public static void RegisterIFileUplaodService(
            this IServiceCollection services
        )
        {
            services.AddScoped<IFileUploadService, FileUploadService>();
        }
    }
}