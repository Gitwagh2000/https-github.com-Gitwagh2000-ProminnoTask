using Microsoft.EntityFrameworkCore;
using Prominno.Application.DTOs.Auth;
using Prominno.Application.Exceptions;
using Prominno.Application.Interfaces;
using Prominno.Domain.Enums;
using Prominno.Infrastructure.Authentication;
using Prominno.Infrastructure.Data;

namespace Prominno.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IJwtTokenGenerator _jwt;

        public AuthService(ApplicationDbContext context,IJwtTokenGenerator jwt)
        {
            _context = context;
            _jwt = jwt;
        }

        public async Task<LoginResponseDto> AdminLoginAsync(LoginRequestDto request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.Email == request.Email &&
                    x.Role == UserRole.Admin);

            if (user == null)
                throw new UnauthorizedException("Invalid email or password.");

            bool validPassword = BCrypt.Net.BCrypt.Verify(
                request.Password,
                user.PasswordHash);

            if (!validPassword)
                throw new UnauthorizedException("Invalid email or password.");

            return new LoginResponseDto
            {
                AccessToken = _jwt.GenerateToken(user),
                Name = user.Name,
                Email = user.Email,
                Role = user.Role.ToString()
            };
        }

        public async Task<LoginResponseDto> SellerLoginAsync(LoginRequestDto request)
        {
            var seller = await _context.Users
                .FirstOrDefaultAsync(x =>
           x.Email == request.Email &&
           x.Role == UserRole.Seller);

            if (seller == null)
                throw new UnauthorizedException("Invalid email or password.");

            bool validPassword = BCrypt.Net.BCrypt.Verify(
                request.Password,
                seller.PasswordHash);

            if (!validPassword)
                throw new UnauthorizedException("Invalid email or password.");

            return new LoginResponseDto
            {
                AccessToken = _jwt.GenerateToken(seller),
                Name = seller.Name,
                Email = seller.Email,
                Role = seller.Role.ToString()
            };
        }
    }
}