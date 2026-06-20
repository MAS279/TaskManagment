using System.ComponentModel.DataAnnotations;

namespace TM.Models
{
    public class Lookup
    {
        [Key]
        public long Id { get; set; }
        public int MajorCode { get; set; }
        public int MinorCode { get; set; }
        public string Name { get; set; }
    }
}
