using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGBiblioteca.Models
{
    public class Prestamo
    {
        [Key]
        public int Id { get; set; }


        [ForeignKey("Libro")]
        public int LibroId { get; set; }
        public virtual Libro Libro { get; set; }


        [ForeignKey("Usuario")]
        public int UsuarioId { get; set; }
        public virtual Usuario Usuario { get; set; }


        public DateTime FechaPrestamo { get; set; } = DateTime.Now;
        public DateTime? FechaDevolucion { get; set; }
        public bool Devuelto { get; set; } = false;


        public void MarcarDevuelto()
        {
            if (Devuelto) return;
            Devuelto = true;
            FechaDevolucion = DateTime.Now;
            Libro?.Devolver();
        }


        public TimeSpan? TiempoPrestado() => FechaDevolucion.HasValue ? FechaDevolucion - FechaPrestamo : (TimeSpan?)null;
    }
}
