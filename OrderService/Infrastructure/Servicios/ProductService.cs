

using System.Net.Http.Json;
using Application.Dtos;
using Application.Interfaces;
using Application.Exceptions;
using Polly.CircuitBreaker;
using Polly.Timeout;

namespace Infrastructure.Servicios
{
    public class ProductService: IProductService
    {
        private readonly HttpClient _httpClient;

        public ProductService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<ProductDto?> GetProductById(string productId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/Product/{productId}");
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    throw new NotFoundException("No se encontro el producto");
                }
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<ProductDto>();
            }
            catch (BrokenCircuitException)
            {
                Console.WriteLine("Circuit Breaker abierto: No se pueden consultar eventos por ahora.");
                throw;
            }
            catch (TimeoutRejectedException)
            {
                Console.WriteLine("Timeout al intentar conectarse con el servicio de eventos.");
                throw;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error HTTP al consultar eventos: {ex.Message}");
                throw;
            }
            catch (NotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado : {ex.Message}");
                throw;
            }
        }


    }
}
