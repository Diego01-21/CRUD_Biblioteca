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
    /*public partial class AutorEdicion : Form
    {
        public AutorEdicion()
        {
            InitializeComponent();
        }*/
    public partial class FrmAutorEdicion : Form
    {
        private int? autorId; // null = nuevo, con valor = editar

        public FrmAutorEdicion(int? id = null)
        {
            InitializeComponent();
            autorId = id;
        }

        private void FrmAutorEdicion_Load(object sender, EventArgs e)
        {
            if (autorId.HasValue)
                CargarAutor();
        }

        private void CargarAutor()
        {
            using (var db = new AppDb())
            {
                var autor = db.Autores.Find(autorId.Value);
                if (autor != null)
                {
                    txtNombre.Text = autor.Nombre;
                   // txtBiografia.Text = autor.Biografia;
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio");
                return;
            }

            using (var db = new AppDb())
            {
                Autor autor;

                if (autorId.HasValue)
                    autor = db.Autores.Find(autorId.Value);
                else
                    autor = new Autor();

                autor.Nombre = txtNombre.Text;
               // autor.Biografia = txtBiografia.Text;

                if (!autorId.HasValue)
                    db.Autores.Add(autor);

                db.SaveChanges();
            }

            MessageBox.Show("Autor guardado correctamente");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void AutorEdicion_Load(object sender, EventArgs e)
        {

        }
    }
}
