using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prominno.Application.Interfaces
{
    public interface ICurrentUserService
    {
        string? UserName { get; }

        int? UserId { get; }

        string? Email { get; }
    }
}
