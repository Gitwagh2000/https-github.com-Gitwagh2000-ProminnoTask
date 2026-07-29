using Microsoft.AspNetCore.Http;
using Prominno.Application.Interfaces;
using System.Security.Claims;

namespace Prominno.Application.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(
            IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }


        public string? UserName =>
            _httpContextAccessor.HttpContext?
            .User?
            .FindFirst(ClaimTypes.Name)?
            .Value;


        public int? UserId
        {
            get
            {
                var id = _httpContextAccessor.HttpContext?
                    .User?
                    .FindFirst(ClaimTypes.NameIdentifier)?
                    .Value;

                return id != null ? int.Parse(id) : null;
            }
        }


        public string? Email =>
            _httpContextAccessor.HttpContext?
            .User?
            .FindFirst(ClaimTypes.Email)?
            .Value;
    }
}
