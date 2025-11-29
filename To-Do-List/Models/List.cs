using System.ComponentModel.DataAnnotations;

namespace To_Do_List.Models
{
    public class List
    {
        [Key]
        public int ID { get; set; }
        public DateTime date { get; set; } = DateTime.Now;

        public string? Priority { get; set; } = "Low";

        [Required]
        public string? task { get; set; }

        
        public bool Inprogress { get; set; }

        public bool Completed { get; set; }

    }
}
