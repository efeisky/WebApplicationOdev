using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationOdev.App_Data;
using WebApplicationOdev.Models.Db_Models;
using WebApplicationOdev.Models.Mail;
using WebApplicationOdev.Models.Survey;

namespace WebApplicationOdev.Controllers
{
    [AllowAnonymous]
    public class AppointmentController : Controller
    {
        private readonly AppDbContext _context;
        private readonly MailSender _mailSender;

        public AppointmentController(AppDbContext context)
        {
            _context = context;
            _mailSender = new MailSender();
        }

        public async Task<IActionResult> Survey(int? id)
        {
            if (id == null)
                return BadRequest("Randevu ID bulunamadı.");

            bool appointmentExists = await _context.Appointments
                .AnyAsync(a => a.Id == id.Value);

            if (!appointmentExists)
                return NotFound("Böyle bir randevu bulunamadı.");

            bool alreadyReviewed = await _context.AppointmentsReviews
                .AnyAsync(r => r.AppointmentId == id.Value);

            if (alreadyReviewed)
            {
                 return BadRequest("Bu randevu daha önce değerlendirilmiştir.");
            }

            ViewData["AppointmentId"] = id.Value;
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitSurvey([FromBody] AppointmentSurveyDto model)
        {
            // 1️⃣ Validation
            if (model == null || model.AppointmentId <= 0)
                return BadRequest("Randevu ID bulunamadı.");

            if (model.Rating < 0 || model.Rating > 5)
                return BadRequest("Geçersiz puan.");

            // 2️⃣ Daha önce değerlendirilmiş mi?
            bool alreadyReviewed = await _context.AppointmentsReviews
                .AnyAsync(x => x.AppointmentId == model.AppointmentId);

            if (alreadyReviewed)
                return Conflict("Bu randevu daha önce değerlendirilmiş.");

            // 3️⃣ Review kaydı
            var review = new AppointmentReview
            {
                AppointmentId = model.AppointmentId,
                Score = (decimal)model.Rating,
                Comment = string.IsNullOrWhiteSpace(model.Comment)
                    ? null
                    : model.Comment.Trim(),
                CreateTimestamp = DateTime.Now
            };

            _context.AppointmentsReviews.Add(review);
            await _context.SaveChangesAsync();

            // 4️⃣ Mail bilgileri
            var data = await (
                from a in _context.Appointments
                join e in _context.Employees on a.RequestedEmployeeId equals e.Id
                join u in _context.Users on e.EmployeeCode equals u.Id
                where a.Id == model.AppointmentId
                select new
                {
                    EmployeeEmail = u.Email,
                    EmployeeName = u.FirstName + " " + u.LastName,
                    a.RequestedDate,
                    a.RequestedTime
                }
            ).FirstOrDefaultAsync();

            if (data != null)
            {
                string body =
                    $"{data.RequestedDate:dd.MM.yyyy} {data.RequestedTime:hh\\:mm} " +
                    $"tarihindeki randevunuz müşteri tarafından değerlendirilmiştir.";

                await _mailSender.SendMailAsync(
                    data.EmployeeEmail,
                    data.EmployeeName,
                    "Randevu Değerlendirildi",
                    body
                );
            }

            return Ok();
        }


        public IActionResult SurveySuccess()
        {
            return View();
        }
    }
}
