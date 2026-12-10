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
    public partial class CadastroMaterial : CadastroBase
    {
        private readonly IBaseService<Material> _materialService;
        private List<MaterialViewModel> _materiais;

        public CadastroMaterial(IBaseService<Material> materialService)
        {
            _materialService = materialService;
            InitializeComponent();
        }

        private void PreencheObjeto(Material material)
        {
            material.TipoDeMaterial = txtTipoDeMaterial.Text;
            material.Nome = txtNome.Text;
            material.Especificacao = txtEspecificacao.Text;

            int.TryParse(txtQtdEstoque.Text, out int qtdEstoque);
            material.QtdEstoque = qtdEstoque;

            decimal.TryParse(txtValorCompra.Text, out decimal valorCompra);
            material.ValorCompra = valorCompra;

            decimal.TryParse(txtValorVenda.Text, out decimal valorVenda);
            material.ValorVenda = valorVenda;
        }

        private void PreencheTela(Material material)
        {
            txtTipoDeMaterial.Text = material.TipoDeMaterial;
            txtNome.Text = material.Nome;
            txtQtdEstoque.Text = material.QtdEstoque.ToString();
            txtValorCompra.Text = material.ValorCompra.ToString("N2");
            txtValorVenda.Text = material.ValorVenda.ToString("N2");
            txtEspecificacao.Text = material.Especificacao;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var material = _materialService.ReadById<Material>(id);
                    PreencheObjeto(material);
                    _materialService.Update<Material, Material, MaterialValidator>(material);
                }
                else
                {
                    var material = new Material();
                    PreencheObjeto(material);
                    _materialService.Create<Material, Material, MaterialValidator>(material);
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
                _materialService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _materiais = _materialService.ReadAll<MaterialViewModel>().ToList();
            dataGridViewConsulta.DataSource = _materiais;

            if (dataGridViewConsulta.Columns["Nome"] is not null)
                dataGridViewConsulta.Columns["Nome"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var material = _materialService.ReadById<Material>(id);

            txtId.Text = material.Id.ToString();
            PreencheTela(material);
        }
    }
}
