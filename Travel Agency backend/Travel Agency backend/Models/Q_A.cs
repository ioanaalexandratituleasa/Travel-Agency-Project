using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Travel_Agency_backend.Models
{
    public class Q_A
    {
        [Key]
        public int ID { get; set; }

        public int UserID { get; set; }
        [ForeignKey("UserID")]
        public virtual User User { get; set; }

        public int DestinationID { get; set; }
        [ForeignKey("DestinationID")]
        public virtual Destination Destination { get; set; }

        [Required]
        public string QuestionText { get; set; }

        public string? AnswerText { get; set; } 

        public bool IsPublic { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
