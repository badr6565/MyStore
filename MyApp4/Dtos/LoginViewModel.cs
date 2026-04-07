using System.ComponentModel.DataAnnotations;

namespace MyApp4.Dtos
{
    public class LoginViewModel
    {

        [Required(ErrorMessage ="Email is required")]
        [EmailAddress]
        public String Email { get; set; }
        [DataType(DataType.Password)]
        public String Password { get; set; }
        [Display(Name ="remember me?")]
        public Boolean RememberMe { get; set; }
      

    }
}
