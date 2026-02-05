using LibraryManagementSystem.Dtos;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookRepository _repo;

        public BookController(IBookRepository repo)
        {
            _repo = repo;
        }

        
        // CREATE BOOK (ADMIN)
    
        [Authorize(Roles = "Admin")]
        [HttpPost("add")]
        public async Task<IActionResult> AddBook([FromBody] BookDto dto)
        {
            var book = new Book
            {
                BookName = dto.Title,
                Author = dto.Author,
                TotalCopies = dto.TotalCopies
            };

            var created = await _repo.AddBook(book, dto.CategoryIds);

            if (created == null)
                return BadRequest("Book already exists or invalid data");

            //  Load categories from DB
            await _repo.LoadBookCategories(created);

            var response = new BookResponseDto
            {
                BookID = created.BookID,
                BookName = created.BookName,
                Author = created.Author,
                TotalCopies = created.TotalCopies,
                AvailableCopies = created.AvailableCopies,
                Categories = created.BookCategories
                    .Select(bc => bc.Category.Name)//Name means Category name
                    .ToList()
            };

            return Ok(response);
        }



        
        // UPDATE BOOK (ADMIN)
        
        [Authorize(Roles = "Admin")]
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateBookPut(int id, [FromBody] BookDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Author))
                return BadRequest("All fields are required");
        
            var book = await _repo.GetBookById(id);
            if (book == null)
                return NotFound("Book not found");
            
            // Replace fields
            book.BookName = dto.Title;
            book.Author = dto.Author;
            book.TotalCopies = dto.TotalCopies;

            var updated = await _repo.UpdateBook(book, dto.CategoryIds);
            if (updated == null)
                return BadRequest("The book is already deleted or cannot update");

            var bookWithCategories = await _repo.GetBookById(updated.BookID);

            return Ok(new BookResponseDto
            {
                BookID = bookWithCategories.BookID,
                BookName = bookWithCategories.BookName,
                Author = bookWithCategories.Author,
                TotalCopies = bookWithCategories.TotalCopies,
                AvailableCopies = bookWithCategories.AvailableCopies,
                Categories = bookWithCategories.BookCategories
                    .Select(bc => bc.Category!.Name)
                    .ToList()
            });
        }


        
        // DELETE BOOK (ADMIN)
    
        [Authorize(Roles = "Admin")]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var result = await _repo.DeleteBook(id);
            return result ? Ok("Book deleted") : NotFound("Book not found");
        }

        
        // GET BOOK BY ID
        
        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookById(int id)
        {
            var book = await _repo.GetBookById(id);
            return book == null ? NotFound() : Ok(book);
        }

       
        // GET ALL Deleted BOOKS (PAGED)
        
        [Authorize(Roles = "Admin")]
        [HttpGet("deleted")]
        public async Task<IActionResult> GetAllDeletedBooks(int pageNumber = 1,int pageSize = 5)
        {
            var (books, total) =
            await _repo.GetAllDeletedBooksPaged(pageNumber, pageSize);

            return Ok(new
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalBooks = total,
                Data = books
            });
        }


        
        // GET ACTIVE BOOKS (USERS)
        
        [Authorize]
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveBooks(
            int pageNumber = 1,
            int pageSize = 5)
        {
            var (books, total) =
                await _repo.GetActiveBooksPaged(pageNumber, pageSize);

            return Ok(new
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalBooks = total,
                Data = books
            });
        }

        
        // SEARCH BOOKS
        
       
        [HttpGet("search")]
        public async Task<IActionResult> Search(int? bookId, string? bookName, string? author)
        {
        var bookDtos = await _repo.SearchBooks(bookId, bookName, author);
        return Ok(bookDtos);
        }

        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetBooksByCategory(int categoryId)
        {
            var books = await _repo.GetBooksByCategory(categoryId);

            if (books == null || !books.Any())
                return NotFound("No books found for this category");

            var response = books.Select(book => new BookResponseDto
            {
                BookID = book.BookID,
                BookName = book.BookName,
                Author = book.Author,
                TotalCopies = book.TotalCopies,
                AvailableCopies = book.AvailableCopies,
                Categories = book.BookCategories.Select(bc => bc.Category.Name).ToList()
            }).ToList();

            return Ok(response);
        }
    }
}
