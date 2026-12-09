using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServerRoomTool.Server.Data;
using ServerRoomTool.Server.DTO;
using ServerRoomTool.Server.Entities;

namespace ServerRoomTool.Server.Controllers
{
    [Route("api/sensors")]
    [ApiController]
    public class SensorController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SensorController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Sensor
        [HttpGet]
        public async Task<IActionResult> GetSensors()
        {
            var sensors = await _context.Sensors
                .Select(s => new SensorDTO
                {
                    Id = s.Id,
                    Name = s.Name,
                    Type = s.Type,
                    Value = s.Value,
                    Unit = s.Unit,
                    Threshold = s.Threshold,
                    ServerId = s.ServerId
                })
                .ToListAsync();

            return Ok(sensors);
        }

        // GET: api/Sensor/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetSensorById(Guid id)
        {
            var sensor = await _context.Sensors
                .Where(s => s.Id == id)
                .Select(s => new SensorDTO
                {
                    Id = s.Id,
                    Name = s.Name,
                    Type = s.Type,
                    Value = s.Value,
                    Unit = s.Unit,
                    Threshold = s.Threshold,
                    ServerId = s.ServerId
                })
                .FirstOrDefaultAsync();

            if (sensor == null)
                return NotFound();

            return Ok(sensor);
        }

        // POST: api/Sensor
        [HttpPost]
        public async Task<IActionResult> CreateSensor([FromBody] SensorDTO sensorDTO)
        {
            var serverExists = await _context.Servers.AnyAsync(s => s.Id == sensorDTO.ServerId);
            if (!serverExists)
            {
                ModelState.AddModelError(nameof(sensorDTO.ServerId), "Server does not exist");
                return ValidationProblem(ModelState);
            }

            var sensor = new Sensor
            {
                Name = sensorDTO.Name,
                Type = sensorDTO.Type,
                Value = sensorDTO.Value,
                Unit = sensorDTO.Unit,
                Threshold = sensorDTO.Threshold,
                ServerId = sensorDTO.ServerId
            };

            _context.Sensors.Add(sensor);
            await _context.SaveChangesAsync();

            var response = new SensorDTO
            {
                Id = sensor.Id,
                Name = sensor.Name,
                Type = sensor.Type,
                Value = sensor.Value,
                Unit = sensor.Unit,
                Threshold = sensor.Threshold,
                ServerId = sensor.ServerId
            };

            return CreatedAtAction(
                nameof(GetSensorById),
                new { id = sensor.Id },
                response
            );
        }

        // PUT: api/Sensor/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateSensor(
            Guid id, [FromBody] SensorDTO sensorDTO)
        {
            var sensor = await _context.Sensors.FindAsync(id);

            if (sensor == null)
                return NotFound();

            var serverExists = await _context.Servers.AnyAsync(s => s.Id == sensorDTO.ServerId);
            if (!serverExists)
            {
                ModelState.AddModelError(nameof(sensorDTO.ServerId), "Server does not exist");
                return ValidationProblem(ModelState);
            }

            sensor.Name = sensorDTO.Name;
            sensor.Type = sensorDTO.Type;
            sensor.Value = sensorDTO.Value;
            sensor.Unit = sensorDTO.Unit;
            sensor.Threshold = sensorDTO.Threshold;
            sensor.ServerId = sensorDTO.ServerId;

            await _context.SaveChangesAsync();

            var response = new SensorDTO
            {
                Id = sensor.Id,
                Name = sensor.Name,
                Type = sensor.Type,
                Value = sensor.Value,
                Unit = sensor.Unit,
                Threshold = sensor.Threshold,
                ServerId = sensor.ServerId
            };

            return Ok(response);
        }

        // DELETE: api/Sensor/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteSensor(Guid id)
        {
            var sensor = await _context.Sensors.FindAsync(id);

            if (sensor == null)
                return NotFound();

            _context.Sensors.Remove(sensor);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}

