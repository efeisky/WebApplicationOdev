using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplicationOdev.App_Data;
using WebApplicationOdev.Models.Db_Models;
using WebApplicationOdev.Models.Mail;
using WebApplicationOdev.Models.ViewModels;

namespace WebApplicationOdev.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly MailSender _mailSender;

        public EmployeeController(AppDbContext context)
        {
            _context = context;
            _mailSender = new MailSender();
        }

        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var user = _context.Users
                .FirstOrDefault(u => u.Id == userId);

            if (user == null)
                return Unauthorized();

            var employee = _context.Employees
                .FirstOrDefault(e => e.EmployeeCode == userId);

            if (employee == null)
                return View();

            var shifts = _context.EmployeeShifts
                .Where(s => s.EmployeeId == employee.Id)
                .OrderBy(s => s.WorkingDay)
                .ThenBy(s => s.StartTime)
                .ToList();

            ViewBag.User = user;
            ViewBag.Employee = employee;
            ViewBag.Shifts = shifts;

            var vm = GetEmployeeAppointments(employee.Id);

            return View(vm);
        }

        public EmployeeAppointmentsVm GetEmployeeAppointments(int employeeId)
        {
            var now = DateTime.Now;

            var appointments = _context.Appointments
                .Where(a => a.RequestedEmployeeId == employeeId)
                .Join(_context.Services,
                      a => a.RequestedServiceId,
                      s => s.Id,
                      (a, s) => new { Appointment = a, s.ServiceName })
                .GroupJoin(_context.AppointmentsReviews,
                      x => x.Appointment.Id,
                      r => r.AppointmentId,
                      (x, reviews) => new
                      {
                          x.Appointment,
                          x.ServiceName,
                          Review = reviews.FirstOrDefault()
                      })
                .ToList();

            var vm = new EmployeeAppointmentsVm();

            foreach (var item in appointments)
            {
                var appointmentDateTime =
                    item.Appointment.RequestedDate.ToDateTime(item.Appointment.RequestedTime);

                var mapped = new AppointmentItemVm
                {
                    AppointmentId = item.Appointment.Id,
                    CreatedDate = item.Appointment.CreateTimestamp,
                    Date = item.Appointment.RequestedDate,
                    Time = item.Appointment.RequestedTime,
                    ServiceName = item.ServiceName,
                    CustomerFullName =
                        $"{item.Appointment.CustomerFirstName} {item.Appointment.CustomerLastName}",

                    isApproved = item.Appointment.Status == AppointmentStatus.Onaylandi,

                    ReviewScore = item.Review?.Score,
                    ReviewComment = item.Review?.Comment
                };

                if (item.Appointment.Status == AppointmentStatus.Beklemede)
                {
                    vm.PendingApproval.Add(mapped);
                }
                else if (appointmentDateTime > now)
                {
                    vm.WaitingTime.Add(mapped);
                }
                else if (item.Appointment.Status == AppointmentStatus.Onaylandi &&
                         appointmentDateTime <= now)
                {
                    vm.Completed.Add(mapped);
                }
            }
            vm.Completed = [.. vm.Completed
            .OrderByDescending(a => a.Date.ToDateTime(a.Time))
            .Take(10)];
            return vm;
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            try
            {
                var appointment = await _context.Appointments.FindAsync(id);
                if (appointment == null) return NotFound("Randevu bulunamadı.");

                appointment.ApproveTimestamp = DateTime.Now;
                appointment.Status = AppointmentStatus.Onaylandi;
                await _context.SaveChangesAsync();

                if (!string.IsNullOrWhiteSpace(appointment.CustomerEmail))
                {
                    string customerName = $"{appointment.CustomerFirstName} {appointment.CustomerLastName}";
                    string customBody = $"{appointment.CreateTimestamp:dd.MM.yyyy} tarihinde yaptırmış olduğunuz başvurunuz onaylanmıştır.";

                    await _mailSender.SendMailAsync(appointment.CustomerEmail, customerName, "Randevu Kabul Edildi", customBody);
                }

                return Ok(new { success = true });
            }
            catch (System.Exception ex)
            {
                // Hata mesajını JSON olarak döndür
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            try
            {
                var appointment = await _context.Appointments.FindAsync(id);
                if (appointment == null) return NotFound("Randevu bulunamadı.");

                appointment.ApproveTimestamp = DateTime.Now;
                appointment.Status = AppointmentStatus.IptalEdildi;
                await _context.SaveChangesAsync();

                if (!string.IsNullOrWhiteSpace(appointment.CustomerEmail))
                {
                    string customerName = $"{appointment.CustomerFirstName} {appointment.CustomerLastName}";
                    string customBody = $"{appointment.CreateTimestamp:dd.MM.yyyy} tarihinde yaptırmış olduğunuz başvurunuz reddedilmiştir.";

                    await _mailSender.SendMailAsync(appointment.CustomerEmail, customerName, "Randevu Reddedildi", customBody);
                }

                return Ok(new { success = true });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}
