using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AedErpCalendar.Data.Entity;
using AedErpCalendar.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace AedErpCalendar.Controllers
{
    public class AccountController : Controller
    {
        private UserManager<AppUser> _userManager;
        private SignInManager<AppUser> _signInManager;
        private RoleManager<AppRole> _roleManager;

        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager,
            RoleManager<AppRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }


        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)//login ekranımız
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            var user = await _userManager.FindByNameAsync(model.UserName);
            if(user == null)
            {
                ModelState.AddModelError(string.Empty, "Kullanıcı bulunamadı.");
                return View(model);
            }
            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe,false);
            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Profile");
            }
            ModelState.AddModelError(string.Empty, "oturum açmada hata oluştu.");
            return View(model);
            
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            AppUser user = new AppUser()
            {
                UserName = model.UserName,
                Name = model.Name,
                Surname = model.SurName,
                Email = model.Email,
                Color = model.Color,
                IsManager = model.IsManager
            };

            IdentityResult result = _userManager.CreateAsync(user, model.Password).Result;//kullanıcı oluşturuyor 

            if (result.Succeeded)//kullanıcı oluşturma başarılıysa rolu sekreterise rolünü sekreter yap değilse manager yap 
            {
                bool roleCheck = model.IsManager ? AddRole("Manager") : AddRole("Secretary");
                if (!roleCheck)
                {
                    return View("Error");
                }
                _userManager.AddToRoleAsync(user, model.IsManager ? "Manager" : "Secretary").Wait();
                return RedirectToAction("Index", "Home");
            }

            return View("Error");
        }

        public IActionResult LogOut()
        {
            _signInManager.SignOutAsync().Wait();
            return RedirectToAction("Login");
        }

        public IActionResult Denied()
        {

            return View();
        }

        //yukarıdan gelen rol bilgisi buraya gönderilir ve db ye eklenir
        private bool AddRole(string roleName)
        {
            if (!_roleManager.RoleExistsAsync(roleName).Result)
            {
                AppRole role = new AppRole()
                {
                    Name = roleName
                };

                IdentityResult result = _roleManager.CreateAsync(role).Result;
                return result.Succeeded;
            }
            return true;
        }
    }
}