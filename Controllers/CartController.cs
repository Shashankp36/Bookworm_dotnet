using Bookworm.Configuration;
using Bookworm.Dto;
using Bookworm.Model;
using Bookworm.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bookworm.Controllers
{
    [ApiController]
    [Route("api/cart")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        private readonly ICartItemService _cartItemService;
        private readonly IUserService _userService;
        private readonly IProductService _productService;
        private readonly IDiscountService _discountService;
        private readonly SessionUserProvider _provider;

        public CartController(
            ICartService cartService,
            ICartItemService cartItemService,
            IUserService userService,
            IProductService productService,
            IDiscountService discountService,
            SessionUserProvider provider
        )
        {
            _cartService = cartService;
            _cartItemService = cartItemService;
            _userService = userService;
            _productService = productService;
            _discountService = discountService;
            _provider = provider;
        }

        [HttpGet("user/ensure")]
        public async Task<ActionResult<Cart>> EnsureCartForUser()
        {
            var user = await _provider.GetCurrentUserAsync(HttpContext);
            if (user == null) return BadRequest();

            var existingCart = await _cartService.GetCartByUserIdAsync(user.UserId);
            if (existingCart != null)
                return Ok(existingCart);

            var createdCart = await _cartService.CreateCartForUserAsync(user);
            return Ok(createdCart);
        }

        [Authorize]
        [HttpGet("user")]
        public async Task<ActionResult<Cart>> GetCartByUser()
        {
            var user = await _provider.GetCurrentUserAsync(HttpContext);
            if (user == null) return BadRequest();

            var cart = await _cartService.GetCartByUserIdAsync(user.UserId);
            if (cart == null) return NotFound();

            return Ok(cart);
        }

        [HttpGet("items")]
        public async Task<ActionResult<List<CartItem>>> GetCartItems()
        {
            var user = await _provider.GetCurrentUserAsync(HttpContext);
            if (user == null) return BadRequest();

            var cart = await _cartService.GetCartByUserIdAsync(user.UserId);
            if (cart == null) return NotFound();

            var items = await _cartItemService.GetItemsByCartIdAsync(cart.CartId);
            return Ok(items);
        }

        [HttpPost("items")]
        public async Task<ActionResult<CartItem>> AddItem([FromBody] AddCartItemRequest addCartItem)
        {
            var user = await _provider.GetCurrentUserAsync(HttpContext);
            if (user == null) return BadRequest();

            var cart = await _cartService.GetCartByUserIdAsync(user.UserId);
            var product = await _productService.GetProductByIdAsync(addCartItem.ProductId);

            if (cart == null || product == null) return BadRequest();

            var item = await _cartItemService.AddOrUpdateItemAsync(cart, addCartItem, product);
            return Ok(item);
        }

        [HttpDelete("items/product/{productId}")]
        public async Task<IActionResult> RemoveItemByProduct(int productId)
        {
            var user = await _provider.GetCurrentUserAsync(HttpContext);
            if (user == null) return BadRequest();

            var cart = await _cartService.GetCartByUserIdAsync(user.UserId);
            if (cart == null) return NotFound();

            await _cartItemService.DeleteCartItemAsync(productId, cart.CartId);
            return NoContent();
        }

        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            var user = await _provider.GetCurrentUserAsync(HttpContext);
            if (user == null) return BadRequest();

            var cart = await _cartService.GetCartByUserIdAsync(user.UserId);
            if (cart == null) return NotFound();

            await _cartItemService.ClearCartAsync(cart.CartId);
            return NoContent();
        }

        [HttpGet("total")]
        public async Task<ActionResult<decimal>> GetCartTotal()
        {
            var user = await _provider.GetCurrentUserAsync(HttpContext);
            if (user == null) return BadRequest();

            var cart = await _cartService.GetCartByUserIdAsync(user.UserId);
            if (cart == null) return NotFound();

            var total =  _cartService.CalculateCartTotal(cart);
            return Ok(total);
        }

        [HttpPost("checkout")]
        public async Task<ActionResult<string>> CheckoutCart()
        {
            var user = await _provider.GetCurrentUserAsync(HttpContext);
            if (user == null) return BadRequest();

            var cart = await _cartService.GetCartByUserIdAsync(user.UserId);
            if (cart == null) return NotFound();

            await _cartItemService.ClearCartAsync(cart.CartId);
            return Ok("Checkout complete. Cart cleared.");
        }

        [HttpGet("all")]
        public async Task<ActionResult<List<Cart>>> GetAllCarts()
        {
            var carts = await _cartService.GetAllCartsAsync();
            return Ok(carts);
        }
    }
}
