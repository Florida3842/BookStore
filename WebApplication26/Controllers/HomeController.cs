using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using WebApplication26.Data;
using WebApplication26.Models;
using WebApplication26.ViewModels;

namespace WebApplication26.Controllers
{
    public class HomeController : Controller
    {

        private readonly ApplicationContext _context;

        public HomeController(ApplicationContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _context.Books.Include(b => b.Comments).ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var book = await _context.Books
                .Include(b => b.Comments)
                .FirstOrDefaultAsync(b => b.Id == id);
            
            if(book == null)
            {
                return NotFound();
            }

            return View(new DetailsViewModel
            {
                Book = book,
                Comments = book.Comments
            });
        }
        [HttpPost]
        public async Task<IActionResult> AddComment(DetailsViewModel model)
        {
            if(ModelState.IsValid)
            {
                var comment = new Comment
                {
                    BookId = model.BookId,
                    Content = model.Comment
                };

                _context.Comments.Add(comment);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Details), new { id = model.BookId });
            }

            var book = await _context.Books
                .Include(b => b.Comments)
                .FirstOrDefaultAsync(b =>b.Id == model.BookId);
            DetailsViewModel detailsViewModel = new DetailsViewModel
            {
                Book = book,
                Comments = model.Comments,
                Comment = model.Comment
            };

            return View(nameof(Details), detailsViewModel);
        }

    }
}
