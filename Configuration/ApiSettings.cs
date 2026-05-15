namespace GameCart.Configuration;

public class ApiSettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public string GamesEndpoint { get; set; } = "/api/games";
    public string CategoriesEndpoint { get; set; } = "/api/categories";
    public string OrdersEndpoint { get; set; } = "/api/orders";
    public int TimeoutSeconds { get; set; } = 30;
}
