using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using ReaLTaiizor.Forms;
using ServicosApp.Cadastros;
using ServicosApp.Infra;

namespace ServicosApp
{
    public partial class FormPrincipal : MaterialForm
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void FormPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.ApplicationExitCall)
            {
                e.Cancel = true;
            }
        }

        private void ExibeFormulario<TFormulario>() where TFormulario : Form
        {
            var cad = ConfigureDI.ServiceProvider!.GetService<TFormulario>();
            if (cad != null && !cad.IsDisposed)
            {
                cad.MdiParent = this;
                cad.Show();
            }
            else
            {
                MessageBox.Show($"Não foi possível abrir o formulário {typeof(TFormulario).Name}.",
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroCliente>();
        }

        private void equipamentoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroEquipamento>();
        }

        private void localToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroLocal>();
        }

        private void materialToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroMaterial>();

        }

        private void ordemDeServiçoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroOrdemServico>();
        }

        private void prestadorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroPrestador>();
        }
    }
}