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

namespace SGBiblioteca.Forms
{
    public partial class FrmLibrosListado : Form
    {
        

        public FrmLibrosListado()
        {
            InitializeComponent();
        }

        private void FrmLibrosListado_Load(object sender, EventArgs e)
        {
            CargarLibros();
        }

        private void CargarLibros()
        {
            using (var db = new AppDb())
            {
                dgvLibros.DataSource = db.Libros.Include("Autor")
                    .Select(l => new {
                        l.Id,
                        l.Titulo,
                        Autor = l.Autor.Nombre,
                        l.Anio,
                        l.ISBN,
                        l.CopiasDisponibles
                    }).ToList();
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            var frm = new FrmLibroEdicion();
            if (frm.ShowDialog() == DialogResult.OK)
                CargarLibros();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvLibros.CurrentRow == null) return;
            int id = (int)dgvLibros.CurrentRow.Cells["Id"].Value;

            var frm = new FrmLibroEdicion(id);
            if (frm.ShowDialog() == DialogResult.OK)
                CargarLibros();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvLibros.CurrentRow == null) return;

            int id = (int)dgvLibros.CurrentRow.Cells["Id"].Value;
            var confirm = MessageBox.Show("Eliminar este libro", "Confirmar", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            using (var db = new AppDb())
            {
                var libro = db.Libros.Find(id);
                if (libro != null)
                {
                    db.Libros.Remove(libro);
                    db.SaveChanges();
                }
            }
            CargarLibros();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarLibros();
        }
    }
}
