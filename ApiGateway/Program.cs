using Microsoft.IdentityModel.Tokens;
using Yarp.ReverseProxy;

var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddAuthentication("Bearer")
//    .AddJwtBearer("Bearer", options =>
//    {
//        options.Authority = builder.Configuration["IdentityServer:Authority"];
//        if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
//        {
//            options.RequireHttpsMetadata = false; 
//        }
//        options.TokenValidationParameters = new TokenValidationParameters
//        {
//            ValidateAudience = false
//        };
//    });

//builder.Services.AddAuthorization(options =>
//{
//    options.AddPolicy("CanAccess", policy => policy.RequireAuthenticatedUser());
//    options.AddPolicy("CanReadEvent",  policy => {
//        policy.RequireAuthenticatedUser();
//        policy.RequireRole("Eventos");
//    });
//    options.AddPolicy("CanCreateEvent", policy =>
//    {
//        policy.RequireAuthenticatedUser();
//        policy
//            .RequireAssertion(context =>
//            {
//                // Verifica si el usuario tiene el rol de Administrador
//                if (context.User.IsInRole("Administrador"))
//                {
//                    return true;
//                }
//                if (context.User.IsInRole("Eventos") && context.User.HasClaim(c => c.Type == "permission" && c.Value == "event:create"))
//                {
//                    return true;
//                }
//                return false;
//            });
//    });
//    options.AddPolicy("CanPublishEvent", policy =>
//    {
//        policy.RequireAuthenticatedUser();
//        policy
//            .RequireAssertion(context =>
//            {
//                if (context.User.IsInRole("Administrador"))
//                {
//                    return true;
//                }
//                if (context.User.IsInRole("Eventos") && context.User.HasClaim(c => c.Type == "permission" && c.Value == "event:publish"))
//                {
//                    return true;
//                }
//                return false;
//            });
//    });
//});

// Configuración de YARP desde el archivo appsettings.json
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));
    //.AddTransforms();   

// Configurar servicios adicionales si es necesario

var app = builder.Build();

//app.UseAuthentication();

//app.UseAuthorization();

app.MapReverseProxy();

app.MapGet("/", () => "ApiGateway PlataformaPedidos");

app.Run();
