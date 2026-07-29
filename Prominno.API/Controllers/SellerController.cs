using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Prominno.Application.DTOs.Seller;
using Prominno.Application.Interfaces;

namespace Prominno.API.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "Admin")]
    public class SellerController : ControllerBase
    {
        private readonly ISellerService _sellerService;

        public SellerController(ISellerService sellerService)
        {
            _sellerService = sellerService;
        }

        [HttpPost("seller")]
        public async Task<IActionResult> CreateSeller(CreateSellerDto request)
        {
            await _sellerService.CreateSellerAsync(request);

            return Ok(new
            {
                Message = "Seller created successfully."
            });
        }

        [HttpGet("sellers")]
        public async Task<IActionResult> GetSellers( int pageNumber = 1,int pageSize = 10)
        {
            var response = await _sellerService.GetSellersAsync(pageNumber, pageSize);

            return Ok(response);
        }
    }
}
