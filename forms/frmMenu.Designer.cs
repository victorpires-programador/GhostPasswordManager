namespace GhostPasswordManager.forms
{
    partial class frmMenu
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
            components = new System.ComponentModel.Container();
            lblSair = new Label();
            lblMinimizar = new Label();
            lblPassManager = new Label();
            btnSair = new Button();
            lblVersao = new Label();
            btnCofre = new Button();
            btnBackup = new Button();
            btnGerador = new Button();
            btnConfig = new Button();
            label1 = new Label();
            toolTip1 = new ToolTip(components);
            SuspendLayout();
            // 
            // lblSair
            // 
            lblSair.BorderStyle = BorderStyle.Fixed3D;
            lblSair.Font = new Font("Arial", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSair.Location = new Point(756, 9);
            lblSair.Name = "lblSair";
            lblSair.Size = new Size(32, 24);
            lblSair.TabIndex = 23;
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
            lblMinimizar.TabIndex = 22;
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
            lblPassManager.TabIndex = 21;
            lblPassManager.Text = "👻 GhostPassManager";
            // 
            // btnSair
            // 
            btnSair.Font = new Font("Arial", 11.25F);
            btnSair.Location = new Point(321, 548);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(163, 40);
            btnSair.TabIndex = 20;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = true;
            btnSair.Click += btnSair_Click;
            // 
            // lblVersao
            // 
            lblVersao.AutoSize = true;
            lblVersao.Font = new Font("Arial", 11.25F);
            lblVersao.Location = new Point(695, 574);
            lblVersao.Name = "lblVersao";
            lblVersao.Size = new Size(93, 17);
            lblVersao.TabIndex = 19;
            lblVersao.Text = "Versão: 1.0.0";
            // 
            // btnCofre
            // 
            btnCofre.Font = new Font("Arial", 11.25F);
            btnCofre.Location = new Point(205, 218);
            btnCofre.Name = "btnCofre";
            btnCofre.Size = new Size(163, 40);
            btnCofre.TabIndex = 24;
            btnCofre.Text = "Meu Cofre";
            toolTip1.SetToolTip(btnCofre, "Visualize, cadastre, edite e gerencie suas credenciais.");
            btnCofre.UseVisualStyleBackColor = true;
            btnCofre.Click += btnCofre_Click;
            // 
            // btnBackup
            // 
            btnBackup.Font = new Font("Arial", 11.25F);
            btnBackup.Location = new Point(205, 275);
            btnBackup.Name = "btnBackup";
            btnBackup.Size = new Size(163, 40);
            btnBackup.TabIndex = 25;
            btnBackup.Text = "Backup";
            toolTip1.SetToolTip(btnBackup, "Realize backups de seus dados");
            btnBackup.UseVisualStyleBackColor = true;
            // 
            // btnGerador
            // 
            btnGerador.Font = new Font("Arial", 11.25F);
            btnGerador.Location = new Point(417, 218);
            btnGerador.Name = "btnGerador";
            btnGerador.Size = new Size(163, 40);
            btnGerador.TabIndex = 26;
            btnGerador.Text = "Geradores";
            toolTip1.SetToolTip(btnGerador, "Gere senhas seguras e usuários aleatórios.");
            btnGerador.UseVisualStyleBackColor = true;
            // 
            // btnConfig
            // 
            btnConfig.Font = new Font("Arial", 11.25F);
            btnConfig.Location = new Point(417, 275);
            btnConfig.Name = "btnConfig";
            btnConfig.Size = new Size(163, 40);
            btnConfig.TabIndex = 27;
            btnConfig.Text = "Configurações";
            toolTip1.SetToolTip(btnConfig, "Configure as opções de segurança do aplicativo.");
            btnConfig.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 11.25F);
            label1.Location = new Point(20, 44);
            label1.Name = "label1";
            label1.Size = new Size(225, 17);
            label1.TabIndex = 28;
            label1.Text = "Seu cofre pessoal de credenciais";
            // 
            // frmMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 600);
            Controls.Add(label1);
            Controls.Add(btnConfig);
            Controls.Add(btnGerador);
            Controls.Add(btnBackup);
            Controls.Add(btnCofre);
            Controls.Add(lblSair);
            Controls.Add(lblMinimizar);
            Controls.Add(lblPassManager);
            Controls.Add(btnSair);
            Controls.Add(lblVersao);
            Font = new Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmMenu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSair;
        private Label lblMinimizar;
        private Label lblPassManager;
        private Button btnSair;
        private Label lblVersao;
        private Button btnCofre;
        private Button btnBackup;
        private Button btnGerador;
        private Button btnConfig;
        private Label label1;
        private ToolTip toolTip1;
    }
}