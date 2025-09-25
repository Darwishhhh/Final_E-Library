using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Books;
using api.Helpers;
using api.Models;

namespace api.interfaces
{
    public interface IBooksRepository
    {
        Task<List<Books>> GetAllAsync(QueryObject query);
        Task<Books?> GetByIdAsync(int id);
        Task<Books?> GetByTitleAsync(string title);
        Task<Books> CreateAsync(Books bookModel);
        Task<Books?> UpdateAsync(int id, UpdateBooksRequestDto bookDto);
        Task<Books?> DeleteAsync(int id);
        Task<bool> bookExists(int id);
        
    }
}