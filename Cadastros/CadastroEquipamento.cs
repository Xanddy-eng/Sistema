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
    public partial class CadastroEquipamento : CadastroBase
    {
        private readonly IBaseService<Equipamento> _equipamentoService;
        private readonly IBaseService<Local> _localService;
        private List<EquipamentoViewModel> _equipamentos;

        public CadastroEquipamento(IBaseService<Equipamento> equipamentoService, IBaseService<Local> localService)
        {
            _equipamentoService = equipamentoService;
            _localService = localService;
            InitializeComponent();
            CarregaCombos();
        }

        private void CarregaCombos()
        {
            cboLocal.ValueMember = "Id";
            cboLocal.DisplayMember = "Nome";
            cboLocal.DataSource = _localService.ReadAll<LocalViewModel>().ToList();

            if (cboStatus.Items.Count > 0 && cboStatus.SelectedIndex < 0)
                cboStatus.SelectedIndex = 0;
        }

        private void PreencheObjeto(Equipamento equipamento)
        {
            equipamento.Tipo = txtTipo.Text;
            equipamento.Identificacao = txtIdentificacao.Text;
            equipamento.NumeroSerie = txtNumeroSerie.Text;
            equipamento.Status = cboStatus.Text;
            equipamento.Observacoes = txtObservacoes.Text;

            int.TryParse(txtNumeroPatrimonio.Text, out int patrimonio);
            equipamento.NumeroPatrimonio = patrimonio;

            if (cboLocal.SelectedValue is int localId)
            {
                equipamento.Local = _localService.ReadById<Local>(localId);
            }
        }

        private void PreencheTela(Equipamento equipamento)
        {
            txtTipo.Text = equipamento.Tipo;
            txtIdentificacao.Text = equipamento.Identificacao;
            txtNumeroPatrimonio.Text = equipamento.NumeroPatrimonio.ToString();
            txtNumeroSerie.Text = equipamento.NumeroSerie;
            cboStatus.Text = equipamento.Status;
            txtObservacoes.Text = equipamento.Observacoes;

            if (equipamento.Local is not null)
                cboLocal.SelectedValue = equipamento.Local.Id;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var equipamento = _equipamentoService.ReadById<Equipamento>(id);
                    PreencheObjeto(equipamento);
                    _equipamentoService.Update<Equipamento, Equipamento, EquipamentoValidator>(equipamento);
                }
                else
                {
                    var equipamento = new Equipamento();
                    PreencheObjeto(equipamento);
                    _equipamentoService.Create<Equipamento, Equipamento, EquipamentoValidator>(equipamento);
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
                _equipamentoService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _equipamentos = _equipamentoService.ReadAll<EquipamentoViewModel>().ToList();
            dataGridViewConsulta.DataSource = _equipamentos;

            if (dataGridViewConsulta.Columns["LocalId"] is not null)
                dataGridViewConsulta.Columns["LocalId"].Visible = false;

            if (dataGridViewConsulta.Columns["Identificacao"] is not null)
                dataGridViewConsulta.Columns["Identificacao"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var equipamento = _equipamentoService.ReadById<Equipamento>(id);

            txtId.Text = equipamento.Id.ToString();
            PreencheTela(equipamento);
        }
    }
}
