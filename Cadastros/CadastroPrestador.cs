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
    public partial class CadastroPrestador : CadastroBase
    {
        private readonly IBaseService<Prestador> _prestadorService;
        private List<PrestadorViewModel> _prestadores;

        public CadastroPrestador(IBaseService<Prestador> prestadorService)
        {
            _prestadorService = prestadorService;
            InitializeComponent();
        }

        private void PreencheObjeto(Prestador prestador)
        {
            prestador.Nome = txtNome.Text;
            prestador.CpfCnpj = txtCpfCnpj.Text;
            prestador.Telefone = txtTelefone.Text;
            prestador.Email = txtEmail.Text;
        }

        private void PreencheTela(Prestador prestador)
        {
            txtNome.Text = prestador.Nome;
            txtCpfCnpj.Text = prestador.CpfCnpj;
            txtTelefone.Text = prestador.Telefone;
            txtEmail.Text = prestador.Email;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var prestador = _prestadorService.ReadById<Prestador>(id);
                    PreencheObjeto(prestador);
                    _prestadorService.Update<Prestador, Prestador, PrestadorValidator>(prestador);
                }
                else
                {
                    var prestador = new Prestador();
                    PreencheObjeto(prestador);
                    _prestadorService.Create<Prestador, Prestador, PrestadorValidator>(prestador);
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
                _prestadorService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _prestadores = _prestadorService.ReadAll<PrestadorViewModel>().ToList();
            dataGridViewConsulta.DataSource = _prestadores;

            if (dataGridViewConsulta.Columns["Nome"] is not null)
                dataGridViewConsulta.Columns["Nome"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var prestador = _prestadorService.ReadById<Prestador>(id);

            txtId.Text = prestador.Id.ToString();
            PreencheTela(prestador);
        }
    }
}
