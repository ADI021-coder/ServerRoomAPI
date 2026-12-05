using System.ComponentModel.DataAnnotations;

namespace ServerRoomTool.Server.Entities
{
    public class Rack
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Location { get; set; }
    }
}
