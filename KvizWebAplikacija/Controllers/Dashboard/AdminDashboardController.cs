using KvizWebAplikacija.Filters;
using Microsoft.AspNetCore.Mvc;
namespace KvizWebAplikacija.Controllers.Dashboard
{
    [UlogaAuthorize(1)]
    public class AdminDashboardController : Controller
    {
        public IActionResult AdminDashboard()
        {
            return View("~/Views/Dashboard/AdminDashboard.cshtml");
        }
    }
}
