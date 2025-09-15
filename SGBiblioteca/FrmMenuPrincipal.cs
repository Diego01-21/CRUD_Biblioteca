using SGBiblioteca.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SGBiblioteca
{
    public partial class FrmMenuPrincipal : Form
    {
        public FrmMenuPrincipal()
        {
            InitializeComponent();
        }

     

            private void FrmMenuPrincipal_Load(object sender, EventArgs e)
            {
               
            }

            private void btnLibros_Click(object sender, EventArgs e)
            {
                var frm = new FrmLibrosListado();
                frm.ShowDialog();
            }

            private void btnAutores_Click(object sender, EventArgs e)
            {
                var frm = new FrmAutoresListado();
                frm.ShowDialog();
            }

            private void btnUsuarios_Click(object sender, EventArgs e)
            {
                var frm = new FrmUsuariosListado();
                frm.ShowDialog();
            }

            private void btnPrestamos_Click(object sender, EventArgs e)
            {
                var frm = new FrmPrestamosListados();
                frm.ShowDialog();
            }
        }
    }
