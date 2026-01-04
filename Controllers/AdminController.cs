using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplicationOdev.App_Data;
using WebApplicationOdev.Models.Db_Models;
using WebApplicationOdev.Models.Employee;
using WebApplicationOdev.Models.ViewModels;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context)
    {
        _context = context;
    }
    public IActionResult Index()
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var user = _context.Users
                .FirstOrDefault(x => x.Id == userId);

            if (user == null)
                return Unauthorized();

            var services = _context.Services.ToList();

            var employees = (
                from e in _context.Employees
                join u in _context.Users
                    on e.EmployeeCode equals u.Id
                select new EmployeeWithShift
                {
                    EmployeeId = e.Id,
                    EmployeeName = u.FirstName + " " + u.LastName,
                    EmployeePhone = u.Phone,
                    EmployeeEmail = u.Email,
                    EmployeeCode = e.EmployeeCode,
                    Profession = e.EmployeeProfession,
                    IsActive = e.IsActive,
                    WorkingDays = new List<EmployeeWorkingShift>()
                }
            ).ToList();

            var shifts = _context.EmployeeShifts.ToList();

            foreach (var emp in employees)
            {
                emp.WorkingDays = shifts
                    .Where(s => s.EmployeeId == emp.EmployeeId)
                    .Select(s => new EmployeeWorkingShift
                    {
                        WorkingDay = s.WorkingDay,
                        StartTime = s.StartTime,
                        EndTime = s.EndTime
                    })
                    .ToList();
            }

            var vm = new AdminPageVM
            {
                Services = services,
                Employees = employees
            };

            ViewBag.AdminName = $"{user.FirstName} {user.LastName}";
            ViewBag.AdminEmail = user.Email;
            ViewBag.AdminPhone = user.Phone;

            return View(vm);
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ HATA OLUŞTU");
            Console.WriteLine($"Message: {ex.Message}");
            Console.WriteLine($"StackTrace: {ex.StackTrace}");

            if (ex.InnerException != null)
            {
                Console.WriteLine("🔻 INNER EXCEPTION");
                Console.WriteLine($"Inner Message: {ex.InnerException.Message}");
                Console.WriteLine($"Inner StackTrace: {ex.InnerException.StackTrace}");
            }

            return Content(
                $"Hata Mesajı: {ex.Message}\n\n" +
                $"Inner: {ex.InnerException?.Message}\n\n" +
                $"StackTrace:\n{ex.StackTrace}"
            );
        }
    }


    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ToggleServiceStatus([FromBody] ToggleServiceStatusDto dto)
    {
        var service = _context.Services.Find(dto.ServiceId);
        if (service == null) return Json(new { success = false });

        service.IsActive = dto.IsActive;
        _context.SaveChanges();

        return Json(new { success = true });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult AddService([FromBody] Service model)
    {
        model.IsActive = true;
        _context.Services.Add(model);
        _context.SaveChanges();
        return Json(new { success = true });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult UpdateService([FromBody] Service model)
    {
        var service = _context.Services.Find(model.Id);
        if (service == null) return Json(new { success = false });

        service.ServiceName = model.ServiceName;
        service.ServiceDuration = model.ServiceDuration;
        service.ServicePrice = model.ServicePrice;

        _context.SaveChanges();
        return Json(new { success = true });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult DeleteService([FromBody] ServiceIdDto dto)
    {
        var service = _context.Services.Find(dto.ServiceId);
        if (service == null) return Json(new { success = false });

        _context.Services.Remove(service);
        _context.SaveChanges();

        return Json(new { success = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleEmployeeStatus([FromBody] ToggleEmployeeDto dto)
    {
        var emp = _context.Employees.FirstOrDefault(x => x.Id == dto.EmployeeId);
        if (emp == null) return Json(new { success = false });

        emp.IsActive = dto.IsActive;
        _context.SaveChanges();

        return Json(new { success = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteEmployee([FromBody] EmployeeIdDto dto)
    {
        using var transaction = _context.Database.BeginTransaction();

        try
        {
            var emp = _context.Employees.FirstOrDefault(x => x.Id == dto.EmployeeId);
            if (emp == null)
            {
                transaction.Rollback();
                return Json(new { success = false, message = "Employee bulunamadı" });
            }

            var shifts = _context.EmployeeShifts
                .Where(x => x.EmployeeId == emp.Id)
                .ToList();

            if (shifts.Any())
            {
                _context.EmployeeShifts.RemoveRange(shifts);
                _context.SaveChanges();
            }
            _context.Employees.Remove(emp);
            _context.SaveChanges();

            var user = _context.Users.FirstOrDefault(x => x.Id == emp.EmployeeCode);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }

            transaction.Commit();
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            return Json(new
            {
                success = false,
                message = ex.ToString()
            });
        }
    }



    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddEmployee([FromBody] AddEmployeeDto dto)
    {
        if (dto == null)
            return Json(new { success = false, message = "Eksik bilgi" });

        using var transaction = _context.Database.BeginTransaction();

        try
        {
            var userCode = "UC" + DateTime.UtcNow.ToString("yyMMddHHmmssfff");

            var user = new User
            {
                Email = dto.Email,
                IsActive = true,
                IsAdmin = false,
                Phone = dto.Phone,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Password = dto.Password,
                Id = userCode
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            var emp = new Employee
            {
                EmployeeCode = userCode,
                EmployeeProfession = dto.Position,
                IsActive = true,
            };

            _context.Employees.Add(emp);
            _context.SaveChanges();

            var shifts = dto.Days.Select(d => new EmployeeShift
            {
                EmployeeId = emp.Id,
                WorkingDay = d.WorkingDay,
                StartTime = d.StartTime,
                EndTime = d.EndTime
            }).ToList();

            _context.EmployeeShifts.AddRange(shifts);
            _context.SaveChanges();

            transaction.Commit();

            return Json(new { success = true });
        }
        catch (Exception)
        {
            transaction.Rollback();
            return Json(new { success = false, message = "Kayıt sırasında hata oluştu" });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult EditEmployee([FromBody] EditEmployeeDto dto)
    {
        using var transaction = _context.Database.BeginTransaction();
        Console.WriteLine(dto.Days);
        try
        {
            var emp = _context.Employees.FirstOrDefault(x => x.Id == dto.EmployeeId);
            if (emp == null)
                return Json(new { success = false, message = "Employee bulunamadı" });

            var user = _context.Users.FirstOrDefault(x => x.Id == emp.EmployeeCode);
            if (user == null)
                return Json(new { success = false, message = "User bulunamadı" });

            if (dto.Days == null || dto.Days.Count == 0)
            {
                return Json(new
                {
                    success = false,
                    message = "En az bir çalışma günü girilmelidir"
                });
            }

            if (dto.Days
                .GroupBy(x => x.WorkingDay)
                .Any(g => g.Count() > 1))
            {
                return Json(new
                {
                    success = false,
                    message = "Aynı gün birden fazla kez girilemez"
                });
            }

            if (dto.Days.Any(x => x.StartTime >= x.EndTime))
            {
                return Json(new
                {
                    success = false,
                    message = "Başlangıç saati bitiş saatinden büyük veya eşit olamaz"
                });
            }

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.Phone = dto.Phone;
            user.Email = dto.Email;

            emp.EmployeeProfession = dto.Position;

            _context.EmployeeShifts
                .Where(x => x.EmployeeId == emp.Id)
                .ExecuteDelete();

            var newShifts = dto.Days.Select(d => new EmployeeShift
            {
                EmployeeId = emp.Id,
                WorkingDay = d.WorkingDay,
                StartTime = d.StartTime,
                EndTime = d.EndTime
            }).ToList();

            _context.EmployeeShifts.AddRange(newShifts);

            _context.SaveChanges();
            transaction.Commit();

            return Json(new { success = true });
        }
        catch
        {
            transaction.Rollback();
            return Json(new
            {
                success = false,
                message = "Güncelleme sırasında hata oluştu"
            });
        }
    }


}
