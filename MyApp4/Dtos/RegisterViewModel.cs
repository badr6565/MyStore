using System.ComponentModel.DataAnnotations;

namespace MyApp4.Dtos
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "name is requried")]
        public String Name { get; set; }
        [Required(ErrorMessage = "Email is requried")]
        [EmailAddress]
        public String Email { get; set; }
        [Required(ErrorMessage = "Password is requried")]
        [StringLength(40, MinimumLength = 8, ErrorMessage = "the ")]
        [DataType(DataType.Password)]
        [Compare("ConfirmPassword", ErrorMessage = "Password does not match ")]
        public String Password { get; set; }

        [Required(ErrorMessage = "confirm password is required ")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password ")]
        public String ConfirmPassword { get; set; }
    }
}
