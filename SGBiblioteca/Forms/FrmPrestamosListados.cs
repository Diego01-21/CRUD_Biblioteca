using SGBiblioteca.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;

namespace SGBiblioteca.Forms
{
   
        public partial class FrmPrestamosListados : Form
        {
            public FrmPrestamosListados()
            {
                InitializeComponent();
            }

            private void FrmPrestamosListado_Load(object sender, EventArgs e)
            {
                CargarPrestamos();
            }

            private void CargarPrestamos()
            {
                using (var db = new AppDb())
                {
                    var lista = db.Prestamos

                                  .Include(p => p.Libro)
                                  .Include(p => p.Usuario)
                                  .Select(p => new
                                  {
                                      p.Id,
                                      Libro = p.Libro.Titulo,
                                      Usuario = p.Usuario.NombreCompleto,
                                      //+ " " + p.Usuario.Apellido,
                                      p.FechaPrestamo,
                                      p.FechaDevolucion
                                  })
                                  .ToList();

                    dgvPrestamos.DataSource = lista;
                }
            }

            private void btnNuevo_Click(object sender, EventArgs e)
            {
                var frm = new FrmPrestamoEdicion();
                if (frm.ShowDialog() == DialogResult.OK)
                    CargarPrestamos();
            }

            private void btnEditar_Click(object sender, EventArgs e)
            {
                if (dgvPrestamos.CurrentRow != null)
                {
                    int id = (int)dgvPrestamos.CurrentRow.Cells["Id"].Value;
                    var frm = new FrmPrestamoEdicion(id);
                    if (frm.ShowDialog() == DialogResult.OK)
                        CargarPrestamos();
                }
            }

            private void btnEliminar_Click(object sender, EventArgs e)
            {
                if (dgvPrestamos.CurrentRow != null)
                {
                    int id = (int)dgvPrestamos.CurrentRow.Cells["Id"].Value;
                    var confirmar = MessageBox.Show("Esta seguro de eliminar este prestamo ",
                                                    "Confirmar",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Warning);
                    if (confirmar == DialogResult.Yes)
                    {
                        using (var db = new AppDb())
                        {
                            var prestamo = db.Prestamos.Find(id);
                            if (prestamo != null)
                            {
                                db.Prestamos.Remove(prestamo);
                                db.SaveChanges();
                            }
                        }
                        CargarPrestamos();
                    }
                }
            }
        }
        
    
}
