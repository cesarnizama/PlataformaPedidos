using Duende.IdentityServer.EntityFramework.DbContexts;
using Duende.IdentityServer.EntityFramework.Mappers;
using Duende.IdentityServer.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthServer.Data
{
    public static class IdentityServerSeeder
    {
        public static void SeedApiCategoryClient(ConfigurationDbContext context)
        {
            const string clientId = "api_category";
            const string clientSecretPlain = "secret";
            var hashedSecret = clientSecretPlain.Sha256();

            var client = context.Clients
                .Include(c => c.ClientSecrets)
                .FirstOrDefault(c => c.ClientId == clientId);

            if (client == null)
            {
                var newClient = new Client
                {
                    ClientId = clientId,
                    Enabled = true,
                    RequireClientSecret = true,
                    AllowedGrantTypes = GrantTypes.ResourceOwnerPassword,
                    AllowedScopes = { "category.api.read", "category.api.write" },
                    ClientSecrets = { new Secret(hashedSecret) }
                };
                context.Clients.Add(newClient.ToEntity());
                context.SaveChanges();
            }
            else
            {
                // Remover secretos antiguos diferentes del actual
                var secretsToRemove = client.ClientSecrets
                    .Where(s => s.Value != hashedSecret)
                    .ToList();

                foreach (var secret in secretsToRemove)
                {
                    client.ClientSecrets.Remove(secret);
                }

                // Agregar el secreto actual si no existe
                if (!client.ClientSecrets.Any(s => s.Value == hashedSecret))
                {
                    client.ClientSecrets.Add(new Duende.IdentityServer.EntityFramework.Entities.ClientSecret
                    {
                        ClientId = client.Id,
                        Value = hashedSecret,
                        Type = "SharedSecret",
                        Description = "Seeded hashed secret",
                        Created = DateTime.UtcNow,
                        Expiration = DateTime.UtcNow.AddYears(1)
                    });
                }

                context.Clients.Update(client);
                context.SaveChanges();
            }
        }
    }
}
