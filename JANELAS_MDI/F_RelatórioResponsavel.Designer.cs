namespace JANELAS_MDI
{
    partial class F_RelatórioResponsavel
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
            dtgResponsavel = new DataGridView();
            panel1 = new Panel();
            btnExibirDados = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dtgResponsavel).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dtgResponsavel
            // 
            dtgResponsavel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dtgResponsavel.BackgroundColor = Color.White;
            dtgResponsavel.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgResponsavel.Location = new Point(0, 161);
            dtgResponsavel.Name = "dtgResponsavel";
            dtgResponsavel.Size = new Size(800, 289);
            dtgResponsavel.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 74);
            panel1.TabIndex = 1;
            // 
            // btnExibirDados
            // 
            btnExibirDados.Location = new Point(50, 107);
            btnExibirDados.Name = "btnExibirDados";
            btnExibirDados.Size = new Size(120, 23);
            btnExibirDados.TabIndex = 2;
            btnExibirDados.Text = "Exibir Dados";
            btnExibirDados.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(254, 21);
            label1.Name = "label1";
            label1.Size = new Size(277, 37);
            label1.TabIndex = 0;
            label1.Text = "Relatório Responsavel";
            // 
            // F_RelatórioResponsavel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExibirDados);
            Controls.Add(panel1);
            Controls.Add(dtgResponsavel);
            Name = "F_RelatórioResponsavel";
            Text = "F_RelatórioResponsavel";
            ((System.ComponentModel.ISupportInitialize)dtgResponsavel).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dtgResponsavel;
        private Panel panel1;
        private Button btnExibirDados;
        private Label label1;
    }
}