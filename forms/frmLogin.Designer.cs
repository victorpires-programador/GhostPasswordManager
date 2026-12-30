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
            txtUsuario = new TextBox();
            txtSenha = new TextBox();
            lblSenhaMestra = new Label();
            lnkEsquecerSenha = new LinkLabel();
            btnEntrar = new Button();
            btnCriarCofre = new Button();
            lblVersao = new Label();
            btnSair = new Button();
            lblPassManager = new Label();
            lblMinimizar = new Label();
            lblSair = new Label();
            SuspendLayout();
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Arial", 11.25F);
            lblUsuario.Location = new Point(293, 174);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(62, 17);
            lblUsuario.TabIndex = 0;
            lblUsuario.Text = "Usuário:";
            // 
            // txtUsuario
            // 
            txtUsuario.Font = new Font("Arial", 11.25F);
            txtUsuario.Location = new Point(361, 171);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(230, 25);
            txtUsuario.TabIndex = 1;
            // 
            // txtSenha
            // 
            txtSenha.Font = new Font("Arial", 11.25F);
            txtSenha.Location = new Point(361, 215);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(230, 25);
            txtSenha.TabIndex = 2;
            // 
            // lblSenhaMestra
            // 
            lblSenhaMestra.AutoSize = true;
            lblSenhaMestra.Font = new Font("Arial", 11.25F);
            lblSenhaMestra.Location = new Point(253, 218);
            lblSenhaMestra.Name = "lblSenhaMestra";
            lblSenhaMestra.Size = new Size(102, 17);
            lblSenhaMestra.TabIndex = 3;
            lblSenhaMestra.Text = "Senha Mestra:";
            // 
            // lnkEsquecerSenha
            // 
            lnkEsquecerSenha.AutoSize = true;
            lnkEsquecerSenha.Font = new Font("Arial", 11.25F);
            lnkEsquecerSenha.Location = new Point(361, 243);
            lnkEsquecerSenha.Name = "lnkEsquecerSenha";
            lnkEsquecerSenha.Size = new Size(138, 17);
            lnkEsquecerSenha.TabIndex = 4;
            lnkEsquecerSenha.TabStop = true;
            lnkEsquecerSenha.Text = "Esqueceu a senha?";
            // 
            // btnEntrar
            // 
            btnEntrar.Font = new Font("Arial", 11.25F);
            btnEntrar.Location = new Point(370, 353);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(163, 40);
            btnEntrar.TabIndex = 5;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = true;
            // 
            // btnCriarCofre
            // 
            btnCriarCofre.Font = new Font("Arial", 11.25F);
            btnCriarCofre.Location = new Point(370, 399);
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
            btnSair.Location = new Point(370, 445);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(163, 40);
            btnSair.TabIndex = 8;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = true;
            btnSair.Click += BtnSair_Click;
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
            // lblMinimizar
            // 
            lblMinimizar.BorderStyle = BorderStyle.Fixed3D;
            lblMinimizar.Font = new Font("Arial", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMinimizar.Location = new Point(837, 9);
            lblMinimizar.Name = "lblMinimizar";
            lblMinimizar.Size = new Size(32, 24);
            lblMinimizar.TabIndex = 10;
            lblMinimizar.Text = "-";
            lblMinimizar.TextAlign = ContentAlignment.TopCenter;
            lblMinimizar.Click += lblMinimizar_Click;
            // 
            // lblSair
            // 
            lblSair.BorderStyle = BorderStyle.Fixed3D;
            lblSair.Font = new Font("Arial", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSair.Location = new Point(875, 9);
            lblSair.Name = "lblSair";
            lblSair.Size = new Size(32, 24);
            lblSair.TabIndex = 11;
            lblSair.Text = "×";
            lblSair.TextAlign = ContentAlignment.TopCenter;
            lblSair.Click += lblSair_Click;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 680);
            Controls.Add(lblSair);
            Controls.Add(lblMinimizar);
            Controls.Add(lblPassManager);
            Controls.Add(btnSair);
            Controls.Add(lblVersao);
            Controls.Add(btnCriarCofre);
            Controls.Add(btnEntrar);
            Controls.Add(lnkEsquecerSenha);
            Controls.Add(lblSenhaMestra);
            Controls.Add(txtSenha);
            Controls.Add(txtUsuario);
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
        private TextBox txtUsuario;
        private TextBox txtSenha;
        private Label lblSenhaMestra;
        private LinkLabel lnkEsquecerSenha;
        private Button btnEntrar;
        private Button btnCriarCofre;
        private Label lblVersao;
        private Button btnSair;
        private Label lblPassManager;
        private Label lblMinimizar;
        private Label lblSair;

        public EventHandler btnSair_Click { get; private set; }
    }
}
