using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[AllowAnonymous]
public class ErrorController : Controller
{
    [Route("Error")]
    public IActionResult Index()
    {
        return View("Error");
    }

    [Route("Error/404")]
    public IActionResult PageNotFound()
    {
        return View("NotFound");
    }
}
