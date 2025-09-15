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

    public partial class FrmUsuarioEdicion : Form
    {
        private int? usuarioId;

        public FrmUsuarioEdicion(int? id = null)
        {
            InitializeComponent();
            usuarioId = id;
        }

        private void FrmUsuarioEdicion_Load(object sender, EventArgs e)
        {
            if (usuarioId.HasValue)
            {
                using (var db = new AppDb())
                {
                    var usuario = db.Usuarios.Find(usuarioId.Value);
                    if (usuario != null)
                    {
                        txtNombre.Text = usuario.NombreCompleto;
                        //txtApellido.Text = usuario.Apellido;
                        txtEmail.Text = usuario.Email;
                        txtTelefono.Text = usuario.Telefono;
                    }
                }
            }
        }
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            using (var db = new AppDb())
            {
                Usuario usuario;

                if (usuarioId.HasValue) // Editar
                {
                    usuario = db.Usuarios.Find(usuarioId.Value);
                    if (usuario == null)
                    {
                        MessageBox.Show("Usuario no encontrado.");
                        return;
                    }
                }
                else // Nuevo
                {
                    usuario = new Usuario();
                    db.Usuarios.Add(usuario);
                }

                // Guardar datos
                usuario.NombreCompleto = txtNombre.Text;
                //usuario.Apellido = txtApellido.Text;
                usuario.Email = txtEmail.Text;
                usuario.Telefono = txtTelefono.Text;

                db.SaveChanges();
                DialogResult = DialogResult.OK;
            }
        }

    }
}
