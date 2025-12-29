using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AddressBook.BLL.Services;
using AddressBook.Models.Entities;

namespace AddressBook.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class JobTitlesController : ControllerBase
    {
        private readonly IJobTitleService _jobTitleService;

        public JobTitlesController(IJobTitleService jobTitleService)
        {
            _jobTitleService = jobTitleService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var jobTitles = await _jobTitleService.GetAllJobTitlesAsync();
            return Ok(jobTitles);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var jobTitle = await _jobTitleService.GetJobTitleByIdAsync(id);
            if (jobTitle == null)
                return NotFound();

            return Ok(jobTitle);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] JobTitle jobTitle)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _jobTitleService.CreateJobTitleAsync(jobTitle);
            return CreatedAtAction(nameof(GetById), new { id = result.JobTitleId }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] JobTitle jobTitle)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _jobTitleService.UpdateJobTitleAsync(id, jobTitle);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _jobTitleService.DeleteJobTitleAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}