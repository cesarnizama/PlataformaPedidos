

using Microsoft.Extensions.DependencyInjection;
using Payment.Application.Interfaces;
using Payment.Infrastructure.Providers;

namespace Payment.Infrastructure.Factory
{
    public class PaymentProviderFactory : IPaymentProviderFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public PaymentProviderFactory(IServiceProvider serviceProvider)
        {
            this._serviceProvider = serviceProvider;
        }

        public IPaymentProvider GetProvider(string method)
        {

            return method.ToLower() switch
            {
                "safetypay" => _serviceProvider.GetRequiredService<MockSafetypayProvider>(),
                "paypal" => _serviceProvider.GetRequiredService<MockPaypalProvider>()
            };
        }
    }
}
