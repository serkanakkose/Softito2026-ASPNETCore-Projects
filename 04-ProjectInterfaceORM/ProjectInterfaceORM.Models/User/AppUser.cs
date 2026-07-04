using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace ProjectInterfaceORM.Models.User
{
    public class AppUser : IdentityUser<int>
    {
        public string FullName { get; set; } = string.Empty;
        public decimal WalletBalance { get; set; }
        public string? ProfileImageUrl { get; set; }

        public virtual ICollection<Reservation> Reservations { get; set; } = new HashSet<Reservation>();
    }
}
