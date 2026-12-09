using System.ComponentModel.DataAnnotations;

namespace ServerRoomTool.Server.DTO
{
    public class RackDTO
    {

        public Guid Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Location { get; set; }
    }
}
