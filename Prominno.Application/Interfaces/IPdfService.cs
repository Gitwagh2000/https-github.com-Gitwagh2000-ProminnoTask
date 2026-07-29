using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prominno.Application.Interfaces
{
    public interface IPdfService
    {
        Task<byte[]> GenerateProductPdfAsync(int sellerId, int productId);
    }
}
