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

        // autorul ales in dropdownlist (vine din URL: /Books?AuthorID=1)
        [BindProperty(SupportsGet = true)]
        public int? AuthorID { get; set; }

        public SelectList AuthorList { get; set; } = default!;

        public async Task OnGetAsync()
        {
            var authors = await _context.Author
                .OrderBy(a => a.LastName)
                .ToListAsync();
            AuthorList = new SelectList(authors, "ID", "FullName");

            var books = _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .AsQueryable();

            if (AuthorID != null)
            {
                books = books.Where(b => b.AuthorID == AuthorID);
            }

            Book = await books.ToListAsync();
        }
    }
}
