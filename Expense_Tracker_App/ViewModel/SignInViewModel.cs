using System.ComponentModel.DataAnnotations;

namespace Expense_Tracker_App.ViewModel
{
    public class SignInViewModel
    {
        [Required]
        [MaxLength(25)]
        [MinLength(3)]
        public string UserName { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        [RegularExpression(@"[a-zA-Z0-9]+@gmail\.com$")]
        public string Email { get; set; }
    }
}
