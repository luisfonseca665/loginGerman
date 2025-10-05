namespace login
{
    partial class FrmRegistro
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
            label1 = new Label();
            txtnombre = new TextBox();
            btnRegistrar = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtusuario = new TextBox();
            txtemail = new TextBox();
            txtcontra = new TextBox();
            label5 = new Label();
            label6 = new Label();
            txttelefono = new TextBox();
            dtpfecha = new DateTimePicker();
            btnatras = new Button();
            label7 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 111);
            label1.Name = "label1";
            label1.Size = new Size(67, 20);
            label1.TabIndex = 0;
            label1.Text = "Nombre:";
            // 
            // txtnombre
            // 
            txtnombre.Location = new Point(86, 108);
            txtnombre.Name = "txtnombre";
            txtnombre.Size = new Size(267, 27);
            txtnombre.TabIndex = 1;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(13, 331);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(122, 51);
            btnRegistrar.TabIndex = 2;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 175);
            label2.Name = "label2";
            label2.Size = new Size(62, 20);
            label2.TabIndex = 3;
            label2.Text = "Usuario:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(13, 226);
            label3.Name = "label3";
            label3.Size = new Size(86, 20);
            label3.TabIndex = 4;
            label3.Text = "Contraseña:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(13, 283);
            label4.Name = "label4";
            label4.Size = new Size(49, 20);
            label4.TabIndex = 5;
            label4.Text = "Email:";
            // 
            // txtusuario
            // 
            txtusuario.Location = new Point(86, 172);
            txtusuario.Name = "txtusuario";
            txtusuario.Size = new Size(267, 27);
            txtusuario.TabIndex = 6;
            // 
            // txtemail
            // 
            txtemail.Location = new Point(68, 280);
            txtemail.Name = "txtemail";
            txtemail.Size = new Size(285, 27);
            txtemail.TabIndex = 7;
            // 
            // txtcontra
            // 
            txtcontra.Location = new Point(105, 226);
            txtcontra.Name = "txtcontra";
            txtcontra.PasswordChar = '*';
            txtcontra.Size = new Size(248, 27);
            txtcontra.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(385, 111);
            label5.Name = "label5";
            label5.Size = new Size(70, 20);
            label5.TabIndex = 9;
            label5.Text = "Telefono:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(397, 175);
            label6.Name = "label6";
            label6.Size = new Size(152, 20);
            label6.TabIndex = 10;
            label6.Text = "Fecha de Nacimiento:";
            // 
            // txttelefono
            // 
            txttelefono.Location = new Point(473, 108);
            txttelefono.Name = "txttelefono";
            txttelefono.Size = new Size(135, 27);
            txttelefono.TabIndex = 11;
            // 
            // dtpfecha
            // 
            dtpfecha.Format = DateTimePickerFormat.Short;
            dtpfecha.Location = new Point(397, 205);
            dtpfecha.Name = "dtpfecha";
            dtpfecha.Size = new Size(211, 27);
            dtpfecha.TabIndex = 13;
            // 
            // btnatras
            // 
            btnatras.Location = new Point(486, 331);
            btnatras.Name = "btnatras";
            btnatras.Size = new Size(122, 51);
            btnatras.TabIndex = 14;
            btnatras.Text = "Atras.";
            btnatras.UseVisualStyleBackColor = true;
            btnatras.Click += btnatras_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(169, 39);
            label7.Name = "label7";
            label7.Size = new Size(294, 41);
            label7.TabIndex = 15;
            label7.Text = "Registro de usuarios.";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmRegistro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(620, 390);
            Controls.Add(label7);
            Controls.Add(btnatras);
            Controls.Add(dtpfecha);
            Controls.Add(txttelefono);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtcontra);
            Controls.Add(txtemail);
            Controls.Add(txtusuario);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnRegistrar);
            Controls.Add(txtnombre);
            Controls.Add(label1);
            Name = "FrmRegistro";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registro";
            Load += FrmRegistro_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtnombre;
        private Button btnRegistrar;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtusuario;
        private TextBox txtemail;
        private TextBox txtcontra;
        private Label label5;
        private Label label6;
        private TextBox txttelefono;
        private DateTimePicker dtpfecha;
        private Button btnatras;
        private Label label7;
    }
}