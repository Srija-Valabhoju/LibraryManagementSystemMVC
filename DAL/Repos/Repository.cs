using DAL.Interfaces;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    public class Repository : IRepository
    {
        public readonly BookDbContext _bookdb;

        public Repository(BookDbContext bookdb) 
        {
            _bookdb = bookdb;        
        }

        public async Task<bool> AddBook(BookDetails book)
        {
            if (book == null)
            {
                return false;
            }
            else
            {
                await _bookdb.AddAsync(book);
                await _bookdb.SaveChangesAsync();
                return true;
            }
        }

        public async Task<List<BookDetails>> ViewAllBooks()
        {
            return await _bookdb.BookDetails.ToListAsync();
        }

        public async Task<BookDetails?> GetBookDetailsById(int BookId)
        {
            return await _bookdb.BookDetails.FindAsync(BookId);
        }

        public async Task<bool> RemoveBook(int BookId)
        {
            var res = await _bookdb.BookDetails.FindAsync(BookId);
            if (res != null)
            {
                _bookdb.BookDetails.Remove(res);
                await _bookdb.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
