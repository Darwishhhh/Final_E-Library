using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Reviews;
using api.Models;

namespace api.Mappers
{
    public static class ReviewsMappers
    {
        public static ReviewsDto ToReviewsDto(this Reviews reviewsModel)
        {
            return new ReviewsDto
            {
                ID = reviewsModel.ID,
                BookID = reviewsModel.BookID,
                Rating = reviewsModel.Rating,
                Comments = reviewsModel.Comments,
                CreatedOn = reviewsModel.CreatedOn,
                CreatedBy = reviewsModel.Users.UserName

            };
        }

        public static Reviews ToReviewsFromCreate(this CreateReviewsDto reviewsDto)
        {
            return new Reviews
            {
                Rating = reviewsDto.Rating,
                Comments = reviewsDto.Comments,
            };
        }
        
        public static Reviews ToReviewsFromUpdate(this UpdateReviewRequestDto reviewsDto)
        {
            return new Reviews
            {
                Rating = reviewsDto.Rating,
                Comments = reviewsDto.Comments,
    
            };
        }
    }
}