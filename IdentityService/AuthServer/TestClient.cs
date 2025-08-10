using Duende.IdentityServer.Stores;

public class TestClient
{
    private readonly IClientStore _clientStore;

    public TestClient(IClientStore clientStore)
    {
        _clientStore = clientStore;
    }

    public async Task<bool> ClientExists(string clientId)
    {
        var client = await _clientStore.FindEnabledClientByIdAsync(clientId);
        return client != null;
    }
}
