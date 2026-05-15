using GameCart.Configuration;
using GameCart.Services;
using GameCart.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ─── MVC ─────────────────────────────────────────────────────────────────────
builder.Services.AddControllersWithViews();

// ─── Session (carrito) ────────────────────────────────────────────────────────
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout        = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly    = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite    = SameSiteMode.Lax;
});
builder.Services.AddHttpContextAccessor();

// ─── API Settings ─────────────────────────────────────────────────────────────
builder.Services.Configure<ApiSettings>(
    builder.Configuration.GetSection("ApiSettings"));

var apiBase = builder.Configuration["ApiSettings:BaseUrl"]!;
var timeout  = TimeSpan.FromSeconds(
    builder.Configuration.GetValue<int>("ApiSettings:TimeoutSeconds", 30));

// ─── HttpClients ──────────────────────────────────────────────────────────────
builder.Services.AddHttpClient<IGameService, GameService>(c =>
{
    c.BaseAddress = new Uri(apiBase);
    c.Timeout     = timeout;
    c.DefaultRequestHeaders.Add("Accept", "application/json");
});

builder.Services.AddHttpClient<ICategoryService, CategoryService>(c =>
{
    c.BaseAddress = new Uri(apiBase);
    c.Timeout     = timeout;
    c.DefaultRequestHeaders.Add("Accept", "application/json");
});

builder.Services.AddHttpClient<IOrderService, OrderService>(c =>
{
    c.BaseAddress = new Uri(apiBase);
    c.Timeout     = timeout;
    c.DefaultRequestHeaders.Add("Accept", "application/json");
});

// ─── Cart (Scoped — vive por request, lee de Session) ─────────────────────────
builder.Services.AddScoped<ICartService, CartService>();

// ─── Build ────────────────────────────────────────────────────────────────────
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
