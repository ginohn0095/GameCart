using GameCart.Models.ViewModels;
using GameCart.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GameCart.Controllers;

public class HomeController : Controller
{
    private readonly IGameService _gameService;
    private readonly ICategoryService _categoryService;

    public HomeController(IGameService gameService, ICategoryService categoryService)
    {
        _gameService = gameService;
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index()
    {
        var (featured, newReleases, topSellers, onSale, categories) = await (
            _gameService.GetFeaturedGamesAsync(6),
            _gameService.GetNewReleasesAsync(8),
            _gameService.GetTopSellersAsync(8),
            _gameService.GetOnSaleAsync(8),
            _categoryService.GetCategoriesAsync()
        ).WhenAll();

        var model = new HomeViewModel
        {
            FeaturedGames  = featured,
            NewReleases    = newReleases,
            TopSellers     = topSellers,
            OnSale         = onSale,
            Categories     = categories
        };

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}

// Extensión utilitaria para awaitar tuplas de tareas
file static class TaskExtensions
{
    public static async Task<(T1, T2, T3, T4, T5)> WhenAll<T1, T2, T3, T4, T5>(
        this (Task<T1> t1, Task<T2> t2, Task<T3> t3, Task<T4> t4, Task<T5> t5) tasks)
    {
        await Task.WhenAll(tasks.t1, tasks.t2, tasks.t3, tasks.t4, tasks.t5);
        return (tasks.t1.Result, tasks.t2.Result, tasks.t3.Result, tasks.t4.Result, tasks.t5.Result);
    }
}
