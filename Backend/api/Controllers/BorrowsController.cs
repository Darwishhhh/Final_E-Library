using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Extensions;
using api.interfaces;
using api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/borrows")]
    [ApiController]
    public class BorrowsController : ControllerBase
    {
        private readonly UserManager<Users> _userManager;
        private readonly IBooksRepository _booksRepo;
        private readonly IBorrowsRepository _borrowsRepo;
        public BorrowsController(UserManager<Users> userManager,
        IBooksRepository bookRepo, IBorrowsRepository borrowsRepo)
        {
            _userManager = userManager;
            _booksRepo = bookRepo;
            _borrowsRepo = borrowsRepo;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetUserBorrowed()
        {
            var username = User.GetUsername();

            var appUser = await _userManager.FindByNameAsync(username);

            var userBorrowed = await _borrowsRepo.GetUserBorrowed(appUser);
            return Ok(userBorrowed);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddBorrowed(string title)
        {
            var username = User.GetUsername();

            var appUser = await _userManager.FindByNameAsync(username);

            var book = await _booksRepo.GetByTitleAsync(title);

            if (book == null) return BadRequest("Book not found");

            var userBorrows = await _borrowsRepo.GetUserBorrowed(appUser);

            if (userBorrows.Any(e => e.Title.ToLower() == title.ToLower()))
                return BadRequest("Cannot borrow the same book");

            var borrowsModel = new Borrows
            {
                BookID = book.Id,
                UsersId = appUser.Id,
                BorrowedAt = DateTime.Now,
                DueDate = DateTime.Now.AddDays(14),
                ReturnDate = null

            };

            if (book.AvailableCopies > 0)
            {
                book.AvailableCopies--;
                await _borrowsRepo.CreateAsync(borrowsModel);
                if (borrowsModel == null)
                {
                    return StatusCode(500, "could not create");
                }
                else
                {
                    
                    return Created();
                }
            }
            else
            {
                return BadRequest("No more available copies");
            }

        }

        [HttpPut("return")]
        [Authorize]

        public async Task<IActionResult> ReturnBook(int bookId)
        {

            var username = User.GetUsername();
            var appUser = await _userManager.FindByNameAsync(username);
            var userId = await _userManager.GetUserIdAsync(appUser);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not found");

            var borrow = await _borrowsRepo.ReturnBookAsync(userId, bookId);

            if (borrow == null)
            {
                return NotFound("Active borrow record not found for this user and book");
            }

            return Ok(new
            {
                message = "Book returned succesfully",
                returnDate = borrow.ReturnDate
            }
            );
        }
    }
}