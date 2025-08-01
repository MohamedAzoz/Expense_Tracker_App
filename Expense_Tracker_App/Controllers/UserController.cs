using Microsoft.AspNetCore.Mvc;

namespace Expense_Tracker_App.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
