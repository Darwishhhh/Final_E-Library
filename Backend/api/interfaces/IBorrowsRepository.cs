using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Borrows;
using api.Models;

namespace api.interfaces
{
    public interface IBorrowsRepository
    {
        Task<List<BorrowedBooksDto>> GetUserBorrowed(Users user);
        Task<Borrows> CreateAsync(Borrows borrow);
        Task<Borrows?> ReturnBookAsync(string userId, int bookId);
        
    }
}