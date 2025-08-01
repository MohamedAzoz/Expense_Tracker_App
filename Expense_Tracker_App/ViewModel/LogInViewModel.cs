using System.ComponentModel.DataAnnotations;

namespace Expense_Tracker_App.ViewModel
{
    public class LogInViewModel
    {
        [Required]
        [MaxLength(25)]
        [MinLength(3)]
        public string UserName { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }

    }
}
