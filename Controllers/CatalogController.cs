using GameCart.Models.ViewModels;
using GameCart.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GameCart.Controllers;

public class CatalogController : Controller
{
    private readonly IGameService _gameService;
    private readonly ICategoryService _categoryService;
    private readonly ICartService _cartService;

    public CatalogController(
        IGameService gameService,
        ICategoryService categoryService,
        ICartService cartService)
    {
        _gameService = gameService;
        _categoryService = categoryService;
        _cartService = cartService;
    }

    // GET /Catalog
    public async Task<IActionResult> Index([FromQuery] CatalogFilterViewModel filter)
    {
        var gamesTask      = _gameService.GetGamesAsync(filter);
        var categoriesTask = _categoryService.GetCategoriesAsync();

        await Task.WhenAll(gamesTask, categoriesTask);

        var model = new CatalogViewModel
        {
            Games      = gamesTask.Result,
            Categories = categoriesTask.Result,
            Filter     = filter
        };

        // Soporte para peticiones AJAX (paginación / filtros)
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("_GameGrid", model);

        return View(model);
    }

    // GET /Catalog/Detail/5
    public async Task<IActionResult> Detail(int id)
    {
        var gameTask   = _gameService.GetGameByIdAsync(id);
        var relatedTask = _gameService.GetRelatedGamesAsync(id);

        await Task.WhenAll(gameTask, relatedTask);

        if (gameTask.Result is null) return NotFound();

        var cart = _cartService.GetCart();

        var model = new GameDetailViewModel
        {
            Game         = gameTask.Result,
            RelatedGames = relatedTask.Result,
            IsInCart     = cart.Items.Any(i => i.GameId == id)
        };

        return View(model);
    }

    // POST /Catalog/QuickAdd  (AJAX)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult QuickAdd([FromBody] QuickAddRequest request)
    {
        if (request.Game is null)
            return BadRequest(new { success = false, message = "Datos inválidos" });

        _cartService.AddItem(request.Game);
        var count = _cartService.GetItemCount();

        return Ok(new { success = true, cartCount = count });
    }
}

public class QuickAddRequest
{
    public CartItemViewModel? Game { get; set; }
}
