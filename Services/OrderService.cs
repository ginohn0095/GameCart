using System.Text;
using System.Text.Json;
using GameCart.Configuration;
using GameCart.Models.Domain;
using GameCart.Models.ViewModels;
using GameCart.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace GameCart.Services;

public class OrderService : IOrderService
{
    private readonly HttpClient _httpClient;
    private readonly ApiSettings _apiSettings;
    private readonly ILogger<OrderService> _logger;

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public OrderService(HttpClient httpClient, IOptions<ApiSettings> apiSettings, ILogger<OrderService> logger)
    {
        _httpClient = httpClient;
        _apiSettings = apiSettings.Value;
        _logger = logger;
    }

    public async Task<Order?> CreateOrderAsync(CartViewModel cart, CheckoutFormViewModel form)
    {
        try
        {
            var payload = new
            {
                Items = cart.Items.Select(i => new
                {
                    GameId = i.GameId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }),
                ShippingInfo = new
                {
                    FullName = form.FullName,
                    Email = form.Email,
                    Address = form.Address,
                    City = form.City,
                    Country = form.Country,
                    ZipCode = form.ZipCode
                },
                // Nota: el número de tarjeta NUNCA se envía completo. 
                // La API debe usar tokenización (Stripe, etc.)
                // Solo enviamos los últimos 4 dígitos para referencia
                PaymentLastFour = form.CardNumber[^4..],
                Total = cart.Total
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(_apiSettings.OrdersEndpoint, content);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Order>(responseJson, _jsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating order");
            return null;
        }
    }

    public async Task<Order?> GetOrderByIdAsync(int orderId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_apiSettings.OrdersEndpoint}/{orderId}");
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Order>(json, _jsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching order {OrderId}", orderId);
            return null;
        }
    }
}
