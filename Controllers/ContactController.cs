using Microsoft.AspNetCore.Mvc;

namespace myWebApp.Controllers;

public class ContactController : Controller
{
    public IActionResult Index()
    {
        ViewBag.Message = "Contact us at devops@example.com";
        return View();
    }
}