using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Travel_Agency_backend.Models
{
    public class Payment
    {
        [Key]
        public int ID { get; set; }

        public int BookingID { get; set; }
        [ForeignKey("BookingID")]
        public virtual Booking Booking { get; set; }

        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } 
        public string Status { get; set; }
    }
}
