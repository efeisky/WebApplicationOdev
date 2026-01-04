using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationOdev.App_Data;
using WebApplicationOdev.Models.Db_Models;
using WebApplicationOdev.Models.Mail;
using WebApplicationOdev.Models.ViewModels;

namespace WebApplicationOdev.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly MailSender _mailSender;

        public HomeController(AppDbContext context)
        {
            _context = context;
            _mailSender = new MailSender();
        }

        public async Task<IActionResult> Index()
        {
            var vm = new HomeIndexVm
            {
                Services = await _context.Services
                    .Select(s => new ServiceInfo
                    {
                        ServiceId = s.Id,
                        ServiceName = s.ServiceName,
                        Price = s.ServicePrice,
                        DurationMinutes = s.ServiceDuration
                    })
                    .ToListAsync(),

                Employees = await (from emp in _context.Employees
                                   join u in _context.Users on emp.EmployeeCode equals u.Id
                                   select new EmployeeInfo
                                   {
                                       FullName = u.FirstName + " " + u.LastName,
                                       EmployeeId = emp.EmployeeCode
                                   }).ToListAsync()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAppointment([FromBody] AppointmentCreate model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                                              .Select(e => e.ErrorMessage);
                return BadRequest(new { Message = "Model geçerli değil", Errors = errors });
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.EmployeeCode == model.EmployeeCode);

            if (employee == null)
                return BadRequest(new { success = false, message = "Çalışan bulunamadı." });

            if (!TimeOnly.TryParse(model.RequestedTime, out var time))
                return BadRequest(new { success = false, message = "Geçersiz saat formatı." });

            var requestedDate = DateOnly.FromDateTime(model.RequestedDate);

            // Appointment objesi oluştur
            var appointment = new Appointment
            {
                RequestedEmployeeId = employee.Id,
                RequestedDate = requestedDate,
                RequestedTime = time,
                CustomerFirstName = model.FirstName,
                CustomerLastName = model.LastName,
                CustomerEmail = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email,
                CustomerPhone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone,
                CreateTimestamp = DateTime.Now,
                Status = AppointmentStatus.Beklemede,
                RequestedServiceId = model.ServiceId
            };
            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            if (!string.IsNullOrWhiteSpace(appointment.CustomerEmail))
            {
                string customerName = $"{appointment.CustomerFirstName} {appointment.CustomerLastName}";
                string customBody = $"{appointment.CreateTimestamp:dd.MM.yyyy} tarihinde oluşturduğunuz randevunuz başarıyla oluşturulmuştur.";
                await _mailSender.SendMailAsync(
                    appointment.CustomerEmail,
                    customerName,
                    "Randevu Talebiniz Hakkında",
                    customBody
                );

                string reviewBody = $@"
                    Umarız randevunuz iyi geçmiştir. Lütfen aşağıdaki linkten değerlendirmenizi yapınız:<br/>
                    <a href='https://{Request.Host}/Appointment/Survey/{appointment.Id}'>Randevuyu Değerlendir</a>
                ";
                DateTime scheduledSendTime = appointment.RequestedDate.ToDateTime(time);

                _mailSender.ScheduleMail(
                    appointment.CustomerEmail,
                    customerName,
                    "Randevu Değerlendirme Anketi",
                    reviewBody,
                    scheduledSendTime
                );
            }

            var user = await _context.Users
                .Where(u => u.Id == employee.EmployeeCode)
                .Select(u => new { u.Email, u.FirstName, u.LastName })
                .FirstOrDefaultAsync();

            if (!string.IsNullOrWhiteSpace(user?.Email))
            {
                string name = $"{user.FirstName} {user.LastName}";
                string customBody = $"{appointment.CreateTimestamp:dd.MM.yyyy} tarihinde sizin için onay bekleyen bir randevu isteği oluşturulmuştur. Siteden onay işlemini yapabilirsiniz.";

                await _mailSender.SendMailAsync(
                    user.Email,
                    name,
                    "Size Gelen Randevu Talebi",
                    customBody
                );
            }
            return Json(new { success = true, message = "Randevu başarıyla oluşturuldu." });
        }


        [HttpGet]
        public async Task<IActionResult> GetAvailableTimes(
    string employeeCode,
    int serviceDuration,
    DateTime date)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.EmployeeCode == employeeCode);

            if (employee == null)
                return Json(new List<string>());

            int dayOfWeek = date.DayOfWeek == DayOfWeek.Sunday
                ? 7
                : (int)date.DayOfWeek;

            var shift = await _context.EmployeeShifts
                .FirstOrDefaultAsync(s =>
                    s.EmployeeId == employee.Id &&
                    s.WorkingDay == dayOfWeek);

            if (shift == null)
                return Json(new List<string>());

            var workStart = TimeOnly.FromTimeSpan(shift.StartTime);
            var workEnd = TimeOnly.FromTimeSpan(shift.EndTime);

            DateOnly requestedDay = DateOnly.FromDateTime(date);

            var appointments = await _context.Appointments
                .Where(a =>
                    a.RequestedEmployeeId == employee.Id &&
                    a.RequestedDate == requestedDay)
                .Select(a => a.RequestedTime)
                .OrderBy(t => t)
                .ToListAsync();

            List<TimeOnly> availableSlots = new();
            TimeOnly currentTime = workStart;

            foreach (var apptStart in appointments)
            {
                var apptEnd = apptStart.AddMinutes(serviceDuration);

                while (currentTime.AddMinutes(serviceDuration) <= apptStart &&
                       currentTime.AddMinutes(serviceDuration) <= workEnd)
                {
                    availableSlots.Add(currentTime);
                    currentTime = currentTime.AddMinutes(serviceDuration);
                }

                if (apptEnd > currentTime)
                    currentTime = apptEnd;
            }

            while (currentTime.AddMinutes(serviceDuration) <= workEnd)
            {
                availableSlots.Add(currentTime);
                currentTime = currentTime.AddMinutes(serviceDuration);
            }

            var slots = availableSlots
                .Select(t => t.ToString("HH:mm"))
                .ToList();

            return Json(slots);
        }


        [HttpGet]
        public async Task<IActionResult> GetEmployeeWorkingDays(string employeeCode)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.EmployeeCode == employeeCode);

            if (employee == null)
                return Json(new List<int>());

            var workingDays = await _context.EmployeeShifts
                .Where(s => s.EmployeeId == employee.Id)
                .Select(s => s.WorkingDay)
                .Distinct()
                .OrderBy(d => d)
                .Select(d => d % 7)
                .ToListAsync();

            return Json(workingDays);
        }

    }
}
