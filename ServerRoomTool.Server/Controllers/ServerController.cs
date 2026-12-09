using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServerRoomTool.Server.Data;
using ServerRoomTool.Server.DTO;
using ServerRoomTool.Server.Entities;

namespace ServerRoomTool.Server.Controllers
{
    [Route("api/servers")]
    [ApiController]
    public class ServerController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ServerController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Server
        [HttpGet]
        public async Task<IActionResult> GetServers()
        {
            var server = await _context.Servers
                .Select(s => new ServerDTO
                {
                    Id = s.Id,
                    Name = s.Name,
                    RackId = s.RackId,
                })
                .ToListAsync();

            return Ok(server);
        }

        // GET: api/Server/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetServerById(Guid id)
        {
            var server = await _context.Servers
                .Where(s => s.Id == id)
                .Select(s => new ServerDTO
                {
                    Id = s.Id,
                    Name = s.Name,
                    RackId = s.RackId
                })
                .FirstOrDefaultAsync();

            if (server == null)
                return NotFound();

            return Ok(server);
        }

        // POST: api/Server
        [HttpPost]
        public async Task<IActionResult> CreateServer([FromBody] ServerDTO serverDTO)
        {
            var rackExists = await _context.Racks.AnyAsync(r => r.Id == serverDTO.RackId);
            if (!rackExists)
            {
                ModelState.AddModelError(nameof(serverDTO.RackId), "Rack does not exist");
                return ValidationProblem(ModelState);
            }

            var server = new ServerNode
            {
                Name = serverDTO.Name,
                RackId = serverDTO.RackId
            };

            _context.Servers.Add(server);
            await _context.SaveChangesAsync();

            var response = new ServerDTO
            {
                Id = server.Id,
                Name = server.Name,
                RackId = server.RackId
            };

            return CreatedAtAction(
                nameof(GetServerById),
                new { id = server.Id },
                response
            );
        }

        // PUT: api/Server/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateServer(
            Guid id, [FromBody] ServerDTO serverDTO)
        {
            var server = await _context.Servers.FindAsync(id);

            if (server == null)
                return NotFound();

            var rackExists = await _context.Racks.AnyAsync(r => r.Id == serverDTO.RackId);
            if (!rackExists)
            {
                ModelState.AddModelError(nameof(serverDTO.RackId), "Rack does not exist");
                return ValidationProblem(ModelState);
            }

            server.Name = serverDTO.Name;
            server.RackId = serverDTO.RackId;

            await _context.SaveChangesAsync();

            var response = new ServerDTO
            {
                Id = server.Id,
                Name = server.Name,
                RackId = server.RackId
            };

            return Ok(response);
        }

        // DELETE: api/Server/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteServer(Guid id)
        {
            var server = await _context.Servers.FindAsync(id);

            if (server == null)
                return NotFound();

            _context.Servers.Remove(server);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}