using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Falcusan_Mihai_Lab2.Data;
using Falcusan_Mihai_Lab2.Models;
using Falcusan_Mihai_Lab2.ViewModels;

namespace Falcusan_Mihai_Lab2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Falcusan_Mihai_Lab2.Data.Falcusan_Mihai_Lab2Context _context;

        public IndexModel(Falcusan_Mihai_Lab2.Data.Falcusan_Mihai_Lab2Context context)
        {
            _context = context;
        }

        public IList<Category> Category { get;set; } = default!;

        public CategoryIndexData CategoryData { get; set; } = default!;
        public int CategoryID { get; set; }

        public async Task OnGetAsync(int? id)
        {
            CategoryData = new CategoryIndexData();
            // pentru fiecare categorie incarcam legaturile BookCategory, cartile si autorii lor
            CategoryData.Categories = await _context.Category
                .Include(c => c.BookCategories)
                    .ThenInclude(bc => bc.Book)
                        .ThenInclude(b => b.Author)
                .OrderBy(c => c.CategoryName)
                .AsNoTracking()
                .ToListAsync();

            // categoria selectata (linkul Select): cartile ei se obtin prin tabela BookCategory
            if (id != null)
            {
                CategoryID = id.Value;
                Category? category = CategoryData.Categories
                    .Where(c => c.ID == id.Value).SingleOrDefault();
                if (category != null)
                {
                    CategoryData.Books = category.BookCategories
                        .Select(bc => bc.Book)
                        .OrderBy(b => b.Title);
                }
            }
        }
    }
}
