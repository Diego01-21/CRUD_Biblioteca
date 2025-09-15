namespace SGBiblioteca.Forms
{
    partial class FrmAutoresListado
    {

       
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvAutores;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnActualizar;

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
            // FrmAutoresListado
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "FrmAutoresListado";
            this.Load += new System.EventHandler(this.FrmAutoresListado_Load);
            this.ResumeLayout(false);

        }
    }
}