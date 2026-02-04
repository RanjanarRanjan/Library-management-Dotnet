using LibraryManagementSystem.Models;
using LibraryManagementSystem.Dtos;

namespace LibraryManagementSystem.Repositories
{
    public interface IBookRepository
    {
        Task<Book?> AddBook(Book book, List<int> categoryIds);
        Task LoadBookCategories(Book book);
        Task<Book?> UpdateBook(Book book, List<int> categoryIds);
        Task<bool> DeleteBook(int id);

        Task<Book?> GetBookById(int id);
        // Task<Book?> GetBookByIdSimple(int bookId);
        Task<List<Book>> GetBooksByCategory(int categoryId);
        Task<List<BookResponseDto>> SearchBooks(int? bookId, string? bookName, string? author);

        Task<(List<BookResponseDto>, int)> GetAllDeletedBooksPaged(int pageNumber,int pageSize);
       Task<(List<BookResponseDto>, int)> GetActiveBooksPaged(int pageNumber,int pageSize);

        Task<bool> BookExists(string bookName, string author);
    }
}
