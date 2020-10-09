using System;
using System.Collections.Generic;
using System.Text;

namespace ErpNLayer.Core.Models
{
    public class Calendar
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public User User { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        
        public string UserName { get; set; }
        public string SurName { get; set; }
        public string Description { get; set; }

    }
}
