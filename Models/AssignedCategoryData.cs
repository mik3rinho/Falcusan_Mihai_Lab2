namespace Falcusan_Mihai_Lab2.Models
{
    // o categorie afisata ca checkbox: Assigned = true daca este bifata pentru cartea curenta
    public class AssignedCategoryData
    {
        public int CategoryID { get; set; }
        public string Name { get; set; }
        public bool Assigned { get; set; }
    }
}
