using System.ComponentModel.DataAnnotations.Schema;
using TM.Models;

namespace TM.DTos.Task
{
    public class GetAllTasksDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        [ForeignKey("Lookup")]
        public long StatusId { get; set; }
    }
}
