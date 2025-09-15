using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGBiblioteca.Models
{
    public class Autor
    {
        [Key]
        public int Id { get; set; }


        [Required]
        [MaxLength(150)]
        public string Nombre { get; set; }


        public string Biografia { get; set; }


        public virtual ICollection<Libro> Libros { get; set; } = new List<Libro>();


        public void AgregarLibro(Libro libro)
        {
            libro.Autor = this;
            Libros.Add(libro);
        }
    }
}
