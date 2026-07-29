using Prominno.Application.DTOs.Common;
using Prominno.Application.DTOs.Seller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prominno.Application.Interfaces
{
    public interface ISellerService
    {
        Task CreateSellerAsync(CreateSellerDto request);
        Task<PagedResponse<SellerListDto>> GetSellersAsync( int pageNumber, int pageSize);
    }
}
