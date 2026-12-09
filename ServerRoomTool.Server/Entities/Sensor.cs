using System.ComponentModel.DataAnnotations;

namespace ServerRoomTool.Server.Entities
{
    public class Sensor
    {
        [Key]
        public Guid Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Type { get; set; } = string.Empty;

        public decimal? Value { get; set; }

        [Required, MaxLength(20)]
        public string Unit { get; set; } = string.Empty;

        public decimal? Threshold { get; set; }

        public Guid ServerId { get; set; }

        public ServerNode Server { get; set; } = null!;
    }
}
