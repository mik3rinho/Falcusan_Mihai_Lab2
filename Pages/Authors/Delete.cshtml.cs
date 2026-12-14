using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Falcusan_Mihai_Lab2.Data;
using Falcusan_Mihai_Lab2.Models;

namespace Falcusan_Mihai_Lab2.Pages.Authors
{
    public class DeleteModel : PageModel
    {
        private readonly Falcusan_Mihai_Lab2.Data.Falcusan_Mihai_Lab2Context _context;

        public DeleteModel(Falcusan_Mihai_Lab2.Data.Falcusan_Mihai_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Author Author { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var author = await _context.Author.FirstOrDefaultAsync(m => m.ID == id);

            if (author is not null)
            {
                Author = author;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // incarcam si cartile, ca EF sa le seteze cheia straina pe null inainte de stergere
            var author = await _context.Author
                .Include(x => x.Books)
                .FirstOrDefaultAsync(x => x.ID == id);
            if (author != null)
            {
                Author = author;
                _context.Author.Remove(Author);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
