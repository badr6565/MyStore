using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MyApp4.Dtos;
using MyApp4.Models;

namespace MyApp4.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<Users> signInmanager;
        private readonly UserManager<Users> userManager;
        private readonly RoleManager<IdentityRole> roleManager;

        public AccountController(SignInManager<Users> signInmanager, UserManager<Users> userManager, RoleManager<IdentityRole> roleManager)
        {
            this.signInmanager = signInmanager;
            this.userManager = userManager;
            this.roleManager = roleManager;
        }

        [HttpGet]
        public IActionResult Login() {
            return View();

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async   Task<IActionResult> Login(LoginViewModel model) {


            if (!ModelState.IsValid) {
                return View(model);
                    }

            var result = await signInmanager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (result.Succeeded) {

                return RedirectToAction("Index", "Home");

            }

            ModelState.AddModelError(String.Empty, "invalid login ");
            return View(model); 
        
        
        
        }
        [HttpGet]
       
        public IActionResult Register() {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model) {

            if (!ModelState.IsValid) {
                return View();

            }

            var user = new Users
            {
                FullName = model.Name,
                UserName = model.Email,
                NormalizedUserName = model.Email.ToUpper(),
                Email = model.Email,
                NormalizedEmail = model.Email.ToUpper()
            };

            var result = await userManager.CreateAsync(user,model.Password);

            if (result.Succeeded) {
                var roleExist = await roleManager.RoleExistsAsync("User");

                if (!roleExist) {
                    var role = new IdentityRole("User");
                    await roleManager.CreateAsync(role);

                }
                await userManager.AddToRoleAsync(user, "User");

                await signInmanager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Login","Account");

            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);

        
        
        }
        [HttpGet]
        public IActionResult VerifyEmail() {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyEmail(VerifyEmailViewModel model) {
            if (!ModelState.IsValid) {
                return View(model);
            }
            var user = await userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "user not found ");
                return View(model);
            }
            else { return RedirectToAction("ChangePassword", "Account", new { username=user.UserName}); }
        }
        [HttpGet]
        public IActionResult ChangePassword(string username) {
            if (string.IsNullOrEmpty(username)) {
                return RedirectToAction("VerifyEmail", "Account");
            } ;
            return View(new ChangePasswordViewModel { Email=username});


        }
        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model) {
            if (!ModelState.IsValid) {
                ModelState.AddModelError("", "somthing went wrong ");
                return View(model);
                    
                    }
            var user = await userManager.FindByNameAsync(model.Email);
            if (user == null) {

                ModelState.AddModelError("", "User not found");
                return View(model);
            }

            var result = await userManager.RemovePasswordAsync(user);
            if (result.Succeeded)
            {
                result = await userManager.AddPasswordAsync(user, model.NewPassword);
                return RedirectToAction("Login", "Account");
            }
            else {

                foreach (var error in result.Errors) {
                    ModelState.AddModelError("", error.Description);
                }
                return View(model);            
            }
        
        
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout() {
            await signInmanager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        
        }

      

    }
}
