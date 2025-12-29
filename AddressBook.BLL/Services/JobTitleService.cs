using AddressBook.DAL.Repositories;
using AddressBook.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AddressBook.BLL.Services
{
    public class JobTitleService : IJobTitleService
    {
        private readonly IGenericRepository<JobTitle> _jobTitleRepository;

        public JobTitleService(IGenericRepository<JobTitle> jobTitleRepository)
        {
            _jobTitleRepository = jobTitleRepository;
        }

        public async Task<IEnumerable<JobTitle>> GetAllJobTitlesAsync()
        {
            return await _jobTitleRepository.GetAllAsync();
        }

        public async Task<JobTitle> GetJobTitleByIdAsync(int id)
        {
            return await _jobTitleRepository.GetByIdAsync(id);
        }

        public async Task<JobTitle> CreateJobTitleAsync(JobTitle jobTitle)
        {
            jobTitle.CreatedDate = DateTime.Now;
            jobTitle.IsActive = true;
            return await _jobTitleRepository.AddAsync(jobTitle);
        }

        public async Task<JobTitle> UpdateJobTitleAsync(int id, JobTitle jobTitle)
        {
            var existing = await _jobTitleRepository.GetByIdAsync(id);
            if (existing == null)
                return null;

            existing.TitleName = jobTitle.TitleName;
            existing.IsActive = jobTitle.IsActive;

            return await _jobTitleRepository.UpdateAsync(existing);
        }

        public async Task<bool> DeleteJobTitleAsync(int id)
        {
            return await _jobTitleRepository.DeleteAsync(id);
        }
    }
}
