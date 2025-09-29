using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace TransportAccounting.Domain.Entities
{
    public class User : IdentityUser<Guid>
    {
        public string? FullName { get; set; }
        public string? RoleDescription { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
