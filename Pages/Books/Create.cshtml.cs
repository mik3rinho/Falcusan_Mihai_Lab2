using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Falcusan_Mihai_Lab2.Data;
using Falcusan_Mihai_Lab2.Models;

namespace Falcusan_Mihai_Lab2.Pages.Books
{
    public class CreateModel : BookCategoriesPageModel
    {
        private readonly Falcusan_Mihai_Lab2.Data.Falcusan_Mihai_Lab2Context _context;

        public CreateModel(Falcusan_Mihai_Lab2.Data.Falcusan_Mihai_Lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            IncarcaListe();

            // o carte noua nu are inca nicio categorie => toate checkbox-urile nebifate
            var book = new Book();
            book.BookCategories = new List<BookCategory>();
            PopulateAssignedCategoryData(_context, book);

            return Page();
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync(string[] selectedCategories)
        {
            // construim lista de categorii din checkbox-urile bifate
            var newBook = new Book();
            newBook.BookCategories = new List<BookCategory>();
            if (selectedCategories != null)
            {
                foreach (var cat in selectedCategories)
                {
                    var catToAdd = new BookCategory
                    {
                        CategoryID = int.Parse(cat)
                    };
                    newBook.BookCategories.Add(catToAdd);
                }
            }

            if (!ModelState.IsValid)
            {
                IncarcaListe();
                PopulateAssignedCategoryData(_context, newBook);
                return Page();
            }

            Book.BookCategories = newBook.BookCategories;
            _context.Book.Add(Book);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        // umple dictionarul ViewData cu listele pentru dropdown-uri (edituri si autori)
        private void IncarcaListe()
        {
            ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID", "PublisherName");
            ViewData["AuthorID"] = new SelectList(_context.Set<Author>().OrderBy(a => a.LastName).ToList(), "ID", "FullName");
        }
    }
}
