using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;

namespace api.interfaces
{
    public interface IReviewsRepository
    {
        Task<List<Reviews>> GetAllAsync();
        Task<Reviews?> GetByIdAsync(int id);
        Task<Reviews> CreateAsync(Reviews reviewsModel);
        Task<Reviews?> UpdateAsync(int id, Reviews reviewsModel);
        Task<Reviews?> DeleteAsync(int id);
    }
}