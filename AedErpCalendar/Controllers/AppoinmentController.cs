using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AedErpCalendar.Data;
using AedErpCalendar.Data.Entity;
using AedErpCalendar.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AedErpCalendar.Controllers
{
    public class AppoinmentController : Controller
    {
        private ApplicationDbContext _context;
        public AppoinmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public JsonResult GetAppoinments()
        {
            var model = _context.Appointments
                .Include(x => x.User).Select(x => new AppoinmentViewModel()
                {
                    Id = x.Id,
                    Manager = x.User.Name + " " + x.User.Surname,
                    UserName = x.UserName,
                    UserSurname = x.UserSurname,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    Description = x.Description,
                    Color = x.User.Color,
                    UserId = x.User.Id
                });
            return Json(model);
        }

        public JsonResult GetAppoinmentsByDentist(string userId = "")
        {
            var model = _context.Appointments.Where(x => x.UserId == userId)
                .Include(x => x.User).Select(x => new AppoinmentViewModel()
                {
                    Id = x.Id,
                    Manager = x.User.Name + " " + x.User.Surname,
                    UserName = x.UserName,
                    UserSurname = x.UserSurname,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    Description = x.Description,
                    Color = x.User.Color,
                    UserId = x.User.Id 
                });

            return Json(model);
        }

        [HttpPost]
        public JsonResult AddOrUpdateAppoinment(AddorUpdateAppoinmentModel model)
        {
            //Validasyon
            if (model.Id == 0)
            {
                Appointment entity = new Appointment()
                {
                    CreatedDate = DateTime.Now,
                    StartDate = model.StartDate,
                    EndDate = model.EndDate,
                    UserName = model.UserName,
                    UserSurname= model.UserSurname,
                    Description = model.Description,
                    UserId = model.UserId
                };

                _context.Add(entity);
                 _context.SaveChanges();
            }
            else
            {
                var entity = _context.Appointments.SingleOrDefault(x => x.Id == model.Id);
                if (entity == null)
                {
                    return Json("Güncellenecek veri bulunamadı.");
                }
                entity.UpdatedDate = DateTime.Now;
                entity.UserName = model.UserName;
                entity.UserSurname = model.UserSurname;
                entity.Description = model.Description;
                entity.StartDate = model.StartDate;
                entity.EndDate = model.EndDate;
                entity.UserId = model.UserId;

                _context.Update(entity);
                _context.SaveChanges();
            }

            return Json("200");
        }

        public JsonResult DeleteAppointment(int id = 0)
        {
            var entity = _context.Appointments.SingleOrDefault(x => x.Id == id);
            if (entity == null)
            {
                return Json("Kayıt bulunamadı.");
            }
            _context.Remove(entity);
            _context.SaveChanges();
            return Json("200");
        }
    }
}