using Microsoft.EntityFrameworkCore;
using Prominno.Application.DTOs.Common;
using Prominno.Application.DTOs.Seller;
using Prominno.Application.Exceptions;
using Prominno.Application.Interfaces;
using Prominno.Domain.Entities;
using Prominno.Domain.Enums;
using Prominno.Infrastructure.Data;

namespace Prominno.Application.Services
{
    public class SellerService : ISellerService
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public SellerService(ApplicationDbContext context , ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task CreateSellerAsync(CreateSellerDto request)
        {
        
            bool emailExists = await _context.Users
                .AnyAsync(x => x.Email == request.Email);

            if (emailExists)
                throw new BadRequestException("Email already exists.");

         
            var seller = new User
            {
                Name = request.Name,
                Email = request.Email,
                MobileNumber = request.MobileNumber,
                Country = request.Country,
                State = request.State,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = UserRole.Seller,
                CreatedBy= _currentUser.UserName ?? "System",
                CreatedOn = DateTime.Now,
                IsActive = true,
                IsDeleted = false,
            };

            _context.Users.Add(seller);

            await _context.SaveChangesAsync();

       
            foreach (var skillId in request.SkillIds)
            {
                _context.SellerSkills.Add(new SellerSkill
                {
                    SellerId = seller.Id,
                    SkillId = skillId,

                });
            }

            await _context.SaveChangesAsync();
        }

        public async Task<PagedResponse<SellerListDto>> GetSellersAsync(int pageNumber,int pageSize)
        {
            var query = _context.Users
                .Where(x => x.Role == UserRole.Seller);

            int totalRecords = await query.CountAsync();

            var sellers = await query
                .Include(x => x.SellerSkills)
                    .ThenInclude(x => x.Skill)
                    .AsNoTracking()
                .OrderBy(x => x.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var response = new PagedResponse<SellerListDto>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize),

                Data = sellers.Select(x => new SellerListDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Email = x.Email,
                    MobileNumber = x.MobileNumber,
                    Country = x.Country,
                    State = x.State,
                    Skills = x.SellerSkills
                        .Select(s => s.Skill.Name)
                        .ToList()
                }).ToList()
            };

            return response;
        }
    }
}
