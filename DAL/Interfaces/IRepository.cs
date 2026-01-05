using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IRepository
    {
        Task<bool> AddBook(BookDetails book);
        Task<List<BookDetails>> ViewAllBooks();
        Task<BookDetails?> GetBookDetailsById(int BookId);
        Task<bool> RemoveBook(int BookId);
    }
}
