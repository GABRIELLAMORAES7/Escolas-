namespace JANELAS_MDI
{
    partial class F_CadastrarAluno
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
            lblMatricula = new Label();
            label1 = new Label();
            label2 = new Label();
            txtMatricula = new TextBox();
            txtNome = new TextBox();
            txtCpfResponsavel = new TextBox();
            panel1 = new Panel();
            txtCurso = new TextBox();
            label3 = new Label();
            btnCadastrar = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblCadastrarAluno
            // 
            lblCadastrarAluno.AutoSize = true;
            lblCadastrarAluno.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCadastrarAluno.Location = new Point(204, 21);
            lblCadastrarAluno.Name = "lblCadastrarAluno";
            lblCadastrarAluno.Size = new Size(222, 40);
            lblCadastrarAluno.TabIndex = 0;
            lblCadastrarAluno.Text = "Cadastrar Aluno";
            lblCadastrarAluno.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMatricula
            // 
            lblMatricula.AutoSize = true;
            lblMatricula.Location = new Point(79, 106);
            lblMatricula.Name = "lblMatricula";
            lblMatricula.Size = new Size(57, 15);
            lblMatricula.TabIndex = 1;
            lblMatricula.Text = "Matricula";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(79, 173);
            label1.Name = "label1";
            label1.Size = new Size(96, 15);
            label1.TabIndex = 2;
            label1.Text = "Nome Completo";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(79, 234);
            label2.Name = "label2";
            label2.Size = new Size(38, 15);
            label2.TabIndex = 3;
            label2.Text = "Curso";
            // 
            // txtMatricula
            // 
            txtMatricula.Location = new Point(79, 133);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(100, 23);
            txtMatricula.TabIndex = 4;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(79, 191);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(219, 23);
            txtNome.TabIndex = 5;
            // 
            // txtCpfResponsavel
            // 
            txtCpfResponsavel.Location = new Point(370, 252);
            txtCpfResponsavel.MaxLength = 11;
            txtCpfResponsavel.Name = "txtCpfResponsavel";
            txtCpfResponsavel.Size = new Size(176, 23);
            txtCpfResponsavel.TabIndex = 6;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(lblCadastrarAluno);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(619, 78);
            panel1.TabIndex = 7;
            // 
            // txtCurso
            // 
            txtCurso.Location = new Point(78, 252);
            txtCurso.Name = "txtCurso";
            txtCurso.Size = new Size(220, 23);
            txtCurso.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(370, 234);
            label3.Name = "label3";
            label3.Size = new Size(113, 15);
            label3.TabIndex = 8;
            label3.Text = "CPF do Responsavel";
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(399, 133);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(122, 25);
            btnCadastrar.TabIndex = 9;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            // 
            // F_CadastrarAluno
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(619, 364);
            Controls.Add(btnCadastrar);
            Controls.Add(label3);
            Controls.Add(panel1);
            Controls.Add(txtCurso);
            Controls.Add(txtCpfResponsavel);
            Controls.Add(txtNome);
            Controls.Add(txtMatricula);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblMatricula);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "F_CadastrarAluno";
            Text = "Cadastro do Responsavel";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCadastrarAluno;
        private Label lblMatricula;
        private Label label1;
        private Label label2;
        private TextBox txtMatricula;
        private TextBox txtNome;
        private TextBox txtCpfResponsavel;
        private Panel panel1;
        private TextBox txtCurso;
        private Label label3;
        private Button btnCadastrar;
    }
}