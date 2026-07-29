using Microsoft.EntityFrameworkCore;
using Prominno.Application.DTOs.Common;
using Prominno.Application.DTOs.Product;
using Prominno.Application.Exceptions;
using Prominno.Application.Interfaces;
using Prominno.Domain.Entities;
using Prominno.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prominno.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;


        private readonly IFileService _fileService;

        public ProductService(ApplicationDbContext context, IFileService fileService, ICurrentUserService currentUser)
        {
            _context = context;
            _fileService = fileService;
            _currentUser = currentUser;
        }

        public async Task CreateProductAsync(int sellerId, CreateProductDto request)
        {
            if (request.BrandNames.Count != request.Images.Count ||
                 request.BrandNames.Count != request.Prices.Count ||
                 request.BrandNames.Count != request.Details.Count)
            {
                throw new BadRequestException("Brand information is invalid.");
            }

            var product = new Product
            {
                SellerId = sellerId,
                ProductName = request.ProductName,
                ProductDescription = request.ProductDescription
            };

            _context.Products.Add(product);

            await _context.SaveChangesAsync();
            for (int i = 0; i < request.BrandNames.Count; i++)
            {
                var imagePath = await _fileService
                    .UploadBrandImageAsync(request.Images[i]);

                _context.Brands.Add(new Brand
                {
                    ProductId = product.Id,
                    BrandName = request.BrandNames[i],
                    Detail = request.Details[i],
                    Price = request.Prices[i],
                    ImageUrl = imagePath,
                    CreatedBy = _currentUser.UserName ?? "System",
                    CreatedOn = DateTime.Now,
                    IsActive = true,
                    IsDeleted = false,
                });
            }

            await _context.SaveChangesAsync();
        }

        public async Task<PagedResponse<ProductResponseDto>> GetProductsAsync( int sellerId, int pageNumber, int pageSize)
        {
            var query = _context.Products
                .Where(x => x.SellerId == sellerId);

            int totalRecords = await query.CountAsync();

            var products = await query
                .Include(x => x.Brands)
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var response = new PagedResponse<ProductResponseDto>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize),

                Data = products.Select(product => new ProductResponseDto
                {
                    ProductId = product.Id,
                    ProductName = product.ProductName,
                    ProductDescription = product.ProductDescription,
                    TotalPrice = product.Brands.Sum(b => b.Price),

                    Brands = product.Brands.Select(brand => new BrandResponseDto
                    {
                        BrandName = brand.BrandName,
                        Detail = brand.Detail,
                        ImageUrl = brand.ImageUrl,
                        Price = brand.Price
                    }).ToList()

                }).ToList()
            };

            return response;
        }
        public async Task DeleteProductAsync(int sellerId, int productId)
        {
            var product = await _context.Products
                .Include(p => p.Brands)
                .FirstOrDefaultAsync(p =>
                    p.Id == productId &&
                    p.SellerId == sellerId);

            if (product == null)
                throw new NotFoundException("Product not found.");


            foreach (var brand in product.Brands)
            {
                if (!string.IsNullOrWhiteSpace(brand.ImageUrl))
                {
                    var imagePath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        brand.ImageUrl.Replace("/", Path.DirectorySeparatorChar.ToString()));

                    if (File.Exists(imagePath))
                    {
                        File.Delete(imagePath);
                    }
                }
            }

            _context.Brands.RemoveRange(product.Brands);

            _context.Products.Remove(product);

            await _context.SaveChangesAsync();
        }

    }
}
