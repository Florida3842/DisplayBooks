using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text;
using WebApplication17.Models;
using WebApplication17.Services;
using WebApplication17.ViewModels;

namespace WebApplication17.Controllers
{
    public class BookController : Controller
    {
        private readonly BookService _bookService;

        public BookController(BookService bookService)
        {
            _bookService = bookService;
        }

        public IActionResult Index()
        {
            var books = _bookService.GetAllBooks();
            return View(books);
        }

        public IActionResult Add() 
        { 
            return View();
        }

        [HttpPost]
        public IActionResult Add(BookViewModel model) 
        {
            if(ModelState.IsValid)
            {
                var book = new Book
                {
                    Title = model.Title,
                    Author = model.Author,
                    Genre = model.Genre,
                    Year = model.Year,
                    Description = model.Description,
                };

                _bookService.AddBook(book);
                return RedirectToAction(nameof(Index));
            }
            else
            {
                var st = new StringBuilder();
                foreach(var value in ModelState.Values)
                {
                    foreach(var error in value.Errors)
                    {
                        st.Append(error.ErrorMessage + "<br />");
                    }
                }
                model.Error = st.ToString();
            }
            return View(model);
        }
    }
}
