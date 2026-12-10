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
    public partial class CadastroLocal : CadastroBase
    {
        private readonly IBaseService<Local> _localService;
        private readonly IBaseService<Cliente> _clienteService;
        private List<LocalViewModel> _locais;

        public CadastroLocal(IBaseService<Local> localService, IBaseService<Cliente> clienteService)
        {
            _localService = localService;
            _clienteService = clienteService;
            InitializeComponent();
            CarregaCombos();
        }

        private void CarregaCombos()
        {
            cboCliente.ValueMember = "Id";
            cboCliente.DisplayMember = "Nome";
            cboCliente.DataSource = _clienteService.ReadAll<ClienteViewModel>().ToList();
        }

        private void PreencheObjeto(Local local)
        {
            local.Nome = txtNome.Text;
            local.Responsavel = txtResponsavel.Text;
            local.Rua = txtRua.Text;
            local.Bairro = txtBairro.Text;
            local.Referencia = txtReferencia.Text;
            local.Observacoes = txtObservacoes.Text;

            int.TryParse(txtNumero.Text, out int numero);
            local.Numero = numero;

            if (cboCliente.SelectedValue is int clienteId)
            {
                local.Cliente = _clienteService.ReadById<Cliente>(clienteId);
            }
        }

        private void PreencheTela(Local local)
        {
            txtNome.Text = local.Nome;
            txtResponsavel.Text = local.Responsavel;
            txtRua.Text = local.Rua;
            txtNumero.Text = local.Numero.ToString();
            txtBairro.Text = local.Bairro;
            txtReferencia.Text = local.Referencia;
            txtObservacoes.Text = local.Observacoes;

            if (local.Cliente is not null)
                cboCliente.SelectedValue = local.Cliente.Id;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var local = _localService.ReadById<Local>(id);
                    PreencheObjeto(local);
                    _localService.Update<Local, Local, LocalValidator>(local);
                }
                else
                {
                    var local = new Local();
                    PreencheObjeto(local);
                    _localService.Create<Local, Local, LocalValidator>(local);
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
                _localService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _locais = _localService.ReadAll<LocalViewModel>().ToList();
            dataGridViewConsulta.DataSource = _locais;

            if (dataGridViewConsulta.Columns["ClienteId"] is not null)
                dataGridViewConsulta.Columns["ClienteId"].Visible = false;

            if (dataGridViewConsulta.Columns["Nome"] is not null)
                dataGridViewConsulta.Columns["Nome"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var local = _localService.ReadById<Local>(id);

            txtId.Text = local.Id.ToString();
            PreencheTela(local);
        }
    }
}