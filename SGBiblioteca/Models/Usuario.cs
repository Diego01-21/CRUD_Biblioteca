using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGBiblioteca.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }


        [Required]
        [MaxLength(150)]
        public string NombreCompleto { get; set; }


        [MaxLength(150)]
        public string Email { get; set; }


        [MaxLength(50)]
        public string Telefono { get; set; }


        public DateTime FechaRegistro { get; set; } = DateTime.Now;


        public virtual ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();


        public bool PuedePedirPrestamo() => true;
    }
}
