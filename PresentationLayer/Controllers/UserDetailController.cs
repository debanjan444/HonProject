using DataAccessLayer.Model;
using DataAccessLayer.Repository;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Models;

namespace PresentationLayer.Controllers
{
    public class UserDetailController : Controller
    {
        private readonly IUserRepository repo;
        public UserDetailController(IUserRepository repo)
        {
            this.repo = repo;   
        }
        public IActionResult Index()
        {
            if(HttpContext.Session.GetString("email") == null)
            {
                return RedirectToAction("Login", "Admin");
            }
            List<UserDetail> ud = repo.GetUserList();
            List<UserDetailViewModel> uvm = new List<UserDetailViewModel>();
            foreach (var udItem in ud) {
                UserDetailViewModel uv = new UserDetailViewModel();
                uv.Id = udItem.Id;
                uv.FirstName  = udItem.FirstName;
                uv.LastName = udItem.LastName;
                uv.EmailId = udItem.EmailId;
                uv.Max_Budget = udItem.Max_Budget;
                uv.Phone = udItem.Phone;
                uv.Location = udItem.Location;
                uv.Property_Type= udItem.Property_Type;
                uvm.Add(uv);
            
            }
            return View(uvm);
        }
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("email") == null)
            {
                return RedirectToAction("Login", "Admin");
            }
            return View();
        }
        [HttpPost]
        public IActionResult Create(UserDetailViewModel uv) {
            if (ModelState.IsValid)
            {
                UserDetail u = new UserDetail();
                u.Id = uv.Id;
                u.FirstName = uv.FirstName;
                u.LastName = uv.LastName;
                u.EmailId = uv.EmailId;
                u.Max_Budget = uv.Max_Budget;
                u.Phone = uv.Phone;
                u.Location = uv.Location;
                u.Property_Type = uv.Property_Type;
                bool x = repo.AddUserDetail(u);
                if (x == true)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return View();
                }
            }
            return View();
        
        }
        public IActionResult Details(int id)
        {
            if (HttpContext.Session.GetString("email") == null)
            {
                return RedirectToAction("Login", "Admin");
            }
            UserDetail u = repo.GetUser(id);
            if(u != null)
            {
                UserDetailViewModel uv = new UserDetailViewModel();
                uv.Id = id;
                uv.FirstName = u.FirstName;
                uv.LastName = u.LastName;
                uv.EmailId = u.EmailId;
                uv.Max_Budget = u.Max_Budget;
                uv.Phone = u.Phone;
                uv.Location = u.Location;
                uv.Property_Type = u.Property_Type;
                return View(uv);
            }
            return View();


        }
        public IActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("email") == null)
            {
                return RedirectToAction("Login", "Admin");
            }
            UserDetail u = repo.GetUser(id);
            if (u != null)
            {
                UserDetailViewModel uv = new UserDetailViewModel();
                uv.Id = id;
                uv.FirstName = u.FirstName;
                uv.LastName = u.LastName;
                uv.EmailId = u.EmailId;
                uv.Max_Budget = u.Max_Budget;
                uv.Phone = u.Phone;
                uv.Location = u.Location;
                uv.Property_Type = u.Property_Type;
                return View(uv);
            }
            return View();
        }
        [HttpPost]
        public IActionResult Edit(UserDetailViewModel uv)
        {
            if (ModelState.IsValid)
            {
                UserDetail u = new UserDetail();
                u.Id = uv.Id;
                u.FirstName = uv.FirstName;
                u.LastName = uv.LastName;
                u.EmailId = uv.EmailId;
                u.Max_Budget = uv.Max_Budget;
                u.Phone = uv.Phone;
                u.Location = uv.Location;
                u.Property_Type = uv.Property_Type;
                bool x = repo.EditUserDetail(uv.Id, u);
                if (x == true)
                {
                    return RedirectToAction("Index");
                }
                return View();
            }
            return View();
        }


    }
}
