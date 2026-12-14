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
    public class EditModel : BookCategoriesPageModel
    {
        private readonly Falcusan_Mihai_Lab2.Data.Falcusan_Mihai_Lab2Context _context;

        public EditModel(Falcusan_Mihai_Lab2.Data.Falcusan_Mihai_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Book
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .Include(b => b.BookCategories).ThenInclude(b => b.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ID == id);

            if (book == null)
            {
                return NotFound();
            }
            Book = book;

            // informatiile necesare checkbox-urilor (ce categorii are deja cartea)
            PopulateAssignedCategoryData(_context, Book);
            IncarcaListe();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id, string[] selectedCategories)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookToUpdate = await _context.Book
                .Include(i => i.Author)
                .Include(i => i.Publisher)
                .Include(i => i.BookCategories)
                    .ThenInclude(i => i.Category)
                .FirstOrDefaultAsync(s => s.ID == id);

            if (bookToUpdate == null)
            {
                return NotFound();
            }

            // actualizam doar campurile din formular (inclusiv AuthorID din Lab 2)
            if (await TryUpdateModelAsync<Book>(
                bookToUpdate,
                "Book",
                i => i.Title, i => i.AuthorID,
                i => i.Price, i => i.PublishingDate, i => i.PublisherID))
            {
                UpdateBookCategories(_context, selectedCategories, bookToUpdate);
                await _context.SaveChangesAsync();
                return RedirectToPage("./Index");
            }

            // daca datele nu sunt valide, reafisam pagina cu categoriile alese
            UpdateBookCategories(_context, selectedCategories, bookToUpdate);
            PopulateAssignedCategoryData(_context, bookToUpdate);
            IncarcaListe();
            return Page();
        }

        // umple dictionarul ViewData cu listele pentru dropdown-uri (edituri si autori)
        private void IncarcaListe()
        {
            ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID", "PublisherName");
            ViewData["AuthorID"] = new SelectList(_context.Set<Author>().OrderBy(a => a.LastName).ToList(), "ID", "FullName");
        }
    }
}
