using Microsoft.EntityFrameworkCore;
using ServerRoomTool.Server.Entities;
using ServerEntity = ServerRoomTool.Server.Entities.ServerNode;
namespace ServerRoomTool.Server.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {

        }

        public DbSet<Rack> Racks { get; set; } = null!;

        public DbSet<ServerNode> Servers { get; set; } = null!;

        public DbSet<Sensor> Sensors { get; set; } = null!;

    }
}
