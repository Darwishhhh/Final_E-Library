using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.Books;
using api.Helpers;
using api.interfaces;
using api.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;


namespace api.Repository
{
    public class BooksRepository : IBooksRepository
    {
        private readonly ApplicationDBBContext _context;

        public BooksRepository(ApplicationDBBContext context)
        {
            _context = context;
        }

        public Task<bool> bookExists(int id)
        {
            return _context.Books.AnyAsync(s => s.Id == id);
        }

        public async Task<Books> CreateAsync(Books bookModel)
        {
            await _context.Books.AddAsync(bookModel);
            await _context.SaveChangesAsync();
            return bookModel;
        }

        public async Task<Books?> DeleteAsync(int id)
        {
            var bookModel = await _context.Books.FirstOrDefaultAsync(x => x.Id == id);

            if (bookModel == null)
            {
                return null;
            }

            _context.Books.Remove(bookModel);
            await _context.SaveChangesAsync();
            return bookModel;
        }

        public async Task<List<Books>> GetAllAsync(QueryObject query)
        {
            var books = _context.Books.Include(c => c.Review).ThenInclude(a=> a.Users).AsQueryable();
            if (!string.IsNullOrWhiteSpace(query.Title))
            {
                books = books.Where(s => s.Title.Contains(query.Title));
            }

            if (!string.IsNullOrWhiteSpace(query.Author))
            {
                books = books.Where(s => s.Author.Contains(query.Author));
            }

            if (!string.IsNullOrWhiteSpace(query.Genre))
            {
                books = books.Where(s => s.Genre.Contains(query.Genre));
            }

            if (!string.IsNullOrWhiteSpace(query.SortBy))
            {
                if (query.SortBy.Equals("Title", StringComparison.OrdinalIgnoreCase))
                {
                    books = query.IsDecsending ? books.OrderByDescending(s => s.Title) : books.OrderBy(s => s.Title);
                }
            }

            var skipNumber = (query.PageNumber - 1) * query.PageSize;

            return await books.Skip(skipNumber).Take(query.PageSize).ToListAsync();
        }

        public async Task<Books?> GetByIdAsync(int id)
        {
            return await _context.Books
                .Include(b => b.Review)
                .ThenInclude(r => r.Users)
                .Include(b => b.Review)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<Books?> GetByTitleAsync(string title)
        {
            return await _context.Books.FirstOrDefaultAsync(s => s.Title == title);
        }

        public async Task<Books?> UpdateAsync(int id, UpdateBooksRequestDto bookDto)
        {
            var existingBook = await _context.Books.FirstOrDefaultAsync(x => x.Id == id);

            if (existingBook == null)
            {
                return null;
            }

            existingBook.Title = bookDto.Title;
            existingBook.Genre = bookDto.Genre;
            existingBook.Author = bookDto.Author;
            existingBook.description = bookDto.description;
            existingBook.TotalCopies = bookDto.TotalCopies;
            existingBook.AvailableCopies = bookDto.AvailableCopies;

            await _context.SaveChangesAsync();

            return existingBook;
        }
    }
}