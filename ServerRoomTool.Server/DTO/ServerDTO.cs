using ServerRoomTool.Server.Entities;
using System.ComponentModel.DataAnnotations;

namespace ServerRoomTool.Server.DTO
{
    public class ServerDTO
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public Guid RackId { get; set; }
    }
}
