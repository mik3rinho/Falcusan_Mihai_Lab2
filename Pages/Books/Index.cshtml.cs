using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Falcusan_Mihai_Lab2.Data;
using Falcusan_Mihai_Lab2.Models;

namespace Falcusan_Mihai_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Falcusan_Mihai_Lab2.Data.Falcusan_Mihai_Lab2Context _context;

        public IndexModel(Falcusan_Mihai_Lab2.Data.Falcusan_Mihai_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get;set; } = default!;
        public BookData BookD { get; set; } = default!;
        public int BookID { get; set; }
        public int CategoryID { get; set; }

        // autorul ales in dropdownlist (vine din URL: /?AuthorID=1)
        [BindProperty(SupportsGet = true)]
        public int? AuthorID { get; set; }

        public SelectList AuthorList { get; set; } = default!;

        public async Task OnGetAsync(int? id, int? categoryID)
        {
            var authors = await _context.Author
                .OrderBy(a => a.LastName)
                .ToListAsync();
            AuthorList = new SelectList(authors, "ID", "FullName");

            BookD = new BookData();

            var books = _context.Book
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .Include(b => b.BookCategories)
                    .ThenInclude(b => b.Category)
                .AsNoTracking()
                .AsQueryable();

            if (AuthorID != null)
            {
                books = books.Where(b => b.AuthorID == AuthorID);
            }

            BookD.Books = await books.OrderBy(b => b.Title).ToListAsync();
            Book = BookD.Books.ToList();

            // cartea selectata (linkul Select) este evidentiata in tabel
            if (id != null)
            {
                BookID = id.Value;
                Book? book = BookD.Books.Where(i => i.ID == id.Value).SingleOrDefault();
                if (book != null)
                {
                    BookD.Categories = book.BookCategories.Select(s => s.Category);
                }
            }
        }
    }
}
