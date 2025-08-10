using Duende.IdentityServer.Test;
using IdentityServer;
using Microsoft.Extensions.DependencyInjection;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddIdentityServer(options =>
{
    options.EmitStaticAudienceClaim = true;
    options.IssuerUri = "http://localhost:7134";
})
    .AddTestUsers(TestUsers.Users)
    .AddInMemoryIdentityResources(ConfigIdentity.IdentityResources)
    .AddInMemoryApiResources(ConfigIdentity.ApiResources)
     .AddInMemoryApiScopes(ConfigIdentity.ApiScopes)
    .AddInMemoryClients(ConfigIdentity.Clients)
    .AddDeveloperSigningCredential(); // Solo en desarrollo

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseIdentityServer();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
