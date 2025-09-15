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
    public partial class FrmUsuariosListado : Form
    {
        public FrmUsuariosListado()
        {
            InitializeComponent();
        }
        

            private void FrmUsuariosListado_Load(object sender, EventArgs e)
            {
                CargarUsuarios();
            }

            private void CargarUsuarios()
            {
                using (var db = new AppDb())
                {
                    var lista = db.Usuarios.ToList();
                    dgvUsuarios.DataSource = lista;
                }
            }

            private void btnNuevo_Click(object sender, EventArgs e)
            {
                var frm = new FrmUsuarioEdicion();
                if (frm.ShowDialog() == DialogResult.OK)
                    CargarUsuarios();
            }

            private void btnEditar_Click(object sender, EventArgs e)
            {
                if (dgvUsuarios.CurrentRow == null) return;

                int id = (int)dgvUsuarios.CurrentRow.Cells["UsuarioId"].Value;
                var frm = new FrmUsuarioEdicion(id);
                if (frm.ShowDialog() == DialogResult.OK)
                    CargarUsuarios();
            }

            private void btnEliminar_Click(object sender, EventArgs e)
            {
                if (dgvUsuarios.CurrentRow == null) return;

                int id = (int)dgvUsuarios.CurrentRow.Cells["UsuarioId"].Value;

                if (MessageBox.Show("¿Esta seguro de eliminar este usuario?",
                    "Confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (var db = new AppDb())
                    {
                        var usuario = db.Usuarios.Find(id);
                        if (usuario != null)
                        {
                            db.Usuarios.Remove(usuario);
                            db.SaveChanges();
                            CargarUsuarios();
                        }
                    }
                }
            }
         
    }
}
