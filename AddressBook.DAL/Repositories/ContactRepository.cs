using Microsoft.EntityFrameworkCore;
using AddressBook.DAL.Data;
using AddressBook.Models.Entities;
using AddressBook.Models.DTOs;

namespace AddressBook.DAL.Repositories
{
    public class ContactRepository : GenericRepository<Contact>, IContactRepository
    {
        public ContactRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<Contact> GetByIdAsync(int id)
        {
            return await _context.Contacts
                .Include(c => c.JobTitle)
                .Include(c => c.Department)
                .FirstOrDefaultAsync(c => c.ContactId == id);
        }

        public override async Task<IEnumerable<Contact>> GetAllAsync()
        {
            return await _context.Contacts
                .Include(c => c.JobTitle)
                .Include(c => c.Department)
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync();
        }

        public async Task<PagedResult<Contact>> SearchContactsAsync(ContactSearchDto searchDto)
        {
            var query = _context.Contacts
                .Include(c => c.JobTitle)
                .Include(c => c.Department)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(searchDto.FullName))
                query = query.Where(c => c.FullName.Contains(searchDto.FullName));

            if (searchDto.JobTitleId.HasValue)
                query = query.Where(c => c.JobTitleId == searchDto.JobTitleId.Value);

            if (searchDto.DepartmentId.HasValue)
                query = query.Where(c => c.DepartmentId == searchDto.DepartmentId.Value);

            if (!string.IsNullOrWhiteSpace(searchDto.MobileNumber))
                query = query.Where(c => c.MobileNumber.Contains(searchDto.MobileNumber));

            if (searchDto.DateOfBirthFrom.HasValue)
                query = query.Where(c => c.DateOfBirth >= searchDto.DateOfBirthFrom.Value);

            if (searchDto.DateOfBirthTo.HasValue)
                query = query.Where(c => c.DateOfBirth <= searchDto.DateOfBirthTo.Value);

            if (!string.IsNullOrWhiteSpace(searchDto.Address))
                query = query.Where(c => c.Address.Contains(searchDto.Address));

            if (!string.IsNullOrWhiteSpace(searchDto.Email))
                query = query.Where(c => c.Email.Contains(searchDto.Email));

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(c => c.CreatedDate)
                .Skip((searchDto.PageNumber - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .ToListAsync();

            return new PagedResult<Contact>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = searchDto.PageNumber,
                PageSize = searchDto.PageSize
            };
        }
    }
}