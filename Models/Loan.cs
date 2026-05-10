using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Loan
    {
        public int Id { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime LoanDate { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        public DateTime? ReturnDate { get; set; }   // nullable — book not yet returned

        // Foreign key → Book (one-to-many)
        [Required]
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        // Foreign key → Member (one-to-many)
        [Required]
        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;
    }
}
