using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AddressBook.BLL.Services;
using AddressBook.Models.DTOs;

namespace AddressBook.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        private readonly IContactService _contactService;

        public ContactsController(IContactService contactService)
        {
            _contactService = contactService;
        }

        [HttpPost("search")]
        public async Task<IActionResult> SearchContacts([FromBody] ContactSearchDto searchDto)
        {
            var result = await _contactService.GetAllContactsAsync(searchDto);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetContact(int id)
        {
            var contact = await _contactService.GetContactByIdAsync(id);
            if (contact == null)
                return NotFound();

            return Ok(contact);
        }

        [HttpPost]
        public async Task<IActionResult> CreateContact([FromForm] ContactDto contactDto, IFormFile? photo)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _contactService.CreateContactAsync(contactDto, photo);
            return CreatedAtAction(nameof(GetContact), new { id = result.ContactId }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateContact(int id, [FromForm] ContactDto contactDto, IFormFile? photo)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _contactService.UpdateContactAsync(id, contactDto, photo);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContact(int id)
        {
            var result = await _contactService.DeleteContactAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportToExcel()
        {
            var fileBytes = await _contactService.ExportToExcelAsync();
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "AddressBook.xlsx");
        }
    }
}