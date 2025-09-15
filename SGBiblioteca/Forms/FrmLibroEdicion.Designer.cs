namespace SGBiblioteca.Forms
{
    partial class FrmLibroEdicion
    {
       
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.Label lblAño;
        private System.Windows.Forms.TextBox txtAño;
        private System.Windows.Forms.Label lblISBN;
        private System.Windows.Forms.TextBox txtISBN;
        private System.Windows.Forms.Label lblCopias;
        private System.Windows.Forms.TextBox txtCopias;
        private System.Windows.Forms.Label lblAutor;
        private System.Windows.Forms.ComboBox cmbAutor;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // FormLibroEdicion
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "FrmLibroEdicion";
            this.Load += new System.EventHandler(this.FrmLibroEdicion_Load);
            this.ResumeLayout(false);

        }
    }
}