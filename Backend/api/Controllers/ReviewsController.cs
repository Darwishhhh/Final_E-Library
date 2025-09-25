using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Reviews;
using api.Extensions;
using api.interfaces;
using api.Mappers;
using api.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RouteAttribute = Microsoft.AspNetCore.Components.RouteAttribute;


namespace api.Controllers
{
    [ApiController]
    [Route("api/[reviews]")]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewsRepository _reviewsRepo;
        private readonly IBooksRepository _booksRepo;
        private readonly UserManager<Users> _userManager;
        public ReviewsController(IReviewsRepository reviewsRepo, IBooksRepository booksRepo, UserManager<Users> userManager)
        {
            _reviewsRepo = reviewsRepo;
            _booksRepo = booksRepo;
            _userManager=userManager;
        }


        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            if(!ModelState.IsValid)
            return BadRequest(ModelState);

            var reviews = await _reviewsRepo.GetAllAsync();

            var reviewsDto = reviews.Select(s => s.ToReviewsDto());

            return Ok(reviewsDto);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            if(!ModelState.IsValid)
            return BadRequest(ModelState);

            var reviews = await _reviewsRepo.GetByIdAsync(id);

            if (reviews == null)
            {
                return NotFound();
            }

            return Ok(reviews.ToReviewsDto());
        }

        [HttpPost("{bookId:int}")]
        public async Task<IActionResult> Create([FromRoute] int bookId, CreateReviewsDto reviewsDto)
        {
            if(!ModelState.IsValid)
            return BadRequest(ModelState);

            if (!await _booksRepo.bookExists(bookId))
            {
                return BadRequest("Book does not exist");
            }
            var username = User.GetUsername();

            var appUser = await _userManager.FindByNameAsync(username);

            var reviewsModel = reviewsDto.ToReviewsFromCreate();

            reviewsModel.UsersId = appUser.Id;
            reviewsModel.BookID = bookId;

            await _reviewsRepo.CreateAsync(reviewsModel);

            return CreatedAtAction(nameof(GetById), new { id = reviewsModel.ID }, reviewsModel.ToReviewsDto());
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateReviewRequestDto updateDto)
        {
            if(!ModelState.IsValid)
            return BadRequest(ModelState);

            var review = await _reviewsRepo.UpdateAsync(id, updateDto.ToReviewsFromUpdate());

            if (review == null)
            {
                return NotFound("Comment not found");
            }

            return Ok(review.ToReviewsDto());
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            if(!ModelState.IsValid)
            return BadRequest(ModelState);

            var reviewsModel = await _reviewsRepo.DeleteAsync(id);

            if (reviewsModel == null)
            {
                return NotFound("Review does not exist");
            }

            return Ok(reviewsModel);
        }

    }
}