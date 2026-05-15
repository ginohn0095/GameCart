using GameCart.Models.Domain;
using GameCart.Models.ViewModels;

namespace GameCart.Services.Interfaces;

public interface IGameService
{
    Task<PagedResult<Game>> GetGamesAsync(CatalogFilterViewModel filter);
    Task<Game?> GetGameByIdAsync(int id);
    Task<List<Game>> GetFeaturedGamesAsync(int count = 6);
    Task<List<Game>> GetNewReleasesAsync(int count = 8);
    Task<List<Game>> GetTopSellersAsync(int count = 8);
    Task<List<Game>> GetOnSaleAsync(int count = 8);
    Task<List<Game>> GetRelatedGamesAsync(int gameId, int count = 4);
}

public interface ICategoryService
{
    Task<List<Category>> GetCategoriesAsync();
    Task<Category?> GetCategoryByIdAsync(int id);
}

public interface IOrderService
{
    Task<Order?> CreateOrderAsync(CartViewModel cart, CheckoutFormViewModel form);
    Task<Order?> GetOrderByIdAsync(int orderId);
}

public interface ICartService
{
    CartViewModel GetCart();
    void AddItem(CartItemViewModel item);
    void RemoveItem(int gameId);
    void UpdateQuantity(int gameId, int quantity);
    void ClearCart();
    int GetItemCount();
}
