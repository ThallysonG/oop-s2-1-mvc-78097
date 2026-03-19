namespace oop_s2_1_mvc_78097.Models
using System.ComponentModel.DataAnnotations;

namespace CommunityLibraryDesk.Models
{
    public class Member
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Phone]
        public string? Phone { get; set; }

        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}