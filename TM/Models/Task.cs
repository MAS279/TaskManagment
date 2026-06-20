using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TM.Models
{
    public class Task
    {
        [Key]
        public long Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        [ForeignKey("Lookup")]
        public long StatusId { get; set; }
        public Lookup? Lookup { get; set; }
        [ForeignKey ("User")]
        public long UserId { get; set; }
        public User? User { get; set; }
    }
}
