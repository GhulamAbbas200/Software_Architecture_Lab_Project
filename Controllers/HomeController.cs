using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMS.DesignPatterns.Factory;

namespace LMS.Controllers
{
    public class HomeController : Controller
    {
        private readonly DashboardFactory _dashboardFactory;

        public HomeController(DashboardFactory dashboardFactory)
        {
            _dashboardFactory = dashboardFactory;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            return RedirectToAction("Dashboard");
        }

        public IActionResult Dashboard()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var role = HttpContext.Session.GetString("Role");

            if (userId == null || string.IsNullOrEmpty(role))
            {
                return RedirectToAction("Login", "Account");
            }

            // Using the Dashboard Factory Method pattern to get the appropriate model
            var viewModel = _dashboardFactory.CreateDashboard(role, userId.Value);

            return View(viewModel);
        }
    }
}
