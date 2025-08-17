using Bookworm.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Bookworm.Controllers
{
    [ApiController]
    [Route("api/admin/royalties")]
    
    public class RoyaltyController : ControllerBase
    {
        private readonly IRoyaltyService _royaltyService;

        public RoyaltyController(IRoyaltyService royaltyService)
        {
            _royaltyService = royaltyService;
        }

        [HttpGet("total")]
        public async Task<IActionResult> GetTotalRoyalties()
        {
            var data = await _royaltyService.GetTotalRoyaltiesAsync();
            return Ok(data);
        }

        [HttpGet("detailed")]
        public async Task<IActionResult> GetDetailedRoyalties()
        {
            var data = await _royaltyService.GetDetailedRoyaltiesAsync();
            return Ok(data);
        }
    }
}
