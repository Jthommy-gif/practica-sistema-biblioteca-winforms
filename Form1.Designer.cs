namespace PracticaForms1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            bntRegistrar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btn1Reporte = new Button();
            dgvLibros = new DataGridView();
            txtCodigo = new TextBox();
            txtTitulo = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            cboGenero = new ComboBox();
            anhioPublicaacion = new NumericUpDown();
            txtAutor = new TextBox();
            chkDisponible = new CheckBox();
            label5 = new Label();
            btnLimpiar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvLibros).BeginInit();
            ((System.ComponentModel.ISupportInitialize)anhioPublicaacion).BeginInit();
            SuspendLayout();
            // 
            // bntRegistrar
            // 
            bntRegistrar.Location = new Point(18, 374);
            bntRegistrar.Name = "bntRegistrar";
            bntRegistrar.Size = new Size(112, 56);
            bntRegistrar.TabIndex = 0;
            bntRegistrar.Text = "Agregar nuevo registro";
            bntRegistrar.UseVisualStyleBackColor = true;
            bntRegistrar.Click += bntRegistrar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(161, 374);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(112, 56);
            btnEditar.TabIndex = 1;
            btnEditar.Text = "Actualizar registro";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(307, 375);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(112, 55);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "Eliminar registro";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btn1Reporte
            // 
            btn1Reporte.Location = new Point(647, 374);
            btn1Reporte.Name = "btn1Reporte";
            btn1Reporte.Size = new Size(112, 56);
            btn1Reporte.TabIndex = 3;
            btn1Reporte.Text = "Generar reportes";
            btn1Reporte.UseVisualStyleBackColor = true;
            btn1Reporte.Click += btn1Reporte_Click;
            // 
            // dgvLibros
            // 
            dgvLibros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLibros.Location = new Point(18, 82);
            dgvLibros.Name = "dgvLibros";
            dgvLibros.Size = new Size(612, 277);
            dgvLibros.TabIndex = 4;
            dgvLibros.CellClick += dgvLibros_CellClick;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(29, 43);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(114, 23);
            txtCodigo.TabIndex = 5;
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(161, 44);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(112, 23);
            txtTitulo.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 25);
            label1.Name = "label1";
            label1.Size = new Size(92, 15);
            label1.TabIndex = 7;
            label1.Text = "Codigo de Libro";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(161, 26);
            label2.Name = "label2";
            label2.Size = new Size(38, 15);
            label2.TabIndex = 8;
            label2.Text = "Titulo";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(297, 25);
            label3.Name = "label3";
            label3.Size = new Size(37, 15);
            label3.TabIndex = 9;
            label3.Text = "Autor";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(416, 25);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 10;
            label4.Text = "Genero";
            // 
            // cboGenero
            // 
            cboGenero.FormattingEnabled = true;
            cboGenero.Location = new Point(416, 44);
            cboGenero.Name = "cboGenero";
            cboGenero.Size = new Size(103, 23);
            cboGenero.TabIndex = 11;
            // 
            // anhioPublicaacion
            // 
            anhioPublicaacion.Location = new Point(548, 43);
            anhioPublicaacion.Name = "anhioPublicaacion";
            anhioPublicaacion.Size = new Size(120, 23);
            anhioPublicaacion.TabIndex = 12;
            // 
            // txtAutor
            // 
            txtAutor.Location = new Point(297, 43);
            txtAutor.Name = "txtAutor";
            txtAutor.Size = new Size(100, 23);
            txtAutor.TabIndex = 13;
            // 
            // chkDisponible
            // 
            chkDisponible.AutoSize = true;
            chkDisponible.Location = new Point(691, 48);
            chkDisponible.Name = "chkDisponible";
            chkDisponible.Size = new Size(82, 19);
            chkDisponible.TabIndex = 14;
            chkDisponible.Text = "Disponible";
            chkDisponible.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(548, 25);
            label5.Name = "label5";
            label5.Size = new Size(110, 15);
            label5.TabIndex = 15;
            label5.Text = "Año de Publicacion";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(647, 101);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(112, 42);
            btnLimpiar.TabIndex = 16;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLimpiar);
            Controls.Add(label5);
            Controls.Add(chkDisponible);
            Controls.Add(txtAutor);
            Controls.Add(anhioPublicaacion);
            Controls.Add(cboGenero);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtTitulo);
            Controls.Add(txtCodigo);
            Controls.Add(dgvLibros);
            Controls.Add(btn1Reporte);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(bntRegistrar);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvLibros).EndInit();
            ((System.ComponentModel.ISupportInitialize)anhioPublicaacion).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button bntRegistrar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btn1Reporte;
        private DataGridView dgvLibros;
        private TextBox txtCodigo;
        private TextBox txtTitulo;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private ComboBox cboGenero;
        private NumericUpDown anhioPublicaacion;
        private TextBox txtAutor;
        private CheckBox chkDisponible;
        private Label label5;
        private Button btnLimpiar;
    }
}
