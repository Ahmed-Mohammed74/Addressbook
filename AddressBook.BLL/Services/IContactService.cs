using AddressBook.Models.DTOs;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AddressBook.BLL.Services
{
    public interface IContactService
    {
        Task<PagedResult<ContactDto>> GetAllContactsAsync(ContactSearchDto searchDto);
        Task<ContactDto> GetContactByIdAsync(int id);
        Task<ContactDto> CreateContactAsync(ContactDto contactDto, IFormFile? photo);
        Task<ContactDto> UpdateContactAsync(int id, ContactDto contactDto, IFormFile photo);
        Task<bool> DeleteContactAsync(int id);
        Task<byte[]> ExportToExcelAsync();
    }
}
