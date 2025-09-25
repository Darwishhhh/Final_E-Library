using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.Borrows;
using api.interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class BorrowsRepository : IBorrowsRepository
    {
        private readonly ApplicationDBBContext _context;
        public BorrowsRepository(ApplicationDBBContext context)
        {
            _context = context;
        }

        public async Task<Borrows> CreateAsync(Borrows borrow)
        {
           // await _context.Books.Update(find)
            await _context.Borrows.AddAsync(borrow);
            await _context.SaveChangesAsync();
            return borrow;
        }

        public async Task<List<BorrowedBooksDto>> GetUserBorrowed(Users user)
        {
            return await _context.Borrows.Where(u=> u.UsersId == user.Id)
            .Include(b=> b.Books)
            .Select(b=> new BorrowedBooksDto
            {
                BookID = b.Books.Id,
                Title = b.Books.Title,
                Genre=b.Books.Genre,
                Author=b.Books.Author,
                description=b.Books.description,
                TotalCopies=b.Books.TotalCopies,
                AvailableCopies=b.Books.AvailableCopies,
                BorrowedAt = b.BorrowedAt,
                DueDate=b.DueDate,
                ReturnDate=b.ReturnDate

            }).ToListAsync();
            
        }

        public async Task<Borrows?> ReturnBookAsync(string userId, int bookId)
        {
            var borrow = await _context.Borrows
            .FirstOrDefaultAsync(b => b.UsersId == userId && b.BookID == bookId && b.ReturnDate == null);

            if (borrow == null)
            {
                return null;
            }

            borrow.ReturnDate = DateTime.Now;
            _context.Borrows.Update(borrow);

            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == bookId);

            if (book != null)
            {
                book.AvailableCopies++;
                _context.Books.Update(book);
            }

            await _context.SaveChangesAsync();

            return borrow;
        }
        
    }
}