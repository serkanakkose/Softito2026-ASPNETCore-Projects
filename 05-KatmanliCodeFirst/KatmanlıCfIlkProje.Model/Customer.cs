using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace KatmanlıCfIlkProje.Model
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }
        [Required]
        [StringLength (50)]
        public string LastName { get; set; }
        [Required]
        [StringLength (11)]
        public string IdentityNumber { get; set; }
        [StringLength (15)]
        public string phoneNumber { get; set; }

        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        public ICollection<Reservation> Reservations { get; set; }

    }
}
