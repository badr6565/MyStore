using System.ComponentModel.DataAnnotations;

namespace MyApp4.Dtos
{
    public class VerifyEmailViewModel
    {

        [Required(ErrorMessage = "Email is requried")]
        [EmailAddress]
        public String Email { get; set; }
        

    }
}
