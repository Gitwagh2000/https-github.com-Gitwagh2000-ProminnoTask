using Prominno.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prominno.Application.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto> AdminLoginAsync(LoginRequestDto request);

        Task<LoginResponseDto> SellerLoginAsync(LoginRequestDto request);
    }
}
