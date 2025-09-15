using System;

namespace SGBiblioteca.Forms
{
    partial class FrmPrestamoEdicion
    {

        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblLibro;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Label lblFechaPrestamo;
        private System.Windows.Forms.Label lblFechaDevolucion;
        private System.Windows.Forms.ComboBox cbLibro;
        private System.Windows.Forms.ComboBox cbUsuario;
        private System.Windows.Forms.DateTimePicker dtpFechaPrestamo;
        private System.Windows.Forms.DateTimePicker dtpFechaDevolucion;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblLibro = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblFechaPrestamo = new System.Windows.Forms.Label();
            this.lblFechaDevolucion = new System.Windows.Forms.Label();
            this.cbLibro = new System.Windows.Forms.ComboBox();
            this.cbUsuario = new System.Windows.Forms.ComboBox();
            this.dtpFechaPrestamo = new System.Windows.Forms.DateTimePicker();
            this.dtpFechaDevolucion = new System.Windows.Forms.DateTimePicker();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblLibro
            // 
            this.lblLibro.Location = new System.Drawing.Point(20, 20);
            this.lblLibro.Name = "lblLibro";
            this.lblLibro.Size = new System.Drawing.Size(100, 23);
            this.lblLibro.TabIndex = 0;
            this.lblLibro.Text = "Libro:";
            this.lblLibro.Click += new System.EventHandler(this.lblLibro_Click);
            // 
            // lblUsuario
            // 
            this.lblUsuario.Location = new System.Drawing.Point(20, 60);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(100, 23);
            this.lblUsuario.TabIndex = 2;
            this.lblUsuario.Text = "Usuario:";
            // 
            // lblFechaPrestamo
            // 
            this.lblFechaPrestamo.Location = new System.Drawing.Point(20, 100);
            this.lblFechaPrestamo.Name = "lblFechaPrestamo";
            this.lblFechaPrestamo.Size = new System.Drawing.Size(124, 23);
            this.lblFechaPrestamo.TabIndex = 4;
            this.lblFechaPrestamo.Text = "Fecha de Prestamo:";
            // 
            // lblFechaDevolucion
            // 
            this.lblFechaDevolucion.Location = new System.Drawing.Point(20, 140);
            this.lblFechaDevolucion.Name = "lblFechaDevolucion";
            this.lblFechaDevolucion.Size = new System.Drawing.Size(124, 23);
            this.lblFechaDevolucion.TabIndex = 6;
            this.lblFechaDevolucion.Text = "Fecha de Devolucion:";
            // 
            // cbLibro
            // 
            this.cbLibro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbLibro.Location = new System.Drawing.Point(150, 20);
            this.cbLibro.Name = "cbLibro";
            this.cbLibro.Size = new System.Drawing.Size(250, 24);
            this.cbLibro.TabIndex = 1;
            // 
            // cbUsuario
            // 
            this.cbUsuario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbUsuario.Location = new System.Drawing.Point(150, 60);
            this.cbUsuario.Name = "cbUsuario";
            this.cbUsuario.Size = new System.Drawing.Size(250, 24);
            this.cbUsuario.TabIndex = 3;
            // 
            // dtpFechaPrestamo
            // 
            this.dtpFechaPrestamo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaPrestamo.Location = new System.Drawing.Point(150, 100);
            this.dtpFechaPrestamo.Name = "dtpFechaPrestamo";
            this.dtpFechaPrestamo.Size = new System.Drawing.Size(200, 22);
            this.dtpFechaPrestamo.TabIndex = 5;
            // 
            // dtpFechaDevolucion
            // 
            this.dtpFechaDevolucion.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaDevolucion.Location = new System.Drawing.Point(150, 140);
            this.dtpFechaDevolucion.Name = "dtpFechaDevolucion";
            this.dtpFechaDevolucion.Size = new System.Drawing.Size(200, 22);
            this.dtpFechaDevolucion.TabIndex = 7;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(150, 200);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(75, 23);
            this.btnGuardar.TabIndex = 8;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(250, 200);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(75, 23);
            this.btnCancelar.TabIndex = 9;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // FrmPrestamoEdicion
            // 
            this.ClientSize = new System.Drawing.Size(450, 260);
            this.Controls.Add(this.lblLibro);
            this.Controls.Add(this.cbLibro);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.cbUsuario);
            this.Controls.Add(this.lblFechaPrestamo);
            this.Controls.Add(this.dtpFechaPrestamo);
            this.Controls.Add(this.lblFechaDevolucion);
            this.Controls.Add(this.dtpFechaDevolucion);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnCancelar);
            this.Name = "FrmPrestamoEdicion";
            this.Text = "Edicion de Prestamo";
            this.Load += new System.EventHandler(this.FrmPrestamoEdicion_Load);
            this.ResumeLayout(false);

        }
        
  }   }