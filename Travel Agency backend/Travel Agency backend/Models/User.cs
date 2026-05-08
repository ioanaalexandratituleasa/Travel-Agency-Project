using System.ComponentModel.DataAnnotations;

namespace Travel_Agency_backend.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public string Role { get; set; } 


        public virtual ICollection<Booking> Bookings { get; set; }
        public virtual ICollection<Wishlist> Wishlists { get; set; }
    }
}
