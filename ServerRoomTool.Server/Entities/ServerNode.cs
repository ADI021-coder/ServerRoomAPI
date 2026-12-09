using System.ComponentModel.DataAnnotations;

namespace ServerRoomTool.Server.Entities
{
    public class ServerNode
    {
        [Key]
        public Guid Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public Guid RackId { get; set; }

        public Rack Rack { get; set; } = null!;
    }
}
