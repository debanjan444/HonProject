using DataAccessLayer.Model;
using DataAccessLayer.Repository;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Models;

namespace PresentationLayer.Controllers
{
    public class AdminController : Controller
    {
        private readonly IUserRepository repo;
        public AdminController(IUserRepository repo)
        {
            this.repo = repo;
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(AdminViewModel av)
        {
            AdminUser ad = repo.ValidateAdminUser(av.EmailId, av.Password);
            if (ad != null) {
                HttpContext.Session.SetString("email", av.EmailId);
                return RedirectToAction("Index", "UserDetail");
            
            }
            return View();

        }

    }
}
