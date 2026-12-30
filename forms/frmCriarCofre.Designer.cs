namespace GhostPasswordManager.forms
{
    partial class frmCriarCofre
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
            lblSair = new Label();
            lblMinimizar = new Label();
            lblPassManager = new Label();
            btnVoltar = new Button();
            lblVersao = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 11.25F);
            label1.Location = new Point(20, 44);
            label1.Name = "label1";
            label1.Size = new Size(225, 17);
            label1.TabIndex = 38;
            label1.Text = "Seu cofre pessoal de credenciais";
            // 
            // lblSair
            // 
            lblSair.BorderStyle = BorderStyle.Fixed3D;
            lblSair.Font = new Font("Arial", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSair.Location = new Point(756, 9);
            lblSair.Name = "lblSair";
            lblSair.Size = new Size(32, 24);
            lblSair.TabIndex = 33;
            lblSair.Text = "×";
            lblSair.TextAlign = ContentAlignment.TopCenter;
            lblSair.Click += lblSair_Click;
            // 
            // lblMinimizar
            // 
            lblMinimizar.BorderStyle = BorderStyle.Fixed3D;
            lblMinimizar.Font = new Font("Arial", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMinimizar.Location = new Point(718, 9);
            lblMinimizar.Name = "lblMinimizar";
            lblMinimizar.Size = new Size(32, 24);
            lblMinimizar.TabIndex = 32;
            lblMinimizar.Text = "-";
            lblMinimizar.TextAlign = ContentAlignment.TopCenter;
            lblMinimizar.Click += lblMinimizar_Click;
            // 
            // lblPassManager
            // 
            lblPassManager.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassManager.Location = new Point(12, 9);
            lblPassManager.Name = "lblPassManager";
            lblPassManager.Size = new Size(351, 35);
            lblPassManager.TabIndex = 31;
            lblPassManager.Text = "👻 GhostPassManager";
            // 
            // btnVoltar
            // 
            btnVoltar.Font = new Font("Arial", 11.25F);
            btnVoltar.Location = new Point(321, 548);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(163, 40);
            btnVoltar.TabIndex = 30;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = true;
            btnVoltar.Click += btnVoltar_Click;
            // 
            // lblVersao
            // 
            lblVersao.AutoSize = true;
            lblVersao.Font = new Font("Arial", 11.25F);
            lblVersao.Location = new Point(695, 574);
            lblVersao.Name = "lblVersao";
            lblVersao.Size = new Size(93, 17);
            lblVersao.TabIndex = 29;
            lblVersao.Text = "Versão: 1.0.0";
            // 
            // frmCriarCofre
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 600);
            Controls.Add(label1);
            Controls.Add(lblSair);
            Controls.Add(lblMinimizar);
            Controls.Add(lblPassManager);
            Controls.Add(btnVoltar);
            Controls.Add(lblVersao);
            Font = new Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmCriarCofre";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmCriarCofre";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblSair;
        private Label lblMinimizar;
        private Label lblPassManager;
        private Button btnVoltar;
        private Label lblVersao;
    }
}