using Falcusan_Mihai_Lab2.Models;

namespace Falcusan_Mihai_Lab2.ViewModels
{
    // viewmodel pentru pagina Publishers/Index: lista de edituri + cartile editurii selectate
    public class PublisherIndexData
    {
        public IEnumerable<Publisher> Publishers { get; set; }
        public IEnumerable<Book> Books { get; set; }
    }
}
