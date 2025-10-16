using MathNet.Numerics;
using System.ComponentModel.DataAnnotations;

namespace BookStack.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }
        [Required,MaxLength(100)]
        public string BookName { get; set; } = "";
        [Required,MaxLength(100)]
        public string Author { get; set; } = "";
        [Required,MaxLength(100)]
        public string BookImageName { get; set; } = "";
        [Required]
        public int Price { get; set; } = 0;

        [Required,MaxLength(15)]
        public string Genre { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
