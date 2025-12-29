using System.ComponentModel.DataAnnotations;

namespace AddressBook.Models.DTOs
{
    public class ContactDto
    {
        public int ContactId { get; set; }

        [Required]
        [StringLength(150)]
        public string FullName { get; set; }

        [Required]
        public int JobTitleId { get; set; }

        public string? JobTitleName { get; set; } 

        [Required]
        public int DepartmentId { get; set; }

        public string? DepartmentName { get; set; }

        [Required]
        [Phone]
        public string MobileNumber { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [StringLength(500)]
        public string Address { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string? PhotoPath { get; set; }

        public int Age { get; set; }

        public DateTime CreatedDate { get; set; }
    }

    public class ContactSearchDto
    {
        public string? FullName { get; set; }
        public int? JobTitleId { get; set; }
        public int? DepartmentId { get; set; }
        public string? MobileNumber { get; set; }
        public DateTime? DateOfBirthFrom { get; set; }
        public DateTime? DateOfBirthTo { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class PagedResult<T>
    {
        public List<T> Items { get; set; }
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}