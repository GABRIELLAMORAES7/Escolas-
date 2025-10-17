namespace JANELAS_MDI
{
    public partial class F_Principal : Form
    {
        public F_Principal()
        {
            InitializeComponent();
        }

        private void fecharProgramaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void tsbCadastrarResponsavel_Click(object sender, EventArgs e)
        {
            CadastrarResponsavel();
        }



        private void CadastrarAluno()
        {
            F_CadastrarAluno fca = new F_CadastrarAluno();
            fca.MdiParent = this;
            fca.Show();
        }

        private void CadastrarResponsavel()
        {
            F_CadastrarResponsavel fcr = new F_CadastrarResponsavel();
            fcr.MdiParent = this;
            fcr.Show();
        }

        private void GerarRelatorioresponsavel()
        {
            F_RelatórioResponsavel frr = new F_RelatórioResponsavel();
            frr.MdiParent = this;
            frr.Show();
        }

        private void tsbCadastrarAluno_Click(object sender, EventArgs e)
        {

            CadastrarAluno();
        }

        private void alunoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CadastrarResponsavel();
        }

        private void alunoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            CadastrarAluno();
        }

        private void responsavelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GerarRelatorioresponsavel();
        }
    }
}
