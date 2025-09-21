using System.ComponentModel.DataAnnotations;

namespace Smartspendproj.Models
{
    public class Expenses
    {
        public int Id { get; set; }
        public decimal Value { get; set; }

        [Required]
        public string? Description { get; set; }
    }
}
