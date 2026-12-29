using System.ComponentModel.DataAnnotations;

namespace KlimAppAPIEF.Models
{
    public record WallDto(int Id, string Name, double Height, int RouteCount);

    public record WallInput(
        [Required, StringLength(50)] string Name,
        [Range(1,59)] double Height);

    public record RouteDto(int Id, string Name, string Grade, string color, int WallId, string Wall);

    public record RouteInput(
        [Required, StringLength(50)] string Name, 
        [Required, StringLength(5)] string Grade, 
        [Required, StringLength(20)] string Color,
        int WallId);
}
