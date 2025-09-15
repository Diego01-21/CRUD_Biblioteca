using SGBiblioteca.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace SGBiblioteca.Models
{
    public static class OperacionesBiblioteca
    {
        public static void PrestarLibro(int libroId, int usuarioId)
        {
            using (var db = new AppDb())
            using (var trans = db.Database.BeginTransaction())
            {
                var libro = db.Libros.Find(libroId);
                var usuario = db.Usuarios.Find(usuarioId);
                if (libro == null) throw new Exception("Libro no encontrado.");
                if (usuario == null) throw new Exception("Usuario no encontrado.");
                if (!libro.EstaDisponible()) throw new InvalidOperationException("No hay copias disponibles.");
                if (!usuario.PuedePedirPrestamo()) throw new InvalidOperationException("El usuario no puede pedir prestamo.");


                var prestamo = new Prestamo
                {
                    Libro = libro,
                    Usuario = usuario,
                    FechaPrestamo = DateTime.Now,
                    Devuelto = false
                };


                libro.Prestar();
                db.Prestamos.Add(prestamo);
                db.SaveChanges();
                trans.Commit();
            }
        }


        public static void DevolverPrestamo(int prestamoId)
        {
            using (var db = new AppDb())
            using (var trans = db.Database.BeginTransaction())
            {
                var prestamo = db.Prestamos.Include(p => p.Libro).FirstOrDefault(p => p.Id == prestamoId);
                if (prestamo == null) throw new Exception("Prestamo no encontrado.");
                if (prestamo.Devuelto) throw new Exception("Prestamo ya devuelto.");


                prestamo.MarcarDevuelto();
                db.SaveChanges();
                trans.Commit();
            }
        }
    }
}
