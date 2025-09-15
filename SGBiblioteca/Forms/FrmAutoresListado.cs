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
    public partial class FrmAutoresListado : Form
    {
        public FrmAutoresListado()
        {
            InitializeComponent();
        }
       

            private void FrmAutoresListado_Load(object sender, EventArgs e)
            {
                CargarAutores();
            }

            private void CargarAutores()
            {
                using (var db = new AppDb())
                {
                    dgvAutores.DataSource = db.Autores
                        .Select(a => new {
                            a.Id,
                            a.Nombre,
                           // a.Biografia
                        }).ToList();
                }
            }

            private void btnNuevo_Click(object sender, EventArgs e)
            {
                var frm = new FrmAutorEdicion();
                if (frm.ShowDialog() == DialogResult.OK)
                    CargarAutores();
            }

            private void btnEditar_Click(object sender, EventArgs e)
            {
                if (dgvAutores.CurrentRow == null) return;
                int id = (int)dgvAutores.CurrentRow.Cells["Id"].Value;

                var frm = new FrmAutorEdicion(id);
                if (frm.ShowDialog() == DialogResult.OK)
                    CargarAutores();
            }

            private void btnEliminar_Click(object sender, EventArgs e)
            {
                if (dgvAutores.CurrentRow == null) return;

                int id = (int)dgvAutores.CurrentRow.Cells["Id"].Value;
                var confirm = MessageBox.Show("¿Eliminar este autor?", "Confirmar", MessageBoxButtons.YesNo);
                if (confirm != DialogResult.Yes) return;

                using (var db = new AppDb())
                {
                    var autor = db.Autores.Find(id);
                    if (autor != null)
                    {
                        db.Autores.Remove(autor);
                        db.SaveChanges();
                    }
                }
                CargarAutores();
            }

            private void btnActualizar_Click(object sender, EventArgs e)
            {
                CargarAutores();
           /* }
            private void FrmAutoresListado_Load(object sender, EventArgs e)
        {*/

        }
    }
}
