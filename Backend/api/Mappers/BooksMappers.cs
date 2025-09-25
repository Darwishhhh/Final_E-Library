using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Books;
using api.Models;

namespace api.Mappers
{
    public static class BooksMappers
    {
        public static BooksDto ToBooksDto(this Books bookModel)
        {
            return new BooksDto
            {
                Id = bookModel.Id,
                Title = bookModel.Title,
                Genre = bookModel.Genre,
                Author = bookModel.Author,
                description = bookModel.description,
                TotalCopies = bookModel.TotalCopies,
                AvailableCopies = bookModel.AvailableCopies,
                Review = bookModel.Review.Select(c=> c.ToReviewsDto()).ToList()
            };
        }

        public static Books ToBookFromCreateDto(this CreateBookRequestDto bookDto)
        {
            return new Books
            {
                Title = bookDto.Title,
                Genre = bookDto.Genre,
                Author = bookDto.Author,
                description = bookDto.description,
                TotalCopies = bookDto.TotalCopies,
                AvailableCopies = bookDto.AvailableCopies

            };
        }
    }
}