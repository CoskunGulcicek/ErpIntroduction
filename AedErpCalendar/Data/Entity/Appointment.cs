using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AedErpCalendar.Data.Entity
{
    public class Appointment
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public AppUser User { get; set; }//navigation proparty UserId nin foregin olduğunu buradan anlar ilişkiyi kurars
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public string UserName { get; set; }
        public string UserSurname { get; set; }
        public string Description { get; set; }
    }
}
