using Falcusan_Mihai_Lab2.Models;

namespace Falcusan_Mihai_Lab2.ViewModels
{
    // viewmodel pentru pagina Categories/Index: lista de categorii + cartile categoriei selectate
    public class CategoryIndexData
    {
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<Book> Books { get; set; }
    }
}
