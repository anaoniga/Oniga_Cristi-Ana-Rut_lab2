using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Oniga_Cristi_Ana_Rut_lab2.Models;

namespace Oniga_Cristi_Ana_Rut_lab2.Data
{
    public class Oniga_Cristi_Ana_Rut_lab2Context : DbContext
    {
        public Oniga_Cristi_Ana_Rut_lab2Context (DbContextOptions<Oniga_Cristi_Ana_Rut_lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Oniga_Cristi_Ana_Rut_lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Oniga_Cristi_Ana_Rut_lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Oniga_Cristi_Ana_Rut_lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Oniga_Cristi_Ana_Rut_lab2.Models.Category> Category { get; set; } = default!;
    }
}
