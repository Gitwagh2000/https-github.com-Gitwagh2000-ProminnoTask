using Prominno.Application.DTOs.Common;
using Prominno.Application.DTOs.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prominno.Application.Interfaces
{
    public interface IProductService
    {
        Task CreateProductAsync( int sellerId,  CreateProductDto request);
        Task<PagedResponse<ProductResponseDto>> GetProductsAsync( int sellerId, int pageNumber, int pageSize);
        Task DeleteProductAsync(int sellerId, int productId);
    }
}
