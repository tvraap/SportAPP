using System.ComponentModel.DataAnnotations;

namespace KlimAppAPIEF.Models
{
    public class Wall
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = "";

        [Required]
        public double Height { get; set; }

        public List<ClimbingRoute> Routes { get; set; } = [];
    }
}
