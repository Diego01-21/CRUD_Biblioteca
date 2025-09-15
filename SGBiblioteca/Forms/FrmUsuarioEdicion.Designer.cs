using System;

namespace SGBiblioteca.Forms
{
    partial class FrmUsuarioEdicion
    {

        #region Windows Form Designer generated code

       
        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // FrmUsuarioEdicion
            
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Name = "FrmUsuarioEdicion";
            this.Text = "UsuarioEdicion";
            this.Load += new System.EventHandler(this.FrmUsuarioEdicion_Load);
            this.ResumeLayout(false);




            this.lblNombre = new System.Windows.Forms.Label();
            this.lblApellido = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblNombre
            // 
            this.lblNombre.Text = "Nombre:";
            this.lblNombre.Location = new System.Drawing.Point(20, 20);
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(120, 20);
            this.txtNombre.Width = 200;
            // 
            // lblApellido
            // 
            this.lblApellido.Text = "Apellido:";
            this.lblApellido.Location = new System.Drawing.Point(20, 60);
            // 
            // txtApellido
            // 
            this.txtApellido.Location = new System.Drawing.Point(120, 60);
            this.txtApellido.Width = 200;
            // 
            // lblEmail
            // 
            this.lblEmail.Text = "Email:";
            this.lblEmail.Location = new System.Drawing.Point(20, 100);
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(120, 100);
            this.txtEmail.Width = 200;
            // 
            // lblTelefono
            // 
            this.lblTelefono.Text = "Telfono:";
            this.lblTelefono.Location = new System.Drawing.Point(20, 140);
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(120, 140);
            this.txtTelefono.Width = 200;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Location = new System.Drawing.Point(120, 200);
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Location = new System.Drawing.Point(220, 200);
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // FrmUsuarioEdicion
            // 
            this.ClientSize = new System.Drawing.Size(360, 260);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblApellido);
            this.Controls.Add(this.txtApellido);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblTelefono);
            this.Controls.Add(this.txtTelefono);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnCancelar);
            this.Text = "Edicion de usuario";
            this.Load += new System.EventHandler(this.FrmUsuarioEdicion_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

       





        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblApellido;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        
    }
}