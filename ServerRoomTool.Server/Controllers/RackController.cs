using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServerRoomTool.Server.Data;
using ServerRoomTool.Server.DTO;
using Microsoft.EntityFrameworkCore;
using ServerRoomTool.Server.Entities;

namespace ServerRoomTool.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RackController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RackController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/racks
        [HttpGet]
        public async Task<IActionResult> GetRacks()
        {
            var racks = await _context.Racks
                .Select(r => new RackDTO
                {
                    Id = r.Id,
                    Name = r.Name,
                    Location = r.Location
                })
                .ToListAsync();

            return Ok(racks);
        }

        //POST: api/racks
        [HttpPost]
        public async Task<IActionResult> CreateRack(RackDTO racksDTO)
        {
            var rack = new Rack
            {
                Name = racksDTO.Name,
                Location = racksDTO.Location
            };

            _context.Racks.Add(rack);
            await _context.SaveChangesAsync();

            return Ok(rack);
        }

        //PUT: api/racks/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateRack(Guid id, RackDTO rackDTO) 
        {
            var rack = await _context.Racks.FindAsync(id);
            if (rack == null) 
            {
                return NotFound();
            }
            rack.Name = rackDTO.Name;
            rack.Location = rackDTO.Location;

            await _context.SaveChangesAsync();

            return Ok(rack);
        }

        //DELETE: api/racks/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteRack(Guid id) 
        {
            var rack = await _context.Racks.FindAsync(id);
            if (rack == null) 
            {
                return NotFound();
            }
            _context.Racks.Remove(rack);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}