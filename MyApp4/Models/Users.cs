using Microsoft.AspNetCore.Identity;

namespace MyApp4.Models
{
    public class Users: IdentityUser
    {
        public String FullName { get; set; }
    }
}
