using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Expense_Tracker_App.ViewModel;

namespace Expense_Tracker_App.Controllers
{
    [Authorize(Roles ="Admin")]
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> roleManager;

        public RoleController(RoleManager<IdentityRole> roleManager)
        {
            this.roleManager = roleManager;
        }
        [HttpGet]
        public IActionResult AddRole()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SaveRole(RoleViewModel roleVM)
        {
            if (ModelState.IsValid)
            {
                IdentityRole identityRole =new IdentityRole();
                identityRole.Name=roleVM.RoleName.ToString(); 
                IdentityResult identityResult=
                    await roleManager.CreateAsync(identityRole);
                if (identityResult.Succeeded)
                {
                    ViewBag.success = true;
                    return View("AddRole");
                }
                foreach (var item in identityResult.Errors)
                {
                    ModelState.AddModelError("", item.Description); 
                }
            }
            return View("AddRole",roleVM);
        }
    }
}
