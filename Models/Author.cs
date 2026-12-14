using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Falcusan_Mihai_Lab2.Models
{
    public class Author
    {
        public int ID { get; set; }

        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        // numele complet, folosit in dropdown si in listele de carti (nu se salveaza in baza de date)
        [NotMapped]
        [Display(Name = "Full Name")]
        public string FullName => FirstName + " " + LastName;

        [ScaffoldColumn(false)]
        public ICollection<Book>? Books { get; set; } //navigation property
    }
}
