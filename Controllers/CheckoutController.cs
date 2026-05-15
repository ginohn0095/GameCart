using GameCart.Models.ViewModels;
using GameCart.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GameCart.Controllers;

public class CheckoutController : Controller
{
    private readonly ICartService _cartService;
    private readonly IOrderService _orderService;

    public CheckoutController(ICartService cartService, IOrderService orderService)
    {
        _cartService = cartService;
        _orderService = orderService;
    }

    // GET /Checkout
    public IActionResult Index()
    {
        var cart = _cartService.GetCart();

        if (cart.IsEmpty)
            return RedirectToAction("Index", "Cart");

        var model = new CheckoutViewModel
        {
            Cart = cart,
            Form = new CheckoutFormViewModel()
        };

        return View(model);
    }

    // POST /Checkout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CheckoutFormViewModel form)
    {
        var cart = _cartService.GetCart();

        if (cart.IsEmpty)
            return RedirectToAction("Index", "Cart");

        if (!ModelState.IsValid)
        {
            return View(new CheckoutViewModel { Cart = cart, Form = form });
        }

        var order = await _orderService.CreateOrderAsync(cart, form);

        if (order is null)
        {
            ModelState.AddModelError(string.Empty, "Ocurrió un error al procesar tu pedido. Inténtalo de nuevo.");
            return View(new CheckoutViewModel { Cart = cart, Form = form });
        }

        _cartService.ClearCart();
        return RedirectToAction(nameof(Confirmation), new { orderId = order.Id });
    }

    // GET /Checkout/Confirmation/5
    public async Task<IActionResult> Confirmation(int orderId)
    {
        var order = await _orderService.GetOrderByIdAsync(orderId);
        if (order is null) return NotFound();

        return View(new OrderConfirmationViewModel { Order = order });
    }
}
