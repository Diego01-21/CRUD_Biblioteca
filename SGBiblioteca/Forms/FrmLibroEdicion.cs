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
    public partial class FrmLibroEdicion : Form
    {
        
        
            private int? libroId; 

            public FrmLibroEdicion(int? id = null)
            {
                InitializeComponent();
                libroId = id;
            }

            private void FrmLibroEdicion_Load(object sender, EventArgs e)
            {
                CargarAutores();

                if (libroId.HasValue)
                    CargarLibro();
            }

            private void CargarAutores()
            {
                using (var db = new AppDb())
                {
                    cmbAutor.DataSource = db.Autores.ToList();
                    cmbAutor.DisplayMember = "Nombre";
                    cmbAutor.ValueMember = "Id";
                }
            }

            private void CargarLibro()
            {
                using (var db = new AppDb())
                {
                    var libro = db.Libros.Find(libroId.Value);
                    if (libro != null)
                    {
                        txtTitulo.Text = libro.Titulo;
                        txtAño.Text = libro.Anio.ToString();
                        txtISBN.Text = libro.ISBN;
                        txtCopias.Text = libro.CopiasDisponibles.ToString();
                        cmbAutor.SelectedValue = libro.AutorId;
                    }
                }
            }

            private void btnGuardar_Click(object sender, EventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtTitulo.Text))
                {
                    MessageBox.Show("El titulo obligatorio");
                    return;
                }

                using (var db = new AppDb())
                {
                    Libro libro;

                    if (libroId.HasValue)
                        libro = db.Libros.Find(libroId.Value);
                    else
                        libro = new Libro();

                    libro.Titulo = txtTitulo.Text;
                    libro.Anio = int.TryParse(txtAño.Text, out int anio) ? anio : 0;
                    libro.ISBN = txtISBN.Text;
                    libro.CopiasDisponibles = int.TryParse(txtCopias.Text, out int copias) ? copias : 0;
                    libro.AutorId = (int)cmbAutor.SelectedValue;

                    if (!libroId.HasValue)
                        db.Libros.Add(libro);

                    db.SaveChanges();
                }

                MessageBox.Show("Libro guardado correctamente");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }

            private void btnCancelar_Click(object sender, EventArgs e)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        
    }
}
