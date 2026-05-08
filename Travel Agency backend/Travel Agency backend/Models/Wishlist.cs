using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Travel_Agency_backend.Models
{
    public class Wishlist
    {
        [Key]
        public int ID { get; set; }

        public int UserID { get; set; }
        [ForeignKey("UserID")]
        public virtual User User { get; set; }

        public int DestinationID { get; set; }
        [ForeignKey("DestinationID")]
        public virtual Destination Destination { get; set; }

        public DateTime AddedDate { get; set; } = DateTime.Now;
    }
}
