using System;
using System.Collections.Generic;
using System.Text;

namespace ErpNLayer.Core.Models
{
    public class User
    {
        public int Id { get; set; }
        public bool IsManager { get; set; }
        public string Name { get; set; }
        public string SurName { get; set; }
        public string Title { get; set; }
        public string Email { get; set; }
        public string Team { get; set; }
        public string UserName { get; set; }

        public List<Calendar> Calendars { get; set; }
    }
}
