using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author is required.")]
        [StringLength(100)]
        public string Author { get; set; } = string.Empty;

        [StringLength(20)]
        public string? ISBN { get; set; }

        [Range(1000, 2100, ErrorMessage = "Enter a valid year.")]
        public int YearPublished { get; set; }

        // Navigation property — one Book has many Loans
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}
