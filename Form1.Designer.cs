namespace frmPrestamo___2026_0953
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            txtEstudiante = new TextBox();
            txtTitulo = new TextBox();
            label2 = new Label();
            lblFechaLimite = new Label();
            label3 = new Label();
            btnPrestar = new Button();
            btnDevolver = new Button();
            label4 = new Label();
            groupBox1 = new GroupBox();
            dtpDevolucion = new DateTimePicker();
            txtDias = new TextBox();
            label7 = new Label();
            dtpFechaPrestamo = new DateTimePicker();
            txtCodigo = new TextBox();
            label6 = new Label();
            label5 = new Label();
            btnSalir = new Button();
            lblMoraAcumulada = new Label();
            errorProvider1 = new ErrorProvider(components);
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 53);
            label1.Name = "label1";
            label1.Size = new Size(98, 25);
            label1.TabIndex = 0;
            label1.Text = "Estudiante:";
            // 
            // txtEstudiante
            // 
            txtEstudiante.Location = new Point(120, 53);
            txtEstudiante.Name = "txtEstudiante";
            txtEstudiante.Size = new Size(293, 31);
            txtEstudiante.TabIndex = 1;
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(120, 110);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(293, 31);
            txtTitulo.TabIndex = 2;
            txtTitulo.TextChanged += textTitulo_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 110);
            label2.Name = "label2";
            label2.Size = new Size(60, 25);
            label2.TabIndex = 3;
            label2.Text = "Titulo:";
            // 
            // lblFechaLimite
            // 
            lblFechaLimite.AutoSize = true;
            lblFechaLimite.Location = new Point(52, 188);
            lblFechaLimite.Name = "lblFechaLimite";
            lblFechaLimite.Size = new Size(59, 25);
            lblFechaLimite.TabIndex = 4;
            lblFechaLimite.Text = "label3";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 251);
            label3.Name = "label3";
            label3.Size = new Size(105, 25);
            label3.TabIndex = 5;
            label3.Text = "Devuelto el:";
            // 
            // btnPrestar
            // 
            btnPrestar.Location = new Point(56, 343);
            btnPrestar.Name = "btnPrestar";
            btnPrestar.Size = new Size(162, 51);
            btnPrestar.TabIndex = 7;
            btnPrestar.Text = "Prestar";
            btnPrestar.UseVisualStyleBackColor = true;
            // 
            // btnDevolver
            // 
            btnDevolver.Location = new Point(251, 343);
            btnDevolver.Name = "btnDevolver";
            btnDevolver.Size = new Size(162, 51);
            btnDevolver.TabIndex = 8;
            btnDevolver.Text = "Devolver";
            btnDevolver.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(496, 251);
            label4.Name = "label4";
            label4.Size = new Size(0, 25);
            label4.TabIndex = 9;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dtpDevolucion);
            groupBox1.Controls.Add(txtDias);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(dtpFechaPrestamo);
            groupBox1.Controls.Add(txtCodigo);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(btnSalir);
            groupBox1.Controls.Add(lblMoraAcumulada);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(btnDevolver);
            groupBox1.Controls.Add(btnPrestar);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(lblFechaLimite);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtTitulo);
            groupBox1.Controls.Add(txtEstudiante);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(25, 25);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1121, 425);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Biblioteca - Prestamos";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // dtpDevolucion
            // 
            dtpDevolucion.Location = new Point(120, 245);
            dtpDevolucion.Name = "dtpDevolucion";
            dtpDevolucion.Size = new Size(194, 31);
            dtpDevolucion.TabIndex = 18;
            // 
            // txtDias
            // 
            txtDias.Location = new Point(907, 122);
            txtDias.Name = "txtDias";
            txtDias.Size = new Size(132, 31);
            txtDias.TabIndex = 17;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(852, 122);
            label7.Name = "label7";
            label7.Size = new Size(50, 25);
            label7.TabIndex = 16;
            label7.Text = "Dias:";
            label7.Click += label7_Click;
            // 
            // dtpFechaPrestamo
            // 
            dtpFechaPrestamo.Location = new Point(606, 116);
            dtpFechaPrestamo.Name = "dtpFechaPrestamo";
            dtpFechaPrestamo.Size = new Size(212, 31);
            dtpFechaPrestamo.TabIndex = 15;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(606, 53);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(194, 31);
            txtCodigo.TabIndex = 14;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(516, 116);
            label6.Name = "label6";
            label6.Size = new Size(61, 25);
            label6.TabIndex = 13;
            label6.Text = "Fecha:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(516, 53);
            label5.Name = "label5";
            label5.Size = new Size(75, 25);
            label5.TabIndex = 12;
            label5.Text = "Codigo:";
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(919, 343);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(162, 51);
            btnSalir.TabIndex = 11;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.UseWaitCursor = true;
            // 
            // lblMoraAcumulada
            // 
            lblMoraAcumulada.AutoSize = true;
            lblMoraAcumulada.Location = new Point(517, 257);
            lblMoraAcumulada.Name = "lblMoraAcumulada";
            lblMoraAcumulada.Size = new Size(59, 25);
            lblMoraAcumulada.TabIndex = 10;
            lblMoraAcumulada.Text = "label4";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1211, 506);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private TextBox txtEstudiante;
        private TextBox txtTitulo;
        private Label label2;
        private Label lblFechaLimite;
        private Label label3;
        private Button btnPrestar;
        private Button btnDevolver;
        private Label label4;
        private GroupBox groupBox1;
        private TextBox txtCodigo;
        private Label label6;
        private Label label5;
        private Button btnSalir;
        private Label lblMoraAcumulada;
        private DateTimePicker dtpFechaPrestamo;
        private ErrorProvider errorProvider1;
        private TextBox txtDias;
        private Label label7;
        private DateTimePicker dtpDevolucion;
    }
}
