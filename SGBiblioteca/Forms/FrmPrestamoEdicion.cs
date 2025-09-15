using SGBiblioteca.Data;
using SGBiblioteca.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SGBiblioteca.Forms
{

    public partial class FrmPrestamoEdicion : Form
    {
        private int? prestamoId;

        public FrmPrestamoEdicion(int? id = null)
        {
            InitializeComponent();
            prestamoId = id;
        }

        private void FrmPrestamoEdicion_Load(object sender, EventArgs e)
        {
            CargarCombos();

            if (prestamoId.HasValue)
            {
                using (var db = new AppDb())
                {
                    var prestamo = db.Prestamos.Find(prestamoId.Value);
                    if (prestamo != null)
                    {
                        cbLibro.SelectedValue = prestamo.LibroId;
                        cbUsuario.SelectedValue = prestamo.UsuarioId;
                        dtpFechaPrestamo.Value = prestamo.FechaPrestamo;
                        dtpFechaDevolucion.Value = prestamo.FechaDevolucion ?? DateTime.Now;
                    }
                }
            }
        }

        private void CargarCombos()
        {
            using (var db = new AppDb())
            {
                cbLibro.DataSource = db.Libros.ToList();
                cbLibro.DisplayMember = "Titulo";
                cbLibro.ValueMember = "Id";

                cbUsuario.DataSource = db.Usuarios
                                         .Select(u => new
                                         {
                                             u.Id,
                                             NombreCompleto = u.NombreCompleto 
                                             //+ " " + u.Apellido
                                         })
                                         .ToList();
                cbUsuario.DisplayMember = "NombreCompleto";
                cbUsuario.ValueMember = "Id";
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            using (var db = new AppDb())
            {
                Prestamo prestamo;

                if (prestamoId.HasValue) // Editar
                {
                    prestamo = db.Prestamos.Find(prestamoId.Value);
                    if (prestamo == null)
                    {
                        MessageBox.Show("Préstamo no encontrado.");
                        return;
                    }
                }
                else // Nuevo
                {
                    prestamo = new Prestamo();
                    db.Prestamos.Add(prestamo);
                }

                // Asignar valores
                prestamo.LibroId = (int)cbLibro.SelectedValue;
                prestamo.UsuarioId = (int)cbUsuario.SelectedValue;
                prestamo.FechaPrestamo = dtpFechaPrestamo.Value;
                prestamo.FechaDevolucion = dtpFechaDevolucion.Value;

                db.SaveChanges();
                DialogResult = DialogResult.OK;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void lblLibro_Click(object sender, EventArgs e)
        {

        }
    }
}
