using EVServiceCenter.BusinessObject.Shared.Models.NamPK;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using UserShiftsNamPkObject = EVServiceCenter.BusinessObject.Shared.Models.NamPK.UserShiftsNamPk;
namespace EVServiceCenter.UserShiftsNamPk.Microservices.NamPK.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserShiftsNamPksController : ControllerBase
    {
        private readonly ILogger<UserShiftsNamPksController> _logger;

        private readonly IBus _bus;

        private static readonly List<UserShiftsNamPkObject> _userShiftsNamPks = new();

        public UserShiftsNamPksController(ILogger<UserShiftsNamPksController> logger, IBus bus)
        {
            _logger = logger;
            _bus = bus;

            if (_userShiftsNamPks.Count == 0)
            {
                SeedMockData();
            }
        }

        private void SeedMockData()
        {
            _userShiftsNamPks.Add(new UserShiftsNamPkObject
            {
                UserShiftsNamPkId = 1,
                ShiftId = 1,
                UserId = 1,
                ManagerNote = "Ca làm việc buổi sáng, hoàn thành tốt",
                WorkingStatus = "Completed",
                Rating = 5,
                CheckInTime = DateTime.Now.AddHours(-8),
                IsOvertime = false,
                IsAbsent = false,
                PenaltyAmount = 0,
                BonusAmount = 100,
                CreateDate = DateTime.Now.AddDays(-1),
                UpdateDate = DateTime.Now,
                Shift = new ShiftsNamPk
                {
                    ShiftNamPkId = 1,
                    TimeStart = DateTime.Today.AddHours(8),
                    TimeEnd = DateTime.Today.AddHours(17),
                    WorkingNote = "Ca làm việc chính trong ngày",
                    CreateDate = DateTime.Now.AddDays(-2),
                    UpdateDate = DateTime.Now,
                    ManagerId = 2,
                    ShiftStatus = true,
                    ServiceCenterId = 1,
                    Manager = new SystemUserAccount
                    {
                        UserAccountId = 2,
                        UserName = "manager1",
                        Password = "123456",
                        FullName = "Nguyễn Văn Quản Lý",
                        Email = "manager1@example.com",
                        Phone = "0987654321",
                        EmployeeCode = "M001",
                        RoleId = 2,
                        RequestCode = "REQ001",
                        CreatedDate = DateTime.Now.AddMonths(-2),
                        ApplicationCode = "APP001",
                        CreatedBy = "admin",
                        ModifiedDate = DateTime.Now,
                        ModifiedBy = "admin",
                        IsActive = true
                    },
                    ServiceCenter = new ServiceCenterHieupt
                    {
                        ServiceCenterHieuptId = 1,
                        ServiceCenterName = "Service Center 1",
                        Address = "123 Trần Phú, Hà Nội",
                        Status = "Open",
                        TimeOpen = new TimeOnly(8, 0),
                        TimeClose = new TimeOnly(17, 0),
                        Rating = 4.8,
                        PhoneNumber = "024-888-999",
                        Email = "center1@example.com"
                    }
                },
                User = new SystemUserAccount
                {
                    UserAccountId = 1,
                    UserName = "employee1",
                    Password = "abc123",
                    FullName = "Nguyễn Văn Nhân Viên",
                    Email = "employee1@example.com",
                    Phone = "0901234567",
                    EmployeeCode = "E001",
                    RoleId = 1,
                    RequestCode = "REQ1001",
                    CreatedDate = DateTime.Now.AddMonths(-3),
                    ApplicationCode = "APP001",
                    CreatedBy = "admin",
                    ModifiedDate = DateTime.Now,
                    ModifiedBy = "admin",
                    IsActive = true
                }
            });

            _logger.LogInformation("Seeded initial mock UserShiftsNamPk data at startup.");
        }


        [HttpGet]
        public ActionResult<IEnumerable<UserShiftsNamPkObject>> GetAll()
        {
            return Ok(_userShiftsNamPks);
        }

        [HttpGet("{id}")]
        public ActionResult<UserShiftsNamPkObject> GetById(int id)
        {
            var item = _userShiftsNamPks.FirstOrDefault(x => x.UserShiftsNamPkId == id);
            if(item == null)
                return NotFound($"UserShiftsNamPk with ID {id} not found.");
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] UserShiftsNamPkObject newItem)
        {
            if (newItem == null)
                return BadRequest("Invalid data.");

            newItem.UserShiftsNamPkId = _userShiftsNamPks.Any()
                ? _userShiftsNamPks.Max(x => x.UserShiftsNamPkId) + 1
                : 1;

            newItem.CreateDate = DateTime.Now;
            newItem.UpdateDate = DateTime.Now;

            _userShiftsNamPks.Add(newItem);

            var uri = new Uri("rabbitmq://localhost/userShiftsNamPkQueue");
            var endPoint = await _bus.GetSendEndpoint(uri);
            await endPoint.Send(newItem);

            _logger.LogInformation(
           "UserShiftsNamPk {Item} sent to queue at {Time}.",
           JsonSerializer.Serialize(newItem),
           DateTime.Now
             );

            return CreatedAtAction(nameof(GetById), new { id = newItem.UserShiftsNamPkId }, newItem);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] UserShiftsNamPkObject updatedItem)
        {
            var existing = _userShiftsNamPks.FirstOrDefault(x => x.UserShiftsNamPkId == id);
            if (existing == null)
                return NotFound($"UserShiftsNamPk with ID {id} not found.");

            existing.ShiftId = updatedItem.ShiftId;
            existing.UserId = updatedItem.UserId;
            existing.ManagerNote = updatedItem.ManagerNote;
            existing.WorkingStatus = updatedItem.WorkingStatus;
            existing.Rating = updatedItem.Rating;
            existing.CheckInTime = updatedItem.CheckInTime;
            existing.IsOvertime = updatedItem.IsOvertime;
            existing.IsAbsent = updatedItem.IsAbsent;
            existing.PenaltyAmount = updatedItem.PenaltyAmount;
            existing.BonusAmount = updatedItem.BonusAmount;
            existing.UpdateDate = DateTime.Now;

            existing.Shift = updatedItem.Shift;
            existing.User = updatedItem.User;

            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = _userShiftsNamPks.FirstOrDefault(x => x.UserShiftsNamPkId == id);
            if (existing == null)
                return NotFound($"UserShiftsNamPk with ID {id} not found.");

            _userShiftsNamPks.Remove(existing);
            return NoContent();
        }
    }
}
