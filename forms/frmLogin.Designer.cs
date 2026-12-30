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
            lblPassManager = new Label();
            lblMinimizar = new Label();
            lblSair = new Label();
            btnSair = new Button();
            SuspendLayout();
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Arial", 11.25F);
            lblUsuario.Location = new Point(250, 173);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(62, 17);
            lblUsuario.TabIndex = 0;
            lblUsuario.Text = "Usuário:";
            // 
            // txtUsuario
            // 
            txtUsuario.Font = new Font("Arial", 11.25F);
            txtUsuario.Location = new Point(318, 170);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(230, 25);
            txtUsuario.TabIndex = 1;
            // 
            // txtSenha
            // 
            txtSenha.Font = new Font("Arial", 11.25F);
            txtSenha.Location = new Point(318, 214);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(230, 25);
            txtSenha.TabIndex = 2;
            // 
            // lblSenhaMestra
            // 
            lblSenhaMestra.AutoSize = true;
            lblSenhaMestra.Font = new Font("Arial", 11.25F);
            lblSenhaMestra.Location = new Point(210, 217);
            lblSenhaMestra.Name = "lblSenhaMestra";
            lblSenhaMestra.Size = new Size(102, 17);
            lblSenhaMestra.TabIndex = 3;
            lblSenhaMestra.Text = "Senha Mestra:";
            // 
            // lnkEsquecerSenha
            // 
            lnkEsquecerSenha.AutoSize = true;
            lnkEsquecerSenha.Font = new Font("Arial", 11.25F);
            lnkEsquecerSenha.Location = new Point(318, 242);
            lnkEsquecerSenha.Name = "lnkEsquecerSenha";
            lnkEsquecerSenha.Size = new Size(138, 17);
            lnkEsquecerSenha.TabIndex = 4;
            lnkEsquecerSenha.TabStop = true;
            lnkEsquecerSenha.Text = "Esqueceu a senha?";
            // 
            // btnEntrar
            // 
            btnEntrar.Font = new Font("Arial", 11.25F);
            btnEntrar.Location = new Point(327, 352);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(163, 40);
            btnEntrar.TabIndex = 5;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = true;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // btnCriarCofre
            // 
            btnCriarCofre.Font = new Font("Arial", 11.25F);
            btnCriarCofre.Location = new Point(327, 398);
            btnCriarCofre.Name = "btnCriarCofre";
            btnCriarCofre.Size = new Size(163, 40);
            btnCriarCofre.TabIndex = 6;
            btnCriarCofre.Text = "Criar Cofre";
            btnCriarCofre.UseVisualStyleBackColor = true;
            btnCriarCofre.Click += btnCriarCofre_Click;
            // 
            // lblVersao
            // 
            lblVersao.AutoSize = true;
            lblVersao.Font = new Font("Arial", 11.25F);
            lblVersao.Location = new Point(695, 574);
            lblVersao.Name = "lblVersao";
            lblVersao.Size = new Size(93, 17);
            lblVersao.TabIndex = 7;
            lblVersao.Text = "Versão: 1.0.0";
            // 
            // lblPassManager
            // 
            lblPassManager.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassManager.Location = new Point(12, 9);
            lblPassManager.Name = "lblPassManager";
            lblPassManager.Size = new Size(776, 35);
            lblPassManager.TabIndex = 9;
            lblPassManager.Text = "👻 GhostPassManager";
            lblPassManager.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblMinimizar
            // 
            lblMinimizar.BorderStyle = BorderStyle.Fixed3D;
            lblMinimizar.Font = new Font("Arial", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMinimizar.Location = new Point(718, 9);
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
            lblSair.Location = new Point(756, 9);
            lblSair.Name = "lblSair";
            lblSair.Size = new Size(32, 24);
            lblSair.TabIndex = 11;
            lblSair.Text = "×";
            lblSair.TextAlign = ContentAlignment.TopCenter;
            lblSair.Click += lblSair_Click;
            // 
            // btnSair
            // 
            btnSair.Font = new Font("Arial", 11.25F);
            btnSair.Location = new Point(327, 548);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(163, 40);
            btnSair.TabIndex = 21;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = true;
            btnSair.Click += btnSair_Click_1;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 600);
            Controls.Add(btnSair);
            Controls.Add(lblSair);
            Controls.Add(lblMinimizar);
            Controls.Add(lblPassManager);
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
        private Label lblPassManager;
        private Label lblMinimizar;
        private Label lblSair;
        private Button btnSair;

        public EventHandler btnSair_Click { get; private set; }
    }
}
