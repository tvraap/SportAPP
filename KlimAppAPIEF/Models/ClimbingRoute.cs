using System.ComponentModel.DataAnnotations;

namespace KlimAppAPIEF.Models
{
    public class ClimbingRoute
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = "";

        [Required, StringLength(5)]
        public string Grade { get; set; } = "";

        [Required, StringLength(20)]
        public string Color { get; set; } = "";

        public int WallId { get; set; }
        public Wall? Wall { get; set; }
    }
}
