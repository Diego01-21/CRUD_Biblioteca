using SGBiblioteca.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGBiblioteca.Data
{
    public class AppDb : DbContext
    {
        public AppDb() : base("name=AppDb")
        {
           
            //Database.SetInitializer<AppDb>(null);
        }


        public DbSet<Autor> Autores { get; set; }
        public DbSet<Libro> Libros { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Prestamo> Prestamos { get; set; }


        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Libro>().ToTable("Libros");
            modelBuilder.Entity<Autor>().ToTable("Autores");
            modelBuilder.Entity<Usuario>().ToTable("Usuarios");
            modelBuilder.Entity<Prestamo>().ToTable("Prestamos");

        }
    }
}
