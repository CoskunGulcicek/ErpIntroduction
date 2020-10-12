using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AedErpCalendar.Models
{
    public class AddorUpdateAppoinmentModel
    {
        public int Id { get; set; }
        public string UserId { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public string UserName { get; set; }
        public string UserSurname { get; set; }
        public string Description { get; set; }
    }
}
