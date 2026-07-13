using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementApp.Models
{
    public enum BorrowStatus
    {
        Borrowing = 0,
        Returned = 1,
        Overdue = 2
    }

    [Table("BorrowTickets")]
    public class BorrowTicket
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int BookId { get; set; }

        [Required]
        public int MemberId { get; set; }

        [Required]
        public DateTime BorrowDate { get; set; } = DateTime.Now;

        public DateTime? ReturnDate { get; set; }

        [Required]
        public BorrowStatus Status { get; set; } = BorrowStatus.Borrowing;

        public string? Review { get; set; }

        public string? ConditionStatus { get; set; }

        // Navigation properties
        [ForeignKey(nameof(BookId))]
        public Book? Book { get; set; }

        [ForeignKey(nameof(MemberId))]
        public Member? Member { get; set; }
    }
}
