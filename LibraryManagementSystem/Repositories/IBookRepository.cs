// using LibraryManagementSystem.Models;

// namespace LibraryManagementSystem.Repositories
// {
//     public interface IBookRepository
//     {
//         Task<Book> CreateBook(Book book);
//         Task<Book?> GetBookById(int id);
//         Task<Book?> UpdateBook(Book book);
//         Task DeleteBook(int id);
//         Task<List<Book>> GetBooksPaged(int pageNumber, int pageSize);
//         Task<List<Book>> GetActiveBooksPaged(int pageNumber, int pageSize);
//         Task<List<Book>> SearchBooks(string searchTerm);
//         Task IssueBook(int bookId, int userId);
//         Task ReturnBook(int issueId);
//     }
// }
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Repositories
{
    public interface IBookRepository
    {
        Task<Book?> AddBook(Book book);
        Task<Book?> UpdateBook(Book book);
        Task<bool> DeleteBook(int id);

        Task<Book?> GetBookById(int id);
        Task<Book?> GetBookByIdSimple(int bookId);
        Task<List<Book>> SearchBooks(int? bookId, string? bookName, string? author);


        Task<(List<Book>, int)> GetAllBooksPaged(int pageNumber, int pageSize);
        Task<(List<Book>, int)> GetActiveBooksPaged(int pageNumber, int pageSize);

        Task<bool> BookExists(string bookName, string author);


        
    }
}
