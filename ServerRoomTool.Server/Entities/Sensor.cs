using System.ComponentModel.DataAnnotations;

namespace ServerRoomTool.Server.Entities
{
    public class Sensor
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Type { get; set; } = string.Empty;

        public decimal? Value { get; set; }

        [Required]
        public string Unit { get; set; } = string.Empty;

        public decimal? Threshold { get; set; }

        public Guid ServerId { get; set; }

        public Server Server { get; set; } = null!;
    }
}
