using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Claims;
using WebApplicationOdev.App_Data;
using WebApplicationOdev.Models.Db_Models;
using WebApplicationOdev.Models.ViewModels;

namespace WebApplicationOdev.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CustomerController : Controller
    {
        private readonly AppDbContext _context;

        public CustomerController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(userEmail))
                return Unauthorized();


            var appointments = (from a in _context.Appointments
                                join s in _context.Services
                                    on a.RequestedServiceId equals s.Id
                                join r in _context.AppointmentsReviews
                                    on a.Id equals r.AppointmentId into reviewGroup
                                from review in reviewGroup.DefaultIfEmpty()
                                where a.CustomerEmail == userEmail
                                select new
                                {
                                    Appointment = a,
                                    ServiceName = s.ServiceName,
                                    Review = review
                                })
                    .ToList();

            var now = DateTime.Now;
            var vm = new CustomerPageVM();

            foreach (var item in appointments)
            {
                var appointmentDateTime = item.Appointment.RequestedDate.ToDateTime(item.Appointment.RequestedTime);

                var mapped = new CustomerAppointmentItemVm
                {
                    AppointmentId = item.Appointment.Id,
                    CreatedDate = item.Appointment.CreateTimestamp,
                    Date = appointmentDateTime,
                    ServiceName = item.ServiceName,
                    CustomerFullName = $"{item.Appointment.CustomerFirstName} {item.Appointment.CustomerLastName}",
                    isApproved = item.Appointment.Status == AppointmentStatus.Onaylandi ? true :
                                 item.Appointment.Status == AppointmentStatus.IptalEdildi ? false : (bool?)null,
                    ReviewScore = item.Review?.Score != null ? (int?)item.Review.Score : null,
                    ReviewComment = item.Review?.Comment
                };

                if (item.Appointment.Status == AppointmentStatus.IptalEdildi)
                    vm.Cancelled.Add(mapped);
                else if (item.Appointment.Status == AppointmentStatus.Beklemede || item.Appointment.Status == AppointmentStatus.Onaylandi)
                    vm.PendingOrApproved.Add(mapped);

                if (item.Appointment.Status == AppointmentStatus.Onaylandi && appointmentDateTime <= now)
                    vm.Completed.Add(mapped);
            }
            vm.Completed = [.. vm.Completed
                .OrderByDescending(c => c.Date)
                .Take(10)];


            return View(vm);
        }
    }
}
