namespace Falcusan_Mihai_Lab2.Models
{
    // tabela de legatura many-to-many intre Book si Category
    public class BookCategory
    {
        public int ID { get; set; }

        public int BookID { get; set; }
        public Book Book { get; set; }

        public int CategoryID { get; set; }
        public Category Category { get; set; }
    }
}
