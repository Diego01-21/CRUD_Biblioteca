using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGBiblioteca.Models
{
    public class Libro
    {
        [Key]
        public int Id { get; set; }


        [Required]
        [MaxLength(200)]
        public string Titulo { get; set; }


        [ForeignKey("Autor")]
        public int AutorId { get; set; }
        public virtual Autor Autor { get; set; }


        public int? Anio { get; set; }
        public string ISBN { get; set; }
        public int CopiasDisponibles { get; set; } = 1;


        public bool EstaDisponible() => CopiasDisponibles > 0;


        public void Prestar()
        {
            if (!EstaDisponible())
                throw new InvalidOperationException("No hay copias disponibles");
            CopiasDisponibles--;
        }


        public void Devolver()
        {
            CopiasDisponibles++;
        }
    }
}
