using Expense_Tracker_App.Models;
using Expense_Tracker_App.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Expense_Tracker_App.Controllers
{
    public class AccountController : Controller
    {
        private SignInManager<AppUser> signInManager;
        private UserManager<AppUser> userManager;

        public AccountController(
            SignInManager<AppUser> signInManager 
            , UserManager<AppUser> userManager
            )
        {
            this.signInManager = signInManager;
            this.userManager = userManager;
        }

        [HttpGet]
        public IActionResult SignIn()
        {
            return View("SignIn");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignIn(SignInViewModel model) 
        {
            if (ModelState.IsValid)
            {
                AppUser appUser = new AppUser();
                appUser.Email = model.Email;
                appUser.UserName = model.UserName;
                appUser.PasswordHash = model.Password;
                IdentityResult identityResult= await userManager.CreateAsync( appUser,model.Password );
                if (identityResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(appUser, "User");
                   await signInManager.SignInAsync(appUser, false);
                    return RedirectToAction("Index", "Dashboard"); // <-----<===>-----> create this view
                }
                foreach (var item in identityResult.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }
            }
                return View("SignIn", model);
        }

        [HttpGet]
        public IActionResult LogIn()
        {
            return View("LogIn");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogIn(LogInViewModel model) 
        {
            if (ModelState.IsValid)
            {
                AppUser appUser= await userManager.FindByNameAsync(model.UserName);
                if (appUser != null)
                {
                bool found = await userManager.CheckPasswordAsync(appUser, model.Password);
                    if (found==true)
                    {
                      await  signInManager.SignInAsync(appUser, model.RememberMe);
                        return RedirectToAction("Index", "Dashboard");   //  ======> ======> =====>   xxxxxxxxxxxxxxxxxxxxxx
                    }
                }
                ModelState.AddModelError("", "Username OR Password Wrong");
            }
            return View("LogIn",model);
        }

        [HttpGet]
        public async Task<IActionResult> Logout() { 
            await  signInManager.SignOutAsync();
            return View("SignIn");
        }

    }
}
