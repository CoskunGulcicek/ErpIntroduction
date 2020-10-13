using AedErpCalendar.Data.Entity;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AedErpCalendar.Models
{
    public class SecretaryViewModel
    {
        public AppUser User { get; set; }
        public IEnumerable<AppUser> Managers { get; set; }
        public List<SelectListItem> ManagersSelectList { get; internal set; }
    }
}
