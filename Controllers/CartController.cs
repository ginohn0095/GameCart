using GameCart.Models.ViewModels;
using GameCart.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GameCart.Controllers;

public class CartController : Controller
{
    private readonly ICartService _cartService;
    private readonly IGameService _gameService;

    public CartController(ICartService cartService, IGameService gameService)
    {
        _cartService = cartService;
        _gameService = gameService;
    }

    // GET /Cart
    public IActionResult Index()
    {
        var cart = _cartService.GetCart();
        return View(cart);
    }

    // POST /Cart/Add
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int gameId, int quantity = 1)
    {
        var game = await _gameService.GetGameByIdAsync(gameId);
        if (game is null)
            return NotFound();

        var item = new CartItemViewModel
        {
            GameId       = game.Id,
            Title        = game.Title,
            CoverImageUrl = game.CoverImageUrl,
            Platform     = game.Platform,
            Genre        = game.Genre,
            UnitPrice    = game.FinalPrice,
            Quantity     = quantity
        };

        _cartService.AddItem(item);

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Ok(new { success = true, cartCount = _cartService.GetItemCount() });

        TempData["SuccessMessage"] = $"'{game.Title}' añadido al carrito.";
        return RedirectToAction("Detail", "Catalog", new { id = gameId });
    }

    // POST /Cart/Remove
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int gameId)
    {
        _cartService.RemoveItem(gameId);

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Ok(new { success = true, cartCount = _cartService.GetItemCount() });

        return RedirectToAction(nameof(Index));
    }

    // POST /Cart/UpdateQuantity
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateQuantity(int gameId, int quantity)
    {
        _cartService.UpdateQuantity(gameId, quantity);
        var cart = _cartService.GetCart();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            var item = cart.Items.FirstOrDefault(i => i.GameId == gameId);
            return Ok(new
            {
                success    = true,
                cartCount  = cart.ItemCount,
                subtotal   = cart.Subtotal,
                taxes      = cart.Taxes,
                total      = cart.Total,
                itemSubtotal = item?.Subtotal ?? 0
            });
        }

        return RedirectToAction(nameof(Index));
    }

    // GET /Cart/Summary  (partial para el mini-cart del navbar)
    public IActionResult Summary()
    {
        var cart = _cartService.GetCart();
        return PartialView("_CartSummary", cart);
    }
}
