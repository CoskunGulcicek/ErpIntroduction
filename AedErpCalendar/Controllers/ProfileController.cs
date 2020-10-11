using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AedErpCalendar.Data.Entity;
using AedErpCalendar.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AedErpCalendar.Controllers
{
    public class ProfileController : Controller
    {
        private UserManager<AppUser> _userManager;

        public ProfileController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            AppUser user = _userManager.Users.SingleOrDefault(x => x.UserName == HttpContext.User.Identity.Name);

            if (user == null)
            {
                return View("Error");
            }

            if (_userManager.IsInRoleAsync(user, "Secretary").Result)
            {//sekreterse modeli aşağıdakilerle doldur ki ajanda ekranında doktorlara erişesin
                SecretaryViewModel model = new SecretaryViewModel()
                {
                    User = user,
                    Managers = _userManager.Users.Where(x => x.IsManager)
                };
                return View("Secretary", model);
            }
            else
            {

                return View("Manager");
            }

        }

        public IActionResult Secretary()
        {
            return View();
        }

        public IActionResult Manager()
        {
            return View();
        }
    }
}