using EVServiceCenter.BusinessObject.Shared.Models.NamPK;
using MassTransit;
using Microsoft.AspNetCore.Mvc;

using ShiftNamPkObject = EVServiceCenter.BusinessObject.Shared.Models.NamPK.ShiftsNamPk;

namespace EVServiceCenter.ShiftsNamPk.Microservices.NamPK.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShiftsNamPksController : ControllerBase
    {
        private readonly ILogger<ShiftsNamPksController> _logger;
        private readonly IBus _bus;

        private static readonly List<ShiftNamPkObject> _shiftsNamPks = new();

        public ShiftsNamPksController(ILogger<ShiftsNamPksController> logger, IBus bus)
        {
            _logger = logger;
            _bus = bus;

            if (_shiftsNamPks.Count == 0)
            {
                SeedMockData();
            }
        }

        private void SeedMockData()
        {
            _shiftsNamPks.AddRange(new[]
            {
                new ShiftNamPkObject
                {
                    ShiftNamPkId = 1,
                    TimeStart = DateTime.Today.AddHours(8),
                    TimeEnd = DateTime.Today.AddHours(17),
                    WorkingNote = "Ca sáng – xử lý bảo trì định kỳ",
                    CreateDate = DateTime.Now.AddDays(-2),
                    UpdateDate = DateTime.Now,
                    ManagerId = 2,
                    ShiftStatus = true,
                    ServiceCenterId = 1
                },
                new ShiftNamPkObject
                {
                    ShiftNamPkId = 2,
                    TimeStart = DateTime.Today.AddHours(13),
                    TimeEnd = DateTime.Today.AddHours(22),
                    WorkingNote = "Ca chiều – hỗ trợ khách hàng và vệ sinh khu vực",
                    CreateDate = DateTime.Now.AddDays(-1),
                    UpdateDate = DateTime.Now,
                    ManagerId = 3,
                    ShiftStatus = true,
                    ServiceCenterId = 1
                },
                new ShiftNamPkObject
                {
                    ShiftNamPkId = 3,
                    TimeStart = DateTime.Today.AddHours(22),
                    TimeEnd = DateTime.Today.AddDays(1).AddHours(6),
                    WorkingNote = "Ca đêm – trực kỹ thuật, giám sát hệ thống",
                    CreateDate = DateTime.Now.AddDays(-3),
                    UpdateDate = DateTime.Now,
                    ManagerId = 4,
                    ShiftStatus = false,
                    ServiceCenterId = 2
                }
            });

            _logger.LogInformation("Seeded initial mock ShiftNamPk data at startup.");
        }

        [HttpGet]
        public ActionResult<IEnumerable<ShiftNamPkObject>> GetAll()
        {
            _logger.LogInformation("GET: Retrieving all shift records. Total: {Count}", _shiftsNamPks.Count);
            return Ok(_shiftsNamPks);
        }

        [HttpGet("{id}")]
        public ActionResult<ShiftNamPkObject> GetById(int id)
        {
            _logger.LogInformation("GET: Retrieving shift with ID {Id}", id);
            var shift = _shiftsNamPks.FirstOrDefault(p => p.ShiftNamPkId == id);

            if (shift == null)
            {
                _logger.LogWarning("Shift with ID {Id} not found.", id);
                return NotFound($"Shift with ID {id} not found.");
            }

            _logger.LogInformation("Found shift {Id}: {Note}", shift.ShiftNamPkId, shift.WorkingNote);
            return Ok(shift);
        }

        [HttpPost]
        public IActionResult Post([FromBody] ShiftNamPkObject newShift)
        {
            if (newShift == null)
            {
                _logger.LogWarning("POST: Invalid shift data received.");
                return BadRequest("Invalid shift data.");
            }

            newShift.ShiftNamPkId = _shiftsNamPks.Any()
                ? _shiftsNamPks.Max(p => p.ShiftNamPkId) + 1
                : 1;

            _shiftsNamPks.Add(newShift);
            _logger.LogInformation("POST: Added new shift {Id} - {Note}", newShift.ShiftNamPkId, newShift.WorkingNote);

            return CreatedAtAction(nameof(GetById), new { id = newShift.ShiftNamPkId }, newShift);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _logger.LogInformation("DELETE: Attempting to remove shift with ID {Id}", id);
            var shift = _shiftsNamPks.FirstOrDefault(p => p.ShiftNamPkId == id);
            if (shift == null)
            {
                _logger.LogWarning("DELETE: Shift with ID {Id} not found.", id);
                return NotFound($"Shift with ID {id} not found.");
            }

            _shiftsNamPks.Remove(shift);
            _logger.LogInformation("DELETE: Removed shift with ID {Id}", id);
            return NoContent();
        }
    }
}
