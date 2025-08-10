using Duende.IdentityServer.Test;

namespace IdentityServer
{
    public class TestUsers
    {
        public static List<TestUser> Users => new List<TestUser>
        {
            new Duende.IdentityServer.Test.TestUser
            {
                SubjectId="1",
                Username ="admin",
                Password ="12345",
                Claims =
                {
                    new System.Security.Claims.Claim("role","admin"),
                    new System.Security.Claims.Claim("scope","category.api.read"),
                    new System.Security.Claims.Claim("scope","category.api.create"),
                    new System.Security.Claims.Claim("scope","prduct.api.create")                    
                }
            },
            new Duende.IdentityServer.Test.TestUser
            {
                SubjectId="2",
                Username ="juan",
                Password ="12345",
                Claims =
                {
                    new System.Security.Claims.Claim("role","user"),
                    new System.Security.Claims.Claim("socpe","product.api.create")                    
                }
            }
        };
    }
}
