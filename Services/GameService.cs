using System.Text;
using System.Text.Json;
using GameCart.Configuration;
using GameCart.Models.Domain;
using GameCart.Models.ViewModels;
using GameCart.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace GameCart.Services;

public class GameService : IGameService
{
    private readonly HttpClient _httpClient;
    private readonly ApiSettings _apiSettings;
    private readonly ILogger<GameService> _logger;

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public GameService(HttpClient httpClient, IOptions<ApiSettings> apiSettings, ILogger<GameService> logger)
    {
        _httpClient = httpClient;
        _apiSettings = apiSettings.Value;
        _logger = logger;
    }

    public async Task<PagedResult<Game>> GetGamesAsync(CatalogFilterViewModel filter)
    {
        try
        {
            var url = $"{_apiSettings.GamesEndpoint}?{filter.ToQueryString()}";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<PagedResult<Game>>(json, _jsonOptions)
                   ?? new PagedResult<Game>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching games with filter {@Filter}", filter);
            return new PagedResult<Game>();
        }
    }

    public async Task<Game?> GetGameByIdAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_apiSettings.GamesEndpoint}/{id}");
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Game>(json, _jsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching game {GameId}", id);
            return null;
        }
    }

    public async Task<List<Game>> GetFeaturedGamesAsync(int count = 6)
        => await GetGameListAsync($"{_apiSettings.GamesEndpoint}/featured?count={count}");

    public async Task<List<Game>> GetNewReleasesAsync(int count = 8)
        => await GetGameListAsync($"{_apiSettings.GamesEndpoint}/new-releases?count={count}");

    public async Task<List<Game>> GetTopSellersAsync(int count = 8)
        => await GetGameListAsync($"{_apiSettings.GamesEndpoint}/top-sellers?count={count}");

    public async Task<List<Game>> GetOnSaleAsync(int count = 8)
        => await GetGameListAsync($"{_apiSettings.GamesEndpoint}/on-sale?count={count}");

    public async Task<List<Game>> GetRelatedGamesAsync(int gameId, int count = 4)
        => await GetGameListAsync($"{_apiSettings.GamesEndpoint}/{gameId}/related?count={count}");

    private async Task<List<Game>> GetGameListAsync(string url)
    {
        try
        {
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Game>>(json, _jsonOptions) ?? new List<Game>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching games from {Url}", url);
            return new List<Game>();
        }
    }
}

public class CategoryService : ICategoryService
{
    private readonly HttpClient _httpClient;
    private readonly ApiSettings _apiSettings;
    private readonly ILogger<CategoryService> _logger;

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public CategoryService(HttpClient httpClient, IOptions<ApiSettings> apiSettings, ILogger<CategoryService> logger)
    {
        _httpClient = httpClient;
        _apiSettings = apiSettings.Value;
        _logger = logger;
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync(_apiSettings.CategoriesEndpoint);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Category>>(json, _jsonOptions) ?? new();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching categories");
            return new();
        }
    }

    public async Task<Category?> GetCategoryByIdAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_apiSettings.CategoriesEndpoint}/{id}");
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Category>(json, _jsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching category {CategoryId}", id);
            return null;
        }
    }
}
