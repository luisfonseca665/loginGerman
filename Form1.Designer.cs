namespace login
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
            label1 = new Label();
            label2 = new Label();
            txtusuario = new TextBox();
            txtcontra = new TextBox();
            btnIngresar = new Button();
            lblRegistrar = new Label();
            label7 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 96);
            label1.Name = "label1";
            label1.Size = new Size(62, 20);
            label1.TabIndex = 0;
            label1.Text = "Usuario:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 166);
            label2.Name = "label2";
            label2.Size = new Size(86, 20);
            label2.TabIndex = 1;
            label2.Text = "Contraseña:";
            // 
            // txtusuario
            // 
            txtusuario.Location = new Point(96, 93);
            txtusuario.Name = "txtusuario";
            txtusuario.Size = new Size(205, 27);
            txtusuario.TabIndex = 2;
            // 
            // txtcontra
            // 
            txtcontra.Location = new Point(120, 159);
            txtcontra.Name = "txtcontra";
            txtcontra.PasswordChar = '*';
            txtcontra.Size = new Size(181, 27);
            txtcontra.TabIndex = 3;
            // 
            // btnIngresar
            // 
            btnIngresar.Location = new Point(96, 221);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(114, 29);
            btnIngresar.TabIndex = 4;
            btnIngresar.Text = "INGRESAR";
            btnIngresar.UseVisualStyleBackColor = true;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // lblRegistrar
            // 
            lblRegistrar.AutoSize = true;
            lblRegistrar.Location = new Point(120, 289);
            lblRegistrar.Name = "lblRegistrar";
            lblRegistrar.Size = new Size(186, 20);
            lblRegistrar.TabIndex = 5;
            lblRegistrar.Text = "No tengo cuenta. Registrar";
            lblRegistrar.Click += lblRegistrar_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(75, 19);
            label7.Name = "label7";
            label7.Size = new Size(172, 41);
            label7.TabIndex = 16;
            label7.Text = "Bienvenido.";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(321, 318);
            Controls.Add(label7);
            Controls.Add(lblRegistrar);
            Controls.Add(btnIngresar);
            Controls.Add(txtcontra);
            Controls.Add(txtusuario);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtusuario;
        private TextBox txtcontra;
        private Button btnIngresar;
        private Label lblRegistrar;
        private Label label7;
    }
}
