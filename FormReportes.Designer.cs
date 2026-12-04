namespace PracticaForms1
{
    partial class FormReportes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvReportes = new DataGridView();
            btnPDF = new Button();
            btnEXCEL = new Button();
            btnRegresar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvReportes).BeginInit();
            SuspendLayout();
            // 
            // dgvReportes
            // 
            dgvReportes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReportes.Location = new Point(65, 79);
            dgvReportes.Name = "dgvReportes";
            dgvReportes.Size = new Size(637, 244);
            dgvReportes.TabIndex = 0;
            // 
            // btnPDF
            // 
            btnPDF.Location = new Point(65, 349);
            btnPDF.Name = "btnPDF";
            btnPDF.Size = new Size(102, 43);
            btnPDF.TabIndex = 1;
            btnPDF.Text = "PDF";
            btnPDF.UseVisualStyleBackColor = true;
            btnPDF.Click += btnPDF_Click;
            // 
            // btnEXCEL
            // 
            btnEXCEL.Location = new Point(199, 349);
            btnEXCEL.Name = "btnEXCEL";
            btnEXCEL.Size = new Size(105, 43);
            btnEXCEL.TabIndex = 2;
            btnEXCEL.Text = "EXCEL";
            btnEXCEL.UseVisualStyleBackColor = true;
            btnEXCEL.Click += btnEXCEL_Click;
            // 
            // btnRegresar
            // 
            btnRegresar.Location = new Point(677, 371);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(93, 50);
            btnRegresar.TabIndex = 3;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // FormReportes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRegresar);
            Controls.Add(btnEXCEL);
            Controls.Add(btnPDF);
            Controls.Add(dgvReportes);
            Name = "FormReportes";
            Text = "FormReportes";
            ((System.ComponentModel.ISupportInitialize)dgvReportes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvReportes;
        private Button btnPDF;
        private Button btnEXCEL;
        private Button btnRegresar;
    }
}