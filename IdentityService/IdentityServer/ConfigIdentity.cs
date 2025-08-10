using Duende.IdentityServer.Models;

namespace IdentityServer
{
    public static class ConfigIdentity
    {
        public static IEnumerable<Client> Clients => GetClients();

        public static IEnumerable<ApiScope> ApiScopes => GetApiScopes();//Permisos

        public static IEnumerable<IdentityResource> IdentityResources = GetIdentityResources();//Propiedades
        public static IEnumerable<ApiResource> ApiResources => getApiResources();//Recursos que maneja cada API

        private static IEnumerable<ApiResource> getApiResources()
        {
            return new ApiResource[]
                {
                    new ApiResource("category.api","API Category")
                    {
                        Scopes ={ "category.api.read", "category.api.create", "prduct.api.create"},
                        UserClaims = { "role","scope"},
                    },
                    new ApiResource("product.api","API Product")
                    {
                        Scopes ={ "product.api.create"},
                    }
                };
        }

        public static IEnumerable<ApiScope> GetApiScopes()
        {
            return new List<ApiScope>
            {
                new ApiScope("category.api.read","Consultar categorias"),
                new ApiScope("category.api.create","Registrar categoria"),                
                new ApiScope("product.api.create","Registrar producto")

            };
        }

        public static IEnumerable<IdentityResource> GetIdentityResources()
        {
            return new List<IdentityResource>
            {
                new IdentityResources.OpenId(),
                new IdentityResources.Profile(),
                new IdentityResources.Email(),
                new IdentityResource(
                    name: "roles",
                    displayName: "Roles",
                    userClaims: new []{ "role"}
                    )
            };
        }

        private static IEnumerable<Client> GetClients()
        {
            return new Client[]
                {
                    new Client
                    {
                        ClientId ="spa_plataforma_eventos",
                        ClientName="SPA Plataforma Eventos",
                        AllowedGrantTypes=GrantTypes.Code,
                        RequirePkce=true,
                        RequireClientSecret=true,
                        ClientSecrets=
                        {
                            new Secret("abc123".Sha256())
                        },
                        RedirectUris={"https://localhost:7123/signin-oidc" },
                        PostLogoutRedirectUris={ "https://localhost:7123/signout-callback-oidc"},
                        AllowedCorsOrigins={ "https://localhost:7123"},
                        AllowAccessTokensViaBrowser=true,
                        AccessTokenLifetime=300,

                        AllowedScopes={ 
                            "openid", 
                            "profile", 
                            "api" 
                        }
                    },

                    new Client
                    {
                        ClientId ="api_category",
                        AllowedGrantTypes=GrantTypes.ResourceOwnerPassword,
                        ClientSecrets=
                        {
                            new Secret("secret".Sha256())
                        },
                        AllowedScopes={ "category.api.read", "category.api.create", "product.api.create" }
                    },
                    new Client
                    {
                        ClientId ="api_product",
                        AllowedGrantTypes=GrantTypes.ClientCredentials,
                        ClientSecrets=
                        {
                            new Secret("abcd1234".Sha256())
                        },
                        AllowedScopes={ "product.api.create" }
                    }
                };
        }

    }
}
