using Microsoft.AspNetCore.Mvc;

namespace SurvX.Web.Controllers;

public class SignController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}
