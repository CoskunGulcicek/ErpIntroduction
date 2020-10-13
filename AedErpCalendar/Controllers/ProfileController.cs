using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AedErpCalendar.Data.Entity;
using AedErpCalendar.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AedErpCalendar.Controllers
{
    [Authorize(Roles = "Secretary, Manager")]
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
                var managers = _userManager.Users.Where(x => x.IsManager);
                SecretaryViewModel model = new SecretaryViewModel()
                {
                    User = user,
                    Managers = managers,
                    ManagersSelectList = managers.Select(n => new SelectListItem {
                        Value = n.Id,
                        Text = $"Mg. {n.Name} {n.Surname}"
                    }).ToList()
                };
                return View("Secretary", model);
            }
            else
            {
                var managers = _userManager.Users.Where(x => x.IsManager);
                SecretaryViewModel model = new SecretaryViewModel()
                {
                    User = user,
                    Managers = managers,
                    ManagersSelectList = managers.Select(n => new SelectListItem
                    {
                        Value = n.Id,
                        Text = $"Mg. {n.Name} {n.Surname}"
                    }).ToList()
                };
                return View("Manager", model);
            }

        }

        [Authorize(Roles = "Secretary")]
        public IActionResult Secretary()
        {
            return View();
        }

        [Authorize(Roles = "Manager")]
        public IActionResult Manager()
        {
            return View();
        } 
    }
}