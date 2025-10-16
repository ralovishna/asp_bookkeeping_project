using BookStack.Data;
using BookStack.Dto;
using BookStack.Models;
using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace BookStack.Controllers
{
    // ... existing code ...

    public class BooksController : Controller
    {
        private readonly BookDbContext _db;
        private readonly IWebHostEnvironment _env; 

        public BooksController(BookDbContext db, IWebHostEnvironment enviroment) // Change parameter type
        {
            _db = db;
            _env = enviroment;
        }

        public IActionResult Index(int page=1)
        {
            int pageSize = 12;
            var books = _db.Books.
                            OrderByDescending(b=>b.Id)
                            .Skip((page-1)*pageSize)
                            .Take(pageSize)
                            .ToList();

            int ToatalBooks = _db.Books.Count();
            int TotalPages = (int)Math.Ceiling((double)ToatalBooks / pageSize);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = TotalPages;
            return View(books);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(BookDto book)
        {
            if (book.BookImage == null)
            {
                ModelState.AddModelError("BookImage", "Image is required");
            }

            if (!ModelState.IsValid)
            {
                return View(book);
            }

            string newFileName = DateTime.Now.ToString("yyyyMMddhhmmssfff");
            newFileName += Path.GetExtension(book.BookImage!.FileName);

            string imageFullPath = _env.WebRootPath + "/Books/" + newFileName;
            using (var stream = System.IO.File.Create(imageFullPath))
            {
                book.BookImage.CopyTo(stream);
            }

            Book b = new Book()
            {
                BookName = book.BookName,
                BookImageName = newFileName,
                Price = book.Price,
                Author = book.Author,
                Genre=book.Genre,
                CreatedAt = DateTime.Now

            };

            _db.Books.Add(b);
            _db.SaveChanges();
            return RedirectToAction("Index", "Books");
        }


        public IActionResult Edit(int id)
        {
            var book = _db.Books.Find(id);

            if (book == null)
            {
                return RedirectToAction("Index","Books");
            }


            var bookDto = new BookDto()
            {
                BookName = book.BookName,
                Author = book.Author,
                Price = book.Price,
                Genre=book.Genre,
               
            };

            ViewData["Id"] = book.Id;
            ViewData["BookImageName"] = book.BookImageName;
            ViewData["CreatedAt"] = book.CreatedAt.ToString("dd MMM yyyy");

            return View(bookDto);
        }

        [HttpPost]
        public IActionResult Edit(int id,BookDto bookDto)
        {
            var book = _db.Books.Find(id);
            if(book==null)
            {
                return RedirectToAction("Index","Books");
            }

            if(!ModelState.IsValid)
            {
                ViewData["Id"] = book.Id;
                ViewData["BookImageName"] = book.BookImageName;
                ViewData["CreatedAt"] = book.CreatedAt.ToString("dd MMM yyyy");
                return View(bookDto);
            }

            string newImageFileName = book.BookImageName;
            if(bookDto.BookImage!=null)
            {
                newImageFileName = DateTime.Now.ToString("yyyyMMddhhmmssfff");
                newImageFileName += Path.GetExtension(bookDto.BookImage.FileName);

                string ImageFullPath = _env.WebRootPath + "/Books/" + newImageFileName;
                using(var stream = System.IO.File.Create(ImageFullPath))
                {
                    bookDto.BookImage.CopyTo(stream);
                }

                string OldImagePath = _env.WebRootPath + "/Books/" + book.BookImageName;
                System.IO.File.Delete(OldImagePath);
            }

            book.BookImageName = newImageFileName;
            book.Author = bookDto.Author;
            book.Price = bookDto.Price;
            book.Genre = bookDto.Genre;
            book.BookName = bookDto.BookName;

            _db.SaveChanges();
            return RedirectToAction("Index", "Books");
        }

        public IActionResult Delete(int id)
        {
            var book = _db.Books.Find(id);
            if (book != null)
            {
                string imagePath = _env.WebRootPath + "/Books/" + book.BookImageName;
                System.IO.File.Delete(imagePath);

                _db.Books.Remove(book);
                _db.SaveChanges(true);
                return RedirectToAction("Index", "Books");

            }
            return RedirectToAction("Index", "Books");
        }
    }
}
