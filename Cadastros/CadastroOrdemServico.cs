using ServicosApp.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ServicosApp.Models;
using ServicosDomain;
using ServicosService.Base;
using ServicosService.Validators;

namespace ServicosApp.Cadastros
{
    public partial class CadastroOrdemServico : CadastroBase
    {
        private readonly IBaseService<OrdemServico> _osService;
        private readonly IBaseService<Cliente> _clienteService;
        private List<OrdemServicoViewModel> _ordens;

        public CadastroOrdemServico(IBaseService<OrdemServico> osService, IBaseService<Cliente> clienteService)
        {
            _osService = osService;
            _clienteService = clienteService;
            InitializeComponent();
            CarregaCombos();
        }

        private void CarregaCombos()
        {
            cboCliente.ValueMember = "Id";
            cboCliente.DisplayMember = "Nome";
            cboCliente.DataSource = _clienteService.ReadAll<ClienteViewModel>().ToList();

            if (cboStatus.Items.Count > 0 && cboStatus.SelectedIndex < 0)
                cboStatus.SelectedIndex = 0;
        }

        private void PreencheObjeto(OrdemServico os)
        {
            int.TryParse(txtNumeroOS.Text, out int numeroOS);
            os.NumeroOS = numeroOS;

            os.DataAbertura = dtpDataAbertura.Value;
            os.DataConclusao = dtpDataConclusao.Checked ? dtpDataConclusao.Value : null;
            os.Urgente = chkUrgente.Checked;
            os.Status = cboStatus.Text;
            os.ObservacoesGerais = txtObservacoesGerais.Text;

            if (cboCliente.SelectedValue is int clienteId)
            {
                os.Cliente = _clienteService.ReadById<Cliente>(clienteId);
            }
        }

        private void PreencheTela(OrdemServico os)
        {
            txtNumeroOS.Text = os.NumeroOS.ToString();
            dtpDataAbertura.Value = os.DataAbertura;

            if (os.DataConclusao.HasValue)
            {
                dtpDataConclusao.Checked = true;
                dtpDataConclusao.Value = os.DataConclusao.Value;
            }
            else
            {
                dtpDataConclusao.Checked = false;
            }

            chkUrgente.Checked = os.Urgente;
            cboStatus.Text = os.Status;
            txtObservacoesGerais.Text = os.ObservacoesGerais;

            if (os.Cliente is not null)
                cboCliente.SelectedValue = os.Cliente.Id;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var os = _osService.ReadById<OrdemServico>(id);
                    PreencheObjeto(os);
                    _osService.Update<OrdemServico, OrdemServico, OrdemServicoValidator>(os);
                }
                else
                {
                    var os = new OrdemServico();
                    PreencheObjeto(os);
                    _osService.Create<OrdemServico, OrdemServico, OrdemServicoValidator>(os);
                }

                tabControlCadastro.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void Deletar(int id)
        {
            try
            {
                _osService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _ordens = _osService.ReadAll<OrdemServicoViewModel>().ToList();
            dataGridViewConsulta.DataSource = _ordens;

            if (dataGridViewConsulta.Columns["ClienteId"] is not null)
                dataGridViewConsulta.Columns["ClienteId"].Visible = false;

            if (dataGridViewConsulta.Columns["ClienteNome"] is not null)
                dataGridViewConsulta.Columns["ClienteNome"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var os = _osService.ReadById<OrdemServico>(id);

            txtId.Text = os.Id.ToString();
            PreencheTela(os);
        }
    }
}
