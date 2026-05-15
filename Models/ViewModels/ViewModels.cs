using GameCart.Models.Domain;
using System.ComponentModel.DataAnnotations;

namespace GameCart.Models.ViewModels;

// ─── Catalog ─────────────────────────────────────────────────────────────────

public class CatalogViewModel
{
    public PagedResult<Game> Games { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public CatalogFilterViewModel Filter { get; set; } = new();
}

public class CatalogFilterViewModel
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public string? Genre { get; set; }
    public string? Platform { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string SortBy { get; set; } = "relevance";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;

    public string ToQueryString()
    {
        var parts = new List<string>();
        if (!string.IsNullOrEmpty(Search)) parts.Add($"search={Uri.EscapeDataString(Search)}");
        if (CategoryId.HasValue) parts.Add($"categoryId={CategoryId}");
        if (!string.IsNullOrEmpty(Genre)) parts.Add($"genre={Uri.EscapeDataString(Genre)}");
        if (!string.IsNullOrEmpty(Platform)) parts.Add($"platform={Uri.EscapeDataString(Platform)}");
        if (MinPrice.HasValue) parts.Add($"minPrice={MinPrice}");
        if (MaxPrice.HasValue) parts.Add($"maxPrice={MaxPrice}");
        if (!string.IsNullOrEmpty(SortBy)) parts.Add($"sortBy={SortBy}");
        parts.Add($"page={Page}");
        parts.Add($"pageSize={PageSize}");
        return string.Join("&", parts);
    }
}

public class GameDetailViewModel
{
    public Game Game { get; set; } = new();
    public List<Game> RelatedGames { get; set; } = new();
    public bool IsInCart { get; set; }
}

// ─── Cart ─────────────────────────────────────────────────────────────────────

public class CartViewModel
{
    public List<CartItemViewModel> Items { get; set; } = new();
    public decimal Subtotal => Items.Sum(i => i.Subtotal);
    public decimal Taxes => Math.Round(Subtotal * 0.16m, 2);
    public decimal Total => Subtotal + Taxes;
    public int ItemCount => Items.Sum(i => i.Quantity);
    public bool IsEmpty => !Items.Any();
}

public class CartItemViewModel
{
    public int GameId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string CoverImageUrl { get; set; } = string.Empty;
    public string Platform { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal Subtotal => UnitPrice * Quantity;
}

// ─── Checkout ─────────────────────────────────────────────────────────────────

public class CheckoutViewModel
{
    public CartViewModel Cart { get; set; } = new();
    public CheckoutFormViewModel Form { get; set; } = new();
}

public class CheckoutFormViewModel
{
    [Required(ErrorMessage = "El nombre completo es requerido")]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "El email es requerido")]
    [EmailAddress(ErrorMessage = "Email no válido")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La dirección es requerida")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ciudad es requerida")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "El país es requerido")]
    public string Country { get; set; } = string.Empty;

    [Required(ErrorMessage = "El código postal es requerido")]
    [RegularExpression(@"^\d{4,6}$", ErrorMessage = "Código postal no válido")]
    public string ZipCode { get; set; } = string.Empty;

    // Sección pago (el procesamiento real lo hará la API)
    [Required(ErrorMessage = "El número de tarjeta es requerido")]
    [CreditCard(ErrorMessage = "Número de tarjeta no válido")]
    public string CardNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre en la tarjeta es requerido")]
    public string CardName { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de expiración es requerida")]
    [RegularExpression(@"^(0[1-9]|1[0-2])\/\d{2}$", ErrorMessage = "Formato MM/YY")]
    public string ExpiryDate { get; set; } = string.Empty;

    [Required(ErrorMessage = "El CVV es requerido")]
    [RegularExpression(@"^\d{3,4}$", ErrorMessage = "CVV no válido")]
    public string Cvv { get; set; } = string.Empty;
}

// ─── Home ─────────────────────────────────────────────────────────────────────

public class HomeViewModel
{
    public List<Game> FeaturedGames { get; set; } = new();
    public List<Game> NewReleases { get; set; } = new();
    public List<Game> TopSellers { get; set; } = new();
    public List<Game> OnSale { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
}

// ─── Order Confirmation ───────────────────────────────────────────────────────

public class OrderConfirmationViewModel
{
    public Order Order { get; set; } = new();
}
