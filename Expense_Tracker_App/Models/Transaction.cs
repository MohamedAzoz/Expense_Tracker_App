using System.ComponentModel.DataAnnotations;

namespace Expense_Tracker_App.Models
{
    public class Transaction
    {
        
        public int Id { get; set; }
        [Required]
        [MaxLength(25)]
        [MinLength(3)]
        public string Title { get; set; }
        [Required]
        public int Amount { get; set; }
        [Required]
        public DateTime Date { get; set; }
        [Required]
        public Type Type { get; set; }



        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public string UserId { get; set; }
        public AppUser User { get; set; }
    }
}
