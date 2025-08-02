using System.ComponentModel.DataAnnotations;

namespace HyperLinkPractical.Models
{
    public class Contact
    {
        [Key]
        public Guid ContactKey { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
        public DateTime JoiningDate { get; set; }
        public string MemberType { get; set; }
        public string? JobTitle { get; set; }
        public bool IsMember { get; set; }
    }
}
