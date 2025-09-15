namespace SGBiblioteca
{
    

        partial class FrmMenuPrincipal
        {
            private System.ComponentModel.IContainer components = null;
            private System.Windows.Forms.Button btnLibros;
            private System.Windows.Forms.Button btnAutores;
            private System.Windows.Forms.Button btnUsuarios;
            private System.Windows.Forms.Button btnPrestamos;
            private System.Windows.Forms.Label lblTitulo;

            protected override void Dispose(bool disposing)
            {
                if (disposing && (components != null)) components.Dispose();
                base.Dispose(disposing);
            }

            private void InitializeComponent()
            {
                this.btnLibros = new System.Windows.Forms.Button();
                this.btnAutores = new System.Windows.Forms.Button();
                this.btnUsuarios = new System.Windows.Forms.Button();
                this.btnPrestamos = new System.Windows.Forms.Button();
                this.lblTitulo = new System.Windows.Forms.Label();
                this.SuspendLayout();
                // 
                // lblTitulo
                // 
                this.lblTitulo.Text = "Sistema Gestion de Biblioteca (SGB)";
                this.lblTitulo.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
                this.lblTitulo.AutoSize = true;
                this.lblTitulo.Location = new System.Drawing.Point(50, 20);
                // 
                // btnLibros
                // 
                this.btnLibros.Text = "Libros";
                this.btnLibros.Size = new System.Drawing.Size(150, 50);
                this.btnLibros.Location = new System.Drawing.Point(50, 80);
                this.btnLibros.Click += new System.EventHandler(this.btnLibros_Click);
                // 
                // btnAutores
                // 
                this.btnAutores.Text = "Autores";
                this.btnAutores.Size = new System.Drawing.Size(150, 50);
                this.btnAutores.Location = new System.Drawing.Point(220, 80);
                this.btnAutores.Click += new System.EventHandler(this.btnAutores_Click);
                
                // btnUsuarios
                 
                this.btnUsuarios.Text = "Usuarios";
                this.btnUsuarios.Size = new System.Drawing.Size(150, 50);
                this.btnUsuarios.Location = new System.Drawing.Point(50, 150);
                this.btnUsuarios.Click += new System.EventHandler(this.btnUsuarios_Click);
                 
                // btnPrestamos
                
                this.btnPrestamos.Text = "Prestamos";
                this.btnPrestamos.Size = new System.Drawing.Size(150, 50);
                this.btnPrestamos.Location = new System.Drawing.Point(220, 150);
                this.btnPrestamos.Click += new System.EventHandler(this.btnPrestamos_Click);
                
                // FrmMenuPrincipal
                 
                this.ClientSize = new System.Drawing.Size(450, 250);
                this.Controls.Add(this.lblTitulo);
                this.Controls.Add(this.btnLibros);
                this.Controls.Add(this.btnAutores);
                this.Controls.Add(this.btnUsuarios);
                this.Controls.Add(this.btnPrestamos);
                this.Text = "MENU PRINCIPAL";
                this.Load += new System.EventHandler(this.FrmMenuPrincipal_Load);
                this.ResumeLayout(false);
                this.PerformLayout();
            }
        }
    
}

