using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AedErpCalendar.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage ="Lütfen kullanıcı adını belirtiniz.")]
        [Display(Name ="Kullanıcı Adınız")]
        public string UserName { get; set; }
        
        [Required(ErrorMessage = "Lütfen adınızı belirtiniz.")]
        [Display(Name = "Adınız")]
        public string Name { get; set; }
        
        [Required(ErrorMessage = "Lütfen Soyadınızı belirtiniz.")]
        [Display(Name = "Soyadınız")]
        public string SurName { get; set; }
        
        [Required(ErrorMessage = "Lütfen şifrenizi belirtiniz.")]
        [Display(Name = "şifreniz")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        
        [Required(ErrorMessage = "Lütfen emailinizi belirtiniz.")]
        [Display(Name = "emailiniz")]
        [EmailAddress(ErrorMessage ="Lütfen email alanını kontrol ediniz")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Lütfen randevu rengini belirtiniz.")]
        [Display(Name = "Randevu Rengi")]
        public string Color { get; set; }


        [Display(Name = "Doktorum")]
        public bool IsManager { get; set; }
    }
}
