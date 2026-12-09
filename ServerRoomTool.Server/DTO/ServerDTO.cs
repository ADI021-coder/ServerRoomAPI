using ServerRoomTool.Server.Entities;
using System.ComponentModel.DataAnnotations;

namespace ServerRoomTool.Server.DTO
{
    public class ServerDTO
    {
        public Guid Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public Guid RackId { get; set; }
    }
}
