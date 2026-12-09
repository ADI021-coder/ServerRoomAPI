using System.ComponentModel.DataAnnotations;

namespace ServerRoomTool.Server.Entities
{
    public class Rack
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Location { get; set; }
    }
}
