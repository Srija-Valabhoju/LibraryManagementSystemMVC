using DAL.Interfaces;
using DAL.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LibraryManagementSystemMVC.Controllers
{
    public class BooksController : Controller
    {
        public readonly IRepository _rep;

        public BooksController(IRepository rep)
        {
            _rep = rep; 
        }
        [HttpGet]
        public IActionResult AddBook()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddBook(BookDetails book)
        {
            if (book == null)
            {
                return BadRequest();
            }
            else
            {
                await _rep.AddBook(book);
                return RedirectToAction("ViewAllBooks");
            }
            return View();
        }
        public async Task<IActionResult> ViewAllBooks()
        {
            var books = await _rep.ViewAllBooks();
            return View(books);
        }
        [HttpGet]
        public async Task<IActionResult> RemoveBook(int BookId)
        {
            return View(await _rep.GetBookDetailsById(BookId));
        }
        [HttpPost]
        public async Task<IActionResult> RemoveBook(BookDetails obj)
        {
            if (obj == null)
            {
                return BadRequest();
            }
             await _rep.RemoveBook(obj.BookId);
             return RedirectToAction("ViewAllBooks");
        }
    }
}
