using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.Books;
using api.Mappers;
using api.Models;
using api.Dtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;
using api.interfaces;
using api.Repository;
using api.Helpers;
using Microsoft.AspNetCore.Authorization;

namespace api.Controllers
{
    [Route("api/books")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly ApplicationDBBContext _context;
        private readonly IBooksRepository _booksRepo;
        public BooksController(ApplicationDBBContext context, IBooksRepository booksRepo)
        {
            _context = context;
            _booksRepo = booksRepo;
        }

        [HttpGet("all")]
        [Authorize]
        public async Task<IActionResult> GetAll([FromQuery]QueryObject query)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var books = await _booksRepo.GetAllAsync(query);
            var bookDto = books.Select(b => b.ToBooksDto()).ToList();
            return Ok(bookDto);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            if(!ModelState.IsValid)
            return BadRequest(ModelState);

            var book = await _booksRepo.GetByIdAsync(id);

            if (book == null)
                return NotFound();

            return Ok(book.ToBooksDto()); 
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBookRequestDto bookDto)
        {
            if(!ModelState.IsValid)
            return BadRequest(ModelState);

            var bookmodel = bookDto.ToBookFromCreateDto();
            await _booksRepo.CreateAsync(bookmodel);
            return CreatedAtAction(nameof(GetById), new { id = bookmodel.Id }, bookmodel.ToBooksDto());
        }

        [HttpPut]
        [Route("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateBooksRequestDto updateDto)
        {
            if(!ModelState.IsValid)
            return BadRequest(ModelState);

            var bookModel = await _booksRepo.UpdateAsync(id, updateDto);

            if (bookModel == null)
            {
                return NotFound();
            }

            return Ok(bookModel.ToBooksDto());
        }

        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            if(!ModelState.IsValid)
            return BadRequest(ModelState);

            var bookModel = await _booksRepo.DeleteAsync(id);

            if (bookModel == null)
            {
                return NotFound();
            }

            return NoContent();
        }
    }

}