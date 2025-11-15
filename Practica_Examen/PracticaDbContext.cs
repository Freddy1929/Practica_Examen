using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_Examen
{
    // 1. Esta clase hereda de DbContext
    public class PracticaDbContext : DbContext
    {
        // 2. Le decimos a EF Core que nuestra tabla "Personas" 
        //    se representa con nuestra clase "Persona"
        public DbSet<Persona> Personas { get; set; }

        // 3. AQUÍ es donde va tu línea de conexión
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Usamos tu cadena de conexión exacta
            optionsBuilder.UseSqlServer("Server=DESKTOP-D65VBMG;Database=Practica_Examen _BD;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}