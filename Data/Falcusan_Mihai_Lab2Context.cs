using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Falcusan_Mihai_Lab2.Models;

namespace Falcusan_Mihai_Lab2.Data
{
    public class Falcusan_Mihai_Lab2Context : DbContext
    {
        public Falcusan_Mihai_Lab2Context (DbContextOptions<Falcusan_Mihai_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Falcusan_Mihai_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Falcusan_Mihai_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Falcusan_Mihai_Lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Falcusan_Mihai_Lab2.Models.Category> Category { get; set; } = default!;
    }
}
