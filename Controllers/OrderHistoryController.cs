using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Bookworm.Dto;
using Bookworm.Services;
using Bookworm.Configuration;

namespace Bookworm.Controllers
{
    [ApiController]
    [Route("api/{controller}")]
    public class OrderHistoryController : ControllerBase
    {
        private readonly IOrderHistoryService _orderHistoryService;
        private readonly SessionUserProvider _provider;

        public OrderHistoryController(IOrderHistoryService orderHistoryService, SessionUserProvider provider)
        {
            _orderHistoryService = orderHistoryService;
            _provider = provider;
        }

        [HttpGet("user")]
        public async Task<ActionResult<List<OrderItemHistoryDTO>>> GetUserOrderHistory()
        {
            var currentUser = await _provider.GetCurrentUserAsync(HttpContext);
            if (currentUser == null)
                return Unauthorized();

            var history = await _orderHistoryService.GetOrderHistoryByUserIdAsync(currentUser.UserId);

            return Ok(history);
        }
    }
}
