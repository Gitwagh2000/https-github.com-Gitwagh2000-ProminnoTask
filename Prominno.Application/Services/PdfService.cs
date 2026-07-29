using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Prominno.Application.Interfaces;
using Prominno.Infrastructure.Data;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using QuestPDF.Helpers;
using Prominno.Application.Exceptions;

namespace Prominno.Application.Services
{
    public class PdfService : IPdfService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public PdfService(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<byte[]> GenerateProductPdfAsync(int sellerId, int productId)
        {
            var product = await _context.Products
                .Include(x => x.Brands)
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.Id == productId &&
                    x.SellerId == sellerId);

            if (product == null)
                throw new NotFoundException("Product not found.");

            decimal totalPrice = product.Brands.Sum(x => x.Price);

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header()
                        .Text("Product Details")
                        .FontSize(22)
                        .Bold();

                    page.Content().Column(column =>
                    {
                        column.Spacing(10);

                        column.Item().Text($"Product Name : {product.ProductName}");
                        column.Item().Text($"Description : {product.ProductDescription}");

                        column.Item().PaddingTop(15);

                        if (!product.Brands.Any())
                        {
                            column.Item().Text("No brands available.");
                        }
                        else
                        {
                            foreach (var brand in product.Brands)
                            {
                                column.Item()
                                    .Border(1)
                                    .Padding(10)
                                    .Column(item =>
                                    {
                                        item.Item()
                                            .Text($"Brand : {brand.BrandName}")
                                            .Bold();

                                        item.Item()
                                            .Text($"Detail : {brand.Detail}");

                                        item.Item()
                                            .Text($"Price : ₹{brand.Price}");

                                        if (!string.IsNullOrWhiteSpace(brand.ImageUrl))
                                        {
                                            var imagePath = Path.Combine(
                                                _environment.WebRootPath,
                                                brand.ImageUrl.Replace("/", Path.DirectorySeparatorChar.ToString()));

                                            if (File.Exists(imagePath))
                                            {
                                                item.Item()
                                                    .Width(150)
                                                    .Image(imagePath);
                                            }
                                        }
                                    });
                            }
                        }

                        column.Item()
                            .PaddingTop(20)
                            .Text($"Total Price : ₹{totalPrice}")
                            .FontSize(18)
                            .Bold();
                    });
                });
            }).GeneratePdf();
        }
    }
}
