using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Dtos;

namespace LibraryManagementSystem.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDbContext _context;

        public BookRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> BookExists(string bookName, string author)
        {
            return await _context.Books.AnyAsync(b =>
                b.BookName == bookName &&
                b.Author == author &&
                !b.IsDeleted);
        }

public async Task LoadBookCategories(Book book)
{
    var fullBook = await _context.Books
        .Include(b => b.BookCategories)
            .ThenInclude(bc => bc.Category)
        .FirstOrDefaultAsync(b => b.BookID == book.BookID);

    if (fullBook != null)
        book.BookCategories = fullBook.BookCategories;
}

        //  CREATE BOOK
        public async Task<Book?> AddBook(Book book, List<int> categoryIds)
        {
            if (book.TotalCopies <= 0) return null;

            if (await BookExists(book.BookName, book.Author))
                return null;

            book.AvailableCopies = book.TotalCopies;

            foreach (var catId in categoryIds.Distinct())
            {
                book.BookCategories.Add(new BookCategory
                {
                    CategoryId = catId
                });
            }

            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return book;
        }

        //  UPDATE BOOK
        // public async Task<Book?> UpdateBook(Book book, List<int> categoryIds)
        // {
        //     var existing = await _context.Books
        //         .Include(b => b.BookCategories)
        //         .FirstOrDefaultAsync(b => b.BookID == book.BookID);

        //     if (existing == null) return null;
        //     if (existing.IsDeleted) return null;

        //     existing.BookName = book.BookName;
        //     existing.Author = book.Author;
        //     existing.TotalCopies = book.TotalCopies;
        //     existing.AvailableCopies = book.AvailableCopies;

        //     existing.BookCategories.Clear();

        //     foreach (var catId in categoryIds.Distinct())
        //     {
        //         existing.BookCategories.Add(new BookCategory
        //         {
        //             BookId = existing.BookID,
        //             CategoryId = catId
        //         });
        //     }

        //     await _context.SaveChangesAsync();
        //     return existing;
        // }
     public async Task<Book?> UpdateBook(Book book, List<int> categoryIds)
{
    var existing = await _context.Books
        .Include(b => b.BookCategories)
        .FirstOrDefaultAsync(b => b.BookID == book.BookID);

    if (existing == null || existing.IsDeleted)
        return null;

   
    int issuedCount = await _context.BookIssues
        .CountAsync(bi =>
            bi.BookId == existing.BookID &&
            bi.ReturnStatus == "Not Returned");

    //  Prevent invalid update
    if (book.TotalCopies < issuedCount)
        throw new Exception("Total copies cannot be less than issued books");

    existing.BookName = book.BookName;
    existing.Author = book.Author;
    existing.TotalCopies = book.TotalCopies;

    // Correct calculation
    existing.AvailableCopies = book.TotalCopies - issuedCount;

    // Categories update
    existing.BookCategories.Clear();
    foreach (var catId in categoryIds.Distinct())
    {
        existing.BookCategories.Add(new BookCategory
        {
            BookId = existing.BookID,
            CategoryId = catId
        });
    }

    await _context.SaveChangesAsync();
    return existing;
}


        public async Task<bool> DeleteBook(int id)
        {
            var book = await GetBookById(id);
            if (book == null) 
                return false;

            book.IsDeleted = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Book?> GetBookById(int id)
        {
            return await _context.Books
                .Include(b => b.BookCategories)
                .ThenInclude(bc => bc.Category)
                .FirstOrDefaultAsync(b => b.BookID == id);
        }

        // public async Task<Book?> ByIdGetBookSimple(int bookId)
        // {
        //     return await _context.Books
        //         .FirstOrDefaultAsync(b => b.BookID == bookId && !b.IsDeleted);
        // }

       

   public async Task<(List<BookResponseDto>, int)> GetAllDeletedBooksPaged(
    int pageNumber,
    int pageSize)
    {
        var query = _context.Books
            .Include(b => b.BookCategories)
            .ThenInclude(bc => bc.Category)
            .Where(b => b.IsDeleted);

    var total = await query.CountAsync();

    var books = await query
        .OrderBy(b => b.BookID)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .Select(b => new BookResponseDto
        {
            BookID = b.BookID,
            BookName = b.BookName,
            Author = b.Author,
            TotalCopies = b.TotalCopies,
            AvailableCopies = b.AvailableCopies,
            Categories = b.BookCategories
                .Select(bc => bc.Category.Name)
                .ToList()
        })
        .ToListAsync();

    return (books, total);
}





        public async Task<(List<BookResponseDto>, int)> GetActiveBooksPaged(
    int pageNumber,
    int pageSize)
{
    var query = _context.Books
        .Include(b => b.BookCategories)
            .ThenInclude(bc => bc.Category)
        .Where(b => !b.IsDeleted && b.AvailableCopies > 0);

    var total = await query.CountAsync();

    var books = await query
        .OrderBy(b => b.BookID)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .Select(b => new BookResponseDto
        {
            BookID = b.BookID,
            BookName = b.BookName,
            Author = b.Author,
            TotalCopies = b.TotalCopies,
            AvailableCopies = b.AvailableCopies,
            Categories = b.BookCategories
                .Select(bc => bc.Category.Name)
                .ToList()
        })
        .ToListAsync();

    return (books, total);
}




 public async Task<List<BookResponseDto>> SearchBooks(int? bookId, string? bookName, string? author)
{
    var query = _context.Books
        .Include(b => b.BookCategories)
        .ThenInclude(bc => bc.Category)
        .Where(b => !b.IsDeleted)
        .AsQueryable();

    if (bookId.HasValue)
        query = query.Where(b => b.BookID == bookId.Value);

    if (!string.IsNullOrEmpty(bookName))
        query = query.Where(b => b.BookName.Contains(bookName));

    if (!string.IsNullOrEmpty(author))
        query = query.Where(b => b.Author.Contains(author));

    var books = await query.ToListAsync();

    // Map EF entities to DTO
    var bookDtos = books.Select(b => new BookResponseDto
    {
        BookID = b.BookID,
        BookName = b.BookName,
        Author = b.Author,
        TotalCopies = b.TotalCopies,
        AvailableCopies = b.AvailableCopies,
        Categories = b.BookCategories?.Select(bc => bc.Category.Name).ToList() ?? new List<string>()
    }).ToList();

    return bookDtos;
}


public async Task<List<Book>> GetBooksByCategory(int categoryId)
{
    return await _context.Books
        .Where(b => b.BookCategories.Any(bc => bc.CategoryId == categoryId))
        .Include(b => b.BookCategories)
            .ThenInclude(bc => bc.Category)
        .ToListAsync();
}


    }
}
