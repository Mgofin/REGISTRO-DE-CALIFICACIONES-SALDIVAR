namespace REGISTRO_DE_CALIFICACIONES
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
            label2 = new Label();
            lblPromedio = new Label();
            lblAprobados = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtMatricula = new TextBox();
            txtNota3 = new TextBox();
            txtNombre = new TextBox();
            txtNota2 = new TextBox();
            txtNota1 = new TextBox();
            btnRegistrar = new Button();
            btnNuevo = new Button();
            btnResumen = new Button();
            btnSalir = new Button();
            errorProvider1 = new ErrorProvider(components);
            lblEstado = new Label();
            lblReprobados = new Label();
            lblPromedioCurso = new Label();
            lblMayor = new Label();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 21);
            label1.Name = "label1";
            label1.Size = new Size(88, 25);
            label1.TabIndex = 0;
            label1.Text = "Matricula:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 81);
            label2.Name = "label2";
            label2.Size = new Size(70, 25);
            label2.TabIndex = 1;
            label2.Text = "Nota 1:";
            // 
            // lblPromedio
            // 
            lblPromedio.AutoSize = true;
            lblPromedio.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPromedio.Location = new Point(19, 168);
            lblPromedio.Name = "lblPromedio";
            lblPromedio.Size = new Size(154, 25);
            lblPromedio.TabIndex = 2;
            lblPromedio.Text = "Promedio: 0.00 ";
            // 
            // lblAprobados
            // 
            lblAprobados.AutoSize = true;
            lblAprobados.Location = new Point(19, 247);
            lblAprobados.Name = "lblAprobados";
            lblAprobados.Size = new Size(121, 25);
            lblAprobados.TabIndex = 3;
            lblAprobados.Text = "Aprobados: 0";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(207, 81);
            label5.Name = "label5";
            label5.Size = new Size(70, 25);
            label5.TabIndex = 4;
            label5.Text = "Nota 2:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(295, 21);
            label6.Name = "label6";
            label6.Size = new Size(87, 25);
            label6.TabIndex = 5;
            label6.Text = "Nombre: ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(415, 81);
            label7.Name = "label7";
            label7.Size = new Size(70, 25);
            label7.TabIndex = 6;
            label7.Text = "Nota 3:";
            // 
            // txtMatricula
            // 
            txtMatricula.Location = new Point(113, 21);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(140, 31);
            txtMatricula.TabIndex = 7;
            // 
            // txtNota3
            // 
            txtNota3.Location = new Point(491, 78);
            txtNota3.Name = "txtNota3";
            txtNota3.Size = new Size(81, 31);
            txtNota3.TabIndex = 8;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(388, 21);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(377, 31);
            txtNombre.TabIndex = 9;
            // 
            // txtNota2
            // 
            txtNota2.Location = new Point(283, 78);
            txtNota2.Name = "txtNota2";
            txtNota2.Size = new Size(82, 31);
            txtNota2.TabIndex = 10;
            // 
            // txtNota1
            // 
            txtNota1.Location = new Point(95, 78);
            txtNota1.Name = "txtNota1";
            txtNota1.Size = new Size(78, 31);
            txtNota1.TabIndex = 11;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(19, 378);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(130, 57);
            btnRegistrar.TabIndex = 12;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(180, 378);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(129, 57);
            btnNuevo.TabIndex = 13;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnResumen
            // 
            btnResumen.Location = new Point(345, 378);
            btnResumen.Name = "btnResumen";
            btnResumen.Size = new Size(123, 57);
            btnResumen.TabIndex = 14;
            btnResumen.Text = "Resumen";
            btnResumen.UseVisualStyleBackColor = true;
            btnResumen.Click += btnResumen_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(657, 378);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(131, 57);
            btnSalir.TabIndex = 15;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.Location = new Point(180, 168);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(91, 25);
            lblEstado.TabIndex = 16;
            lblEstado.Text = "Estado: ?";
            // 
            // lblReprobados
            // 
            lblReprobados.AutoSize = true;
            lblReprobados.Location = new Point(146, 247);
            lblReprobados.Name = "lblReprobados";
            lblReprobados.Size = new Size(128, 25);
            lblReprobados.TabIndex = 17;
            lblReprobados.Text = "Reprobados: 0";
            // 
            // lblPromedioCurso
            // 
            lblPromedioCurso.AutoSize = true;
            lblPromedioCurso.Location = new Point(283, 247);
            lblPromedioCurso.Name = "lblPromedioCurso";
            lblPromedioCurso.Size = new Size(210, 25);
            lblPromedioCurso.TabIndex = 18;
            lblPromedioCurso.Text = "Promedio del curso: 0.00";
            // 
            // lblMayor
            // 
            lblMayor.AutoSize = true;
            lblMayor.Location = new Point(499, 247);
            lblMayor.Name = "lblMayor";
            lblMayor.Size = new Size(116, 25);
            lblMayor.TabIndex = 19;
            lblMayor.Text = "Mayor: 00.00";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblMayor);
            Controls.Add(lblPromedioCurso);
            Controls.Add(lblReprobados);
            Controls.Add(lblEstado);
            Controls.Add(btnSalir);
            Controls.Add(btnResumen);
            Controls.Add(btnNuevo);
            Controls.Add(btnRegistrar);
            Controls.Add(txtNota1);
            Controls.Add(txtNota2);
            Controls.Add(txtNombre);
            Controls.Add(txtNota3);
            Controls.Add(txtMatricula);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(lblAprobados);
            Controls.Add(lblPromedio);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Registro de calificaciones (frmNotas)";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label lblPromedio;
        private Label lblAprobados;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtMatricula;
        private TextBox txtNota3;
        private TextBox txtNombre;
        private TextBox txtNota2;
        private TextBox txtNota1;
        private Button btnRegistrar;
        private Button btnNuevo;
        private Button btnResumen;
        private Button btnSalir;
        private ErrorProvider errorProvider1;
        private Label lblPromedioCurso;
        private Label lblReprobados;
        private Label lblEstado;
        private Label lblMayor;
    }
}
