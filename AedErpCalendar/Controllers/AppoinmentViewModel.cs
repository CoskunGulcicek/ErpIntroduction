using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AedErpCalendar.Controllers
{
    public class AppoinmentViewModel
    {
        public int Id { get; set; }
        public string Manager { get; internal set; }
        public string UserName { get; internal set; }
        public string UserSurname { get; internal set; }
        public DateTime StartDate { get; internal set; }
        public DateTime EndDate { get; internal set; }
        public string Description { get; internal set; }
        public string UserId { get; internal set; }
        public string Color { get; internal set; }
    }
}
