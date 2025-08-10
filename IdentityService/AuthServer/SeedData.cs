using Duende.IdentityServer.EntityFramework.DbContexts;
using Duende.IdentityServer.EntityFramework.Mappers;
using Microsoft.EntityFrameworkCore;
using Duende.IdentityServer.Models;
using AuthServer.Models;
using Microsoft.AspNetCore.Identity;

public static class SeedData
{
    public static void EnsureSeedData(WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var configContext = scope.ServiceProvider.GetRequiredService<ConfigurationDbContext>();
        configContext.Database.Migrate();



        // CLIENT
        if (!configContext.Clients.Any(c => c.ClientId == "api_category"))
        {
            var client = new Client
            {
                ClientId = "api_category",
                AllowedGrantTypes = GrantTypes.ResourceOwnerPassword,
                ClientSecrets = { new Secret("secret".Sha256()) },
                AllowedScopes = { "api_category_scope" }
            };

            configContext.Clients.Add(client.ToEntity());
            configContext.SaveChanges();
        }

        // API SCOPE
        if (!configContext.ApiScopes.Any(s => s.Name == "api_category_scope"))
        {
            var scopeApi = new ApiScope("api_category_scope", "Scope para API Category");
            configContext.ApiScopes.Add(scopeApi.ToEntity());
            configContext.SaveChanges();
        }

        // API RESOURCE (opcional)
        if (!configContext.ApiResources.Any(r => r.Name == "api_category_resource"))
        {
            var apiResource = new ApiResource("api_category_resource", "API Category Resource")
            {
                Scopes = { "api_category_scope" }
            };
            configContext.ApiResources.Add(apiResource.ToEntity());
            configContext.SaveChanges();
        }



    }


    public static async Task EnsureSeedDataAsync(IServiceProvider services)
    {
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        var user = await userManager.FindByEmailAsync("cesar@gmail.com");
        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = "cesar@gmail.com",
                Email = "cesar@gmail.com",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, "123456");
            if (!result.Succeeded)
            {
                throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }


    }
}
