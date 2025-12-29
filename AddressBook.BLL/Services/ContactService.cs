using AddressBook.BLL;
using AddressBook.DAL.Repositories;
using AddressBook.Models.DTOs;
using AddressBook.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace AddressBook.BLL.Services
{
    public class ContactService : IContactService
    {
        private readonly IContactRepository _contactRepository;

        public ContactService(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }

        public async Task<PagedResult<ContactDto>> GetAllContactsAsync(ContactSearchDto searchDto)
        {
            var result = await _contactRepository.SearchContactsAsync(searchDto);

            var contactDtos = result.Items.Select(c => MapToDto(c)).ToList();

            return new PagedResult<ContactDto>
            {
                Items = contactDtos,
                TotalCount = result.TotalCount,
                PageNumber = result.PageNumber,
                PageSize = result.PageSize
            };
        }

        public async Task<ContactDto> GetContactByIdAsync(int id)
        {
            var contact = await _contactRepository.GetByIdAsync(id);
            return contact != null ? MapToDto(contact) : null;
        }

        public async Task<ContactDto> CreateContactAsync(ContactDto contactDto, IFormFile? photo)
        {
            if (photo != null)
            {
                var contact = new Contact
                {
                    FullName = contactDto.FullName,
                    JobTitleId = contactDto.JobTitleId,
                    DepartmentId = contactDto.DepartmentId,
                    MobileNumber = contactDto.MobileNumber,
                    DateOfBirth = contactDto.DateOfBirth,
                    Address = contactDto.Address,
                    Email = contactDto.Email,
                    PhotoPath = await SavePhotoAsync(photo),
                    CreatedDate = DateTime.Now
                };
                var createdContact = await _contactRepository.AddAsync(contact);
                return MapToDto(createdContact);
            }
            else
            {
                var contact = new Contact
                {
                    FullName = contactDto.FullName,
                    JobTitleId = contactDto.JobTitleId,
                    DepartmentId = contactDto.DepartmentId,
                    MobileNumber = contactDto.MobileNumber,
                    DateOfBirth = contactDto.DateOfBirth,
                    Address = contactDto.Address,
                    Email = contactDto.Email,
                    PhotoPath = "",
                    CreatedDate = DateTime.Now
                };
                var createdContact = await _contactRepository.AddAsync(contact);
                return MapToDto(createdContact);
            }

        }

        public async Task<ContactDto> UpdateContactAsync(int id, ContactDto contactDto, IFormFile photo)
        {
            var contact = await _contactRepository.GetByIdAsync(id);
            if (contact == null)
                return null;

            contact.FullName = contactDto.FullName;
            contact.JobTitleId = contactDto.JobTitleId;
            contact.DepartmentId = contactDto.DepartmentId;
            contact.MobileNumber = contactDto.MobileNumber;
            contact.DateOfBirth = contactDto.DateOfBirth;
            contact.Address = contactDto.Address;
            contact.Email = contactDto.Email;
            contact.ModifiedDate = DateTime.Now;

            if (photo != null)
            {
                DeletePhoto(contact.PhotoPath);
                contact.PhotoPath = await SavePhotoAsync(photo);
            }

            var updatedContact = await _contactRepository.UpdateAsync(contact);
            return MapToDto(updatedContact);
        }

        public async Task<bool> DeleteContactAsync(int id)
        {
            var contact = await _contactRepository.GetByIdAsync(id);
            if (contact == null)
                return false;

            DeletePhoto(contact.PhotoPath);
            return await _contactRepository.DeleteAsync(id);
        }

        public async Task<byte[]> ExportToExcelAsync()
        {
            var contacts = await _contactRepository.GetAllAsync();
            return ExcelHelper.ExportContactsToExcel(contacts);
        }

        private ContactDto MapToDto(Contact contact)
        {
            return new ContactDto
            {
                ContactId = contact.ContactId,
                FullName = contact.FullName,
                JobTitleId = contact.JobTitleId,
                JobTitleName = contact.JobTitle?.TitleName,
                DepartmentId = contact.DepartmentId,
                DepartmentName = contact.Department?.DepartmentName,
                MobileNumber = contact.MobileNumber,
                DateOfBirth = contact.DateOfBirth,
                Address = contact.Address,
                Email = contact.Email,
                PhotoPath = contact.PhotoPath,
                Age = contact.Age,
                CreatedDate = contact.CreatedDate
            };
        }

        private async Task<string> SavePhotoAsync(IFormFile photo)
        {
            if (photo == null || photo.Length == 0)
                return null;

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "photos");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}_{photo.FileName}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await photo.CopyToAsync(fileStream);
            }

            return $"/uploads/photos/{uniqueFileName}";
        }

        private void DeletePhoto(string photoPath)
        {
            if (string.IsNullOrEmpty(photoPath))
                return;

            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", photoPath.TrimStart('/'));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
    }
}
