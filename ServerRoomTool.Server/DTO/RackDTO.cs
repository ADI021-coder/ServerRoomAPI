using System.ComponentModel.DataAnnotations;

namespace ServerRoomTool.Server.DTO
{
    public class RackDTO
    {

        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Location { get; set; }
    }
}
