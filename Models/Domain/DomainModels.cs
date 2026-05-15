namespace GameCart.Models.Domain;

public class Game
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Developer { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
    public string CoverImageUrl { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string Platform { get; set; } = string.Empty;
    public DateTime ReleaseDate { get; set; }
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
    public bool IsAvailable { get; set; }
    public List<string> Screenshots { get; set; } = new();
    public List<string> Tags { get; set; } = new();

    public decimal FinalPrice => DiscountPrice.HasValue && DiscountPrice < Price
        ? DiscountPrice.Value
        : Price;

    public bool HasDiscount => DiscountPrice.HasValue && DiscountPrice < Price;

    public int DiscountPercentage =>
        HasDiscount ? (int)(100 - (FinalPrice / Price * 100)) : 0;
}

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string IconUrl { get; set; } = string.Empty;
    public int GameCount { get; set; }
}

public class Order
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public List<OrderItem> Items { get; set; } = new();
    public decimal Total { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public ShippingInfo? ShippingInfo { get; set; }
}

public class OrderItem
{
    public int GameId { get; set; }
    public string GameTitle { get; set; } = string.Empty;
    public string CoverImageUrl { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal => Quantity * UnitPrice;
}

public class ShippingInfo
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
}

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}
