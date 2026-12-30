namespace GhostPasswordManager
{
    partial class frmLogin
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
            lblUsuario = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            lblSenha = new Label();
            lnkEsquecerSenha = new LinkLabel();
            btnEntrar = new Button();
            btnCriarCofre = new Button();
            lblVersao = new Label();
            btnSair = new Button();
            lblPassManager = new Label();
            SuspendLayout();
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Arial", 11.25F);
            lblUsuario.Location = new Point(286, 174);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(62, 17);
            lblUsuario.TabIndex = 0;
            lblUsuario.Text = "Usuário:";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Arial", 11.25F);
            textBox1.Location = new Point(354, 171);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(230, 25);
            textBox1.TabIndex = 1;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Arial", 11.25F);
            textBox2.Location = new Point(354, 215);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(230, 25);
            textBox2.TabIndex = 2;
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.Font = new Font("Arial", 11.25F);
            lblSenha.Location = new Point(294, 218);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(54, 17);
            lblSenha.TabIndex = 3;
            lblSenha.Text = "Senha:";
            // 
            // lnkEsquecerSenha
            // 
            lnkEsquecerSenha.AutoSize = true;
            lnkEsquecerSenha.Font = new Font("Arial", 11.25F);
            lnkEsquecerSenha.Location = new Point(354, 243);
            lnkEsquecerSenha.Name = "lnkEsquecerSenha";
            lnkEsquecerSenha.Size = new Size(138, 17);
            lnkEsquecerSenha.TabIndex = 4;
            lnkEsquecerSenha.TabStop = true;
            lnkEsquecerSenha.Text = "Esqueceu a senha?";
            // 
            // btnEntrar
            // 
            btnEntrar.Font = new Font("Arial", 11.25F);
            btnEntrar.Location = new Point(363, 353);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(163, 40);
            btnEntrar.TabIndex = 5;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = true;
            // 
            // btnCriarCofre
            // 
            btnCriarCofre.Font = new Font("Arial", 11.25F);
            btnCriarCofre.Location = new Point(363, 399);
            btnCriarCofre.Name = "btnCriarCofre";
            btnCriarCofre.Size = new Size(163, 40);
            btnCriarCofre.TabIndex = 6;
            btnCriarCofre.Text = "Criar Cofre";
            btnCriarCofre.UseVisualStyleBackColor = true;
            // 
            // lblVersao
            // 
            lblVersao.AutoSize = true;
            lblVersao.Font = new Font("Arial", 11.25F);
            lblVersao.Location = new Point(811, 653);
            lblVersao.Name = "lblVersao";
            lblVersao.Size = new Size(93, 17);
            lblVersao.TabIndex = 7;
            lblVersao.Text = "Versão: 1.0.0";
            // 
            // btnSair
            // 
            btnSair.Font = new Font("Arial", 11.25F);
            btnSair.Location = new Point(363, 445);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(163, 40);
            btnSair.TabIndex = 8;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = true;
            // 
            // lblPassManager
            // 
            lblPassManager.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassManager.Location = new Point(12, 9);
            lblPassManager.Name = "lblPassManager";
            lblPassManager.Size = new Size(892, 35);
            lblPassManager.TabIndex = 9;
            lblPassManager.Text = "GhostPassManager";
            lblPassManager.TextAlign = ContentAlignment.TopCenter;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 680);
            Controls.Add(lblPassManager);
            Controls.Add(btnSair);
            Controls.Add(lblVersao);
            Controls.Add(btnCriarCofre);
            Controls.Add(btnEntrar);
            Controls.Add(lnkEsquecerSenha);
            Controls.Add(lblSenha);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(lblUsuario);
            Font = new Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmLogin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUsuario;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label lblSenha;
        private LinkLabel lnkEsquecerSenha;
        private Button btnEntrar;
        private Button btnCriarCofre;
        private Label lblVersao;
        private Button btnSair;
        private Label lblPassManager;
    }
}
