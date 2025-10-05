namespace login
{
    partial class FrmInicio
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
            dvgusuarios = new DataGridView();
            btnAct = new Button();
            btnsalir = new Button();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)dvgusuarios).BeginInit();
            SuspendLayout();
            // 
            // dvgusuarios
            // 
            dvgusuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgusuarios.Location = new Point(48, 100);
            dvgusuarios.Name = "dvgusuarios";
            dvgusuarios.RowHeadersWidth = 51;
            dvgusuarios.Size = new Size(694, 393);
            dvgusuarios.TabIndex = 1;
            // 
            // btnAct
            // 
            btnAct.Location = new Point(48, 517);
            btnAct.Name = "btnAct";
            btnAct.Size = new Size(90, 56);
            btnAct.TabIndex = 2;
            btnAct.Text = "Actualizar.";
            btnAct.UseVisualStyleBackColor = true;
            btnAct.Click += btnAct_Click;
            // 
            // btnsalir
            // 
            btnsalir.Location = new Point(652, 517);
            btnsalir.Name = "btnsalir";
            btnsalir.Size = new Size(90, 56);
            btnsalir.TabIndex = 3;
            btnsalir.Text = "Salit.";
            btnsalir.UseVisualStyleBackColor = true;
            btnsalir.Click += btnsalir_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(249, 27);
            label7.Name = "label7";
            label7.Size = new Size(291, 41);
            label7.TabIndex = 16;
            label7.Text = "Gestion de Usuarios.";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmInicio
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 585);
            Controls.Add(label7);
            Controls.Add(btnsalir);
            Controls.Add(btnAct);
            Controls.Add(dvgusuarios);
            Name = "FrmInicio";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inicio";
            Load += FrmInicio_Load;
            ((System.ComponentModel.ISupportInitialize)dvgusuarios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dvgusuarios;
        private Button btnAct;
        private Button btnsalir;
        private Label label7;
    }
}