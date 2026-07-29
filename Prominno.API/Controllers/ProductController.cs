using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Prominno.Application.DTOs.Product;
using Prominno.Application.Interfaces;
using Prominno.Domain.Entities;
using System.Security.Claims;

namespace Prominno.API.Controllers
{
    [ApiController]
    [Route("api/product")]
    [Authorize(Roles = "Seller")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IPdfService _pdfService;

        public ProductController(IProductService productService, IPdfService pdfService)
        {
            _productService = productService;
            _pdfService = pdfService;
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct([FromForm] CreateProductDto request)
        {
            int sellerId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            await _productService.CreateProductAsync(
                sellerId,
                request);

            return Ok(new
            {
                Message = "Product created successfully."
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts( int pageNumber = 1,int pageSize = 10)
        {
            int sellerId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var response = await _productService.GetProductsAsync(
                sellerId,
                pageNumber,
                pageSize);

            return Ok(response);
        }

        [HttpGet("{productId}/pdf")]
        public async Task<IActionResult> ViewPdf(int productId)
        {
            int sellerId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var pdf = await _pdfService.GenerateProductPdfAsync(
                sellerId,
                productId);

            return File(
                pdf,
                "application/pdf",
                $"Product_{productId}.pdf");
        }

        [HttpDelete("{productId}")]
        public async Task<IActionResult> DeleteProduct(int productId)
        {
            int sellerId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            await _productService.DeleteProductAsync(sellerId, productId);

            return Ok(new
            {
                message = "Product deleted successfully."
            });
        }
    }
}
