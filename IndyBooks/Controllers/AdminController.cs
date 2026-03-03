using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IndyBooks.Models;
using IndyBooks.Services;
using IndyBooks.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace IndyBooks.Controllers
{
    public class AdminController : Controller
    {
        private Services.Repository _repo;
        private IndyBooksDataContext _db;
        public AdminController(Services.Repository repo, IndyBooksDataContext db) {
             _repo = repo; 
             _db = db;
        }
    
        [HttpGet]
        public IActionResult Search()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Search(SearchVM searchVM)
        {
            IQueryable<Book> foundBooks = _db.Books;

            if (!string.IsNullOrWhiteSpace(searchVM.Title))
            {
                foundBooks = foundBooks.Where(b => b.Title.Contains(searchVM.Title));
            }

            if (!string.IsNullOrWhiteSpace(searchVM.Author))
            {
                foundBooks = foundBooks.Where(b => b.Author.Name.EndsWith(searchVM.Author));
            }

            if (searchVM.MinPrice > 0)
            {
                foundBooks = foundBooks.Where(b => b.Price > searchVM.MinPrice);
            }

            if (searchVM.MaxPrice > 0)
            {
                foundBooks = foundBooks.Where(b => b.Price < searchVM.MaxPrice);
            }

            IEnumerable<Book> books = searchVM.HalfPriceSale
                ? foundBooks
                    .Where(b => b.Price > _repo.SaleLimit)
                    .Select(b => new Book
                    {
                        Id = b.Id,
                        Title = b.Title,
                        Author = b.Author,
                        Year = b.Year,
                        Price = b.Price * _repo.Sale
                    })
                    .ToList()
                : foundBooks.ToList();

            var searchResults = new SearchResultsVM
            {
                Books = books,
                isSale = searchVM.HalfPriceSale
            };

            return View("SearchResults", searchResults);
        }

        //TODO: Add the CreateBook GET method (done)
        [HttpGet]
        public IActionResult CreateBook()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateBook(CreateBookVM bookVM)
        {
            //TODO: Add Model Validation (Done)
            if(!ModelState.IsValid)
            {
                return View(bookVM);
            }

            //TODO: Once you've added the Writers DbSet, create a Writer object using the view Model info (done)
                var newWriter = new Writer {
                    Name = bookVM.Author
                };


            //TODO: Once you've added the Writers DbSet, modify the Book using your newly created author. (done)
            var newBook = new Book {
                Title = bookVM.Title,
                Author = newWriter,
                Price = bookVM.Price,
                SKU = bookVM.SKU
            };


            //TODO: Once you've added the Writers DbSet, add author to the dataset (done)
            _db.Writers.Add(newWriter);
            _db.Books.Add(newBook);
            _db.SaveChanges();

            return RedirectToAction("Search");
        }
    }
}
