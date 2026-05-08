using System.ComponentModel.DataAnnotations;

namespace Travel_Agency_backend.Models
{
    public class Categories
    {
        [Key] 
        public int ID { get; set; }

        [Required] 
        public string? Name { get; set; }

        public string? IconClassName { get; set; }


        public virtual ICollection<Destination>? Destinations { get; set; }
    }
}
