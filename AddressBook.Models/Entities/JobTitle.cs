using System.ComponentModel.DataAnnotations;

namespace AddressBook.Models.Entities
{
    public class JobTitle
    {
        [Key]
        public int JobTitleId { get; set; }

        [Required]
        [StringLength(100)]
        public string TitleName { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation property
        public virtual ICollection<Contact>? Contacts { get; set; }
    }
}