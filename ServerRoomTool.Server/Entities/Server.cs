using System.ComponentModel.DataAnnotations;

namespace ServerRoomTool.Server.Entities
{
    public class Server
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public Guid RackId { get; set; }

        public Rack Rack { get; set; } = null!;
    }
}
