using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class ReviewsRepository : IReviewsRepository
    {
        private readonly ApplicationDBBContext _context;
        public ReviewsRepository(ApplicationDBBContext context)
        {
            _context = context;
        }

        public async Task<Reviews> CreateAsync(Reviews reviewsModel)
        {
            await _context.AddAsync(reviewsModel);
            await _context.SaveChangesAsync();

            return reviewsModel;
        }

        public async Task<Reviews?> DeleteAsync(int id)
        {
            var reviewsModel = await _context.Reviews.FindAsync(id);

            if (reviewsModel == null)
            {
                return null;
            }

            _context.Reviews.Remove(reviewsModel);
            await _context.SaveChangesAsync();

            return reviewsModel;
        }

        public async Task<List<Reviews>> GetAllAsync()
        {
            return await _context.Reviews.Include(a=> a.Users).ToListAsync();
        }

        public async Task<Reviews?> GetByIdAsync(int id)
        {
            return await _context.Reviews.Include(a=> a.Users).FirstOrDefaultAsync(c=> c.ID == id);
        }

        public async Task<Reviews?> UpdateAsync(int id, Reviews reviewsModel)
        {
            var existingReview = await _context.Reviews.FindAsync(id);

            if (existingReview == null)
            {
                return null;
            }
           
            existingReview.Rating = reviewsModel.Rating;
            existingReview.Comments = reviewsModel.Comments;

            await _context.SaveChangesAsync();

            return existingReview;
        }
    }
}