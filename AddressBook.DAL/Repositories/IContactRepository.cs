using AddressBook.Models.Entities;
using AddressBook.Models.DTOs;

namespace AddressBook.DAL.Repositories
{
    public interface IContactRepository : IGenericRepository<Contact>
    {
        Task<PagedResult<Contact>> SearchContactsAsync(ContactSearchDto searchDto);
    }
}