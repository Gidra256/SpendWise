using System.ComponentModel.DataAnnotations;

namespace SpendWise.Models
{
    public class Expence
    {
        public int Id { get; set; }

        public decimal value { get; set; }

        [Required]
        public string? Description { get; set; }
    }
}
