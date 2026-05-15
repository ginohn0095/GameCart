using System.Text.Json;
using GameCart.Models.ViewModels;
using GameCart.Services.Interfaces;

namespace GameCart.Services;

public class CartService : ICartService
{
    private const string CartSessionKey = "GameCart_Cart";
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<CartService> _logger;

    public CartService(IHttpContextAccessor httpContextAccessor, ILogger<CartService> logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    private ISession Session => _httpContextAccessor.HttpContext!.Session;

    public CartViewModel GetCart()
    {
        var json = Session.GetString(CartSessionKey);
        if (string.IsNullOrEmpty(json)) return new CartViewModel();

        return JsonSerializer.Deserialize<CartViewModel>(json) ?? new CartViewModel();
    }

    public void AddItem(CartItemViewModel item)
    {
        var cart = GetCart();
        var existing = cart.Items.FirstOrDefault(i => i.GameId == item.GameId);

        if (existing is not null)
        {
            existing.Quantity += item.Quantity;
        }
        else
        {
            cart.Items.Add(item);
        }

        SaveCart(cart);
    }

    public void RemoveItem(int gameId)
    {
        var cart = GetCart();
        cart.Items.RemoveAll(i => i.GameId == gameId);
        SaveCart(cart);
    }

    public void UpdateQuantity(int gameId, int quantity)
    {
        var cart = GetCart();
        var item = cart.Items.FirstOrDefault(i => i.GameId == gameId);

        if (item is null) return;

        if (quantity <= 0)
            cart.Items.Remove(item);
        else
            item.Quantity = quantity;

        SaveCart(cart);
    }

    public void ClearCart()
    {
        Session.Remove(CartSessionKey);
    }

    public int GetItemCount()
    {
        return GetCart().ItemCount;
    }

    private void SaveCart(CartViewModel cart)
    {
        var json = JsonSerializer.Serialize(cart);
        Session.SetString(CartSessionKey, json);
    }
}
