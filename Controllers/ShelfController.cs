using Bookworm.Configuration;
using Bookworm.Dto;
using Bookworm.Model;
using Bookworm.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bookworm.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShelfController : ControllerBase
    {
        private readonly IShelfService _shelfService;
        private readonly IShelfItemService _shelfItemService;
        private readonly SessionUserProvider _provider;

        public ShelfController(
            IShelfService shelfService,
            IShelfItemService shelfItemService,
            SessionUserProvider provider)
        {
            _shelfService = shelfService;
            _shelfItemService = shelfItemService;
            _provider = provider;
        }

        // ---------- Create or update a shelf ----------
        [HttpPost]
        public async Task<ActionResult<Shelf>> CreateOrUpdateShelf([FromBody] Shelf shelf)
        {
            var savedShelf = await _shelfService.CreateOrUpdateShelfAsync(shelf);
            return Ok(savedShelf);
        }

        // ---------- Get shelf by current logged-in user ----------
        [HttpGet("current")]
        public async Task<IActionResult> GetShelf()
        {
            var user = await _provider.GetCurrentUserAsync(HttpContext);
            if (user == null)
                return Unauthorized("User not logged in");

            var shelf = await _shelfService.GetShelfByUserIdAsync(user.UserId);
            if (shelf == null)
                return NotFound("Shelf not found");

            return Ok(shelf);
        }

        // ---------- Add item to shelf ----------
        [HttpPost("items")]
        public async Task<ActionResult<ShelfItem>> AddShelfItem([FromBody] ShelfItem item)
        {
            var savedItem = await _shelfItemService.SaveShelfItemAsync(item);
            return Ok(savedItem);
        }

        // ---------- Delete item from shelf ----------
        [HttpDelete("items/{itemId}")]
        public async Task<ActionResult> DeleteShelfItem(int itemId)
        {
            await _shelfItemService.DeleteShelfItemAsync(itemId);
            return Ok("Shelf item deleted");
        }

        // ---------- Get user's shelf with purchased & rented items ----------
        [HttpGet("myshelf")]
        public async Task<ActionResult> GetUserShelf()
        {
            var user = await _provider.GetCurrentUserAsync(HttpContext);
            if (user == null)
                return Unauthorized("User not logged in");

            var shelf = await _shelfService.GetShelfByUserIdAsync(user.UserId);
            if (shelf == null)
                return NotFound("Shelf not found");

            var purchasedItems = await _shelfItemService.GetPurchasedItemsByShelfIdAsync(shelf.ShelfId);
            var rentedItems = await _shelfItemService.GetRentedItemsByShelfIdAsync(shelf.ShelfId);

            var purchasedDTOs = purchasedItems.Select(pi => new ShelfItemDTO(pi)).ToList();
            var rentedDTOs = rentedItems.Select(ri => new ShelfItemDTO(ri)).ToList();

            var response = new
            {
                purchasedItems = purchasedDTOs,
                rentedItems = rentedDTOs
            };

            return Ok(response);
        }
    }
}
