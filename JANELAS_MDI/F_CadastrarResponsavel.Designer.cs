namespace JANELAS_MDI
{
    partial class F_CadastrarResponsavel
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
            lblCadastrarAluno = new Label();
            btnCadastrar = new Button();
            label3 = new Label();
            panel1 = new Panel();
            txtDdd = new TextBox();
            txtTelefone = new TextBox();
            txtNome = new TextBox();
            txtCpf = new TextBox();
            label2 = new Label();
            label1 = new Label();
            lblCpf = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblCadastrarAluno
            // 
            lblCadastrarAluno.AutoSize = true;
            lblCadastrarAluno.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCadastrarAluno.Location = new Point(150, 23);
            lblCadastrarAluno.Name = "lblCadastrarAluno";
            lblCadastrarAluno.Size = new Size(303, 40);
            lblCadastrarAluno.TabIndex = 0;
            lblCadastrarAluno.Text = "Cadastrar Responsavel";
            lblCadastrarAluno.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(405, 136);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(122, 25);
            btnCadastrar.TabIndex = 19;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(150, 266);
            label3.Name = "label3";
            label3.Size = new Size(51, 15);
            label3.TabIndex = 18;
            label3.Text = "Telefone";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(lblCadastrarAluno);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(619, 78);
            panel1.TabIndex = 17;
            // 
            // txtDdd
            // 
            txtDdd.Location = new Point(57, 284);
            txtDdd.MaxLength = 2;
            txtDdd.Name = "txtDdd";
            txtDdd.Size = new Size(63, 23);
            txtDdd.TabIndex = 15;
            // 
            // txtTelefone
            // 
            txtTelefone.Location = new Point(150, 284);
            txtTelefone.MaxLength = 9;
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(127, 23);
            txtTelefone.TabIndex = 16;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(58, 207);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(219, 23);
            txtNome.TabIndex = 14;
            // 
            // txtCpf
            // 
            txtCpf.Location = new Point(58, 136);
            txtCpf.MaxLength = 11;
            txtCpf.Name = "txtCpf";
            txtCpf.Size = new Size(100, 23);
            txtCpf.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(58, 266);
            label2.Name = "label2";
            label2.Size = new Size(31, 15);
            label2.TabIndex = 12;
            label2.Text = "DDD";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(58, 189);
            label1.Name = "label1";
            label1.Size = new Size(96, 15);
            label1.TabIndex = 11;
            label1.Text = "Nome Completo";
            // 
            // lblCpf
            // 
            lblCpf.AutoSize = true;
            lblCpf.Location = new Point(57, 118);
            lblCpf.Name = "lblCpf";
            lblCpf.Size = new Size(28, 15);
            lblCpf.TabIndex = 10;
            lblCpf.Text = "CPF";
            // 
            // F_CadastrarResponsavel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(619, 364);
            Controls.Add(btnCadastrar);
            Controls.Add(label3);
            Controls.Add(panel1);
            Controls.Add(txtDdd);
            Controls.Add(txtTelefone);
            Controls.Add(txtNome);
            Controls.Add(txtCpf);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblCpf);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "F_CadastrarResponsavel";
            Text = "Cadastro do Responsavel";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCadastrarAluno;
        private Button btnCadastrar;
        private Label label3;
        private Panel panel1;
        private TextBox txtDdd;
        private TextBox txtTelefone;
        private TextBox txtNome;
        private TextBox txtCpf;
        private Label label2;
        private Label label1;
        private Label lblCpf;
    }
}