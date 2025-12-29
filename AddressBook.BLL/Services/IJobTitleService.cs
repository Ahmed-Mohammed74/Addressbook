using AddressBook.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AddressBook.BLL.Services
{
    public interface IJobTitleService
    {
        Task<IEnumerable<JobTitle>> GetAllJobTitlesAsync();
        Task<JobTitle> GetJobTitleByIdAsync(int id);
        Task<JobTitle> CreateJobTitleAsync(JobTitle jobTitle);
        Task<JobTitle> UpdateJobTitleAsync(int id, JobTitle jobTitle);
        Task<bool> DeleteJobTitleAsync(int id);
    }
}
