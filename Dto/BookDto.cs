using System.ComponentModel.DataAnnotations;

namespace BookStack.Dto
{
    public class BookDto
    {
        [Required, MaxLength(100)]
        public string BookName { get; set; } = "";
        [Required, MaxLength(100)]
        public string Author { get; set; } = "";
        public IFormFile? BookImage { get; set; }
        [Required]
        public int Price { get; set; } = 0;

        public string Genre { get; set; } = "";
    }
}
