using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Travel_Agency_backend.Models
{
    public class Image
    {
        [Key]
        public int ID { get; set; }

        public int DestinationID { get; set; }
        [ForeignKey("DestinationID")]
        public virtual Destination Destination { get; set; }

        [Required]
        public string ImageURL { get; set; }
    }
}
