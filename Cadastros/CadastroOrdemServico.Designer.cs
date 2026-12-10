namespace ServicosApp.Cadastros
{
    partial class CadastroOrdemServico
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
            txtNumeroOS = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            dtpDataAbertura = new DateTimePicker();
            dtpDataConclusao = new DateTimePicker();
            cboStatus = new ReaLTaiizor.Controls.MaterialComboBox();
            chkUrgente = new ReaLTaiizor.Controls.MaterialCheckBox();
            txtObservacoesGerais = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            cboCliente = new ReaLTaiizor.Controls.MaterialComboBox();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(cboCliente);
            tabPageCadastro.Controls.Add(txtObservacoesGerais);
            tabPageCadastro.Controls.Add(chkUrgente);
            tabPageCadastro.Controls.Add(cboStatus);
            tabPageCadastro.Controls.Add(dtpDataConclusao);
            tabPageCadastro.Controls.Add(dtpDataAbertura);
            tabPageCadastro.Controls.Add(txtNumeroOS);
            tabPageCadastro.Size = new Size(786, 355);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(txtNumeroOS, 0);
            tabPageCadastro.Controls.SetChildIndex(dtpDataAbertura, 0);
            tabPageCadastro.Controls.SetChildIndex(dtpDataConclusao, 0);
            tabPageCadastro.Controls.SetChildIndex(cboStatus, 0);
            tabPageCadastro.Controls.SetChildIndex(chkUrgente, 0);
            tabPageCadastro.Controls.SetChildIndex(txtObservacoesGerais, 0);
            tabPageCadastro.Controls.SetChildIndex(cboCliente, 0);
            // 
            // tabControlCadastro
            // 
            tabControlCadastro.Size = new Size(794, 383);
            // 
            // txtId
            // 
            txtId.Enabled = false;
            // 
            // txtNumeroOS
            // 
            txtNumeroOS.AnimateReadOnly = false;
            txtNumeroOS.AutoCompleteMode = AutoCompleteMode.None;
            txtNumeroOS.AutoCompleteSource = AutoCompleteSource.None;
            txtNumeroOS.BackgroundImageLayout = ImageLayout.None;
            txtNumeroOS.CharacterCasing = CharacterCasing.Normal;
            txtNumeroOS.Depth = 0;
            txtNumeroOS.Font = new Font("Roboto", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtNumeroOS.HideSelection = true;
            txtNumeroOS.Hint = "Número da ordem de serviço";
            txtNumeroOS.LeadingIcon = null;
            txtNumeroOS.Location = new Point(102, 16);
            txtNumeroOS.MaxLength = 32767;
            txtNumeroOS.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtNumeroOS.Name = "txtNumeroOS";
            txtNumeroOS.PasswordChar = '\0';
            txtNumeroOS.PrefixSuffixText = null;
            txtNumeroOS.ReadOnly = false;
            txtNumeroOS.RightToLeft = RightToLeft.No;
            txtNumeroOS.SelectedText = "";
            txtNumeroOS.SelectionLength = 0;
            txtNumeroOS.SelectionStart = 0;
            txtNumeroOS.ShortcutsEnabled = true;
            txtNumeroOS.Size = new Size(230, 48);
            txtNumeroOS.TabIndex = 4;
            txtNumeroOS.TabStop = false;
            txtNumeroOS.TextAlign = HorizontalAlignment.Left;
            txtNumeroOS.TrailingIcon = null;
            txtNumeroOS.UseSystemPasswordChar = false;
            // 
            // dtpDataAbertura
            // 
            dtpDataAbertura.Location = new Point(18, 125);
            dtpDataAbertura.Name = "dtpDataAbertura";
            dtpDataAbertura.Size = new Size(406, 23);
            dtpDataAbertura.TabIndex = 6;
            // 
            // dtpDataConclusao
            // 
            dtpDataConclusao.Checked = false;
            dtpDataConclusao.Location = new Point(18, 154);
            dtpDataConclusao.Name = "dtpDataConclusao";
            dtpDataConclusao.ShowCheckBox = true;
            dtpDataConclusao.Size = new Size(406, 23);
            dtpDataConclusao.TabIndex = 7;
            // 
            // cboStatus
            // 
            cboStatus.AutoResize = false;
            cboStatus.BackColor = Color.FromArgb(255, 255, 255);
            cboStatus.Depth = 0;
            cboStatus.DrawMode = DrawMode.OwnerDrawVariable;
            cboStatus.DropDownHeight = 174;
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.DropDownWidth = 121;
            cboStatus.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboStatus.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboStatus.FormattingEnabled = true;
            cboStatus.Hint = "Status";
            cboStatus.IntegralHeight = false;
            cboStatus.ItemHeight = 43;
            cboStatus.Items.AddRange(new object[] { "Aberta", "Em andamento", "Concluída", "Cancelada" });
            cboStatus.Location = new Point(18, 183);
            cboStatus.MaxDropDownItems = 4;
            cboStatus.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(406, 49);
            cboStatus.StartIndex = 0;
            cboStatus.TabIndex = 8;
            // 
            // chkUrgente
            // 
            chkUrgente.AutoSize = true;
            chkUrgente.Depth = 0;
            chkUrgente.Location = new Point(335, 27);
            chkUrgente.Margin = new Padding(0);
            chkUrgente.MouseLocation = new Point(-1, -1);
            chkUrgente.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            chkUrgente.Name = "chkUrgente";
            chkUrgente.ReadOnly = false;
            chkUrgente.Ripple = true;
            chkUrgente.Size = new Size(89, 37);
            chkUrgente.TabIndex = 9;
            chkUrgente.Text = "Urgente";
            chkUrgente.UseAccentColor = false;
            chkUrgente.UseVisualStyleBackColor = true;
            // 
            // txtObservacoesGerais
            // 
            txtObservacoesGerais.AnimateReadOnly = false;
            txtObservacoesGerais.AutoCompleteMode = AutoCompleteMode.None;
            txtObservacoesGerais.AutoCompleteSource = AutoCompleteSource.None;
            txtObservacoesGerais.BackgroundImageLayout = ImageLayout.None;
            txtObservacoesGerais.CharacterCasing = CharacterCasing.Normal;
            txtObservacoesGerais.Depth = 0;
            txtObservacoesGerais.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtObservacoesGerais.HideSelection = true;
            txtObservacoesGerais.Hint = "Observações gerais";
            txtObservacoesGerais.LeadingIcon = null;
            txtObservacoesGerais.Location = new Point(18, 238);
            txtObservacoesGerais.MaxLength = 32767;
            txtObservacoesGerais.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtObservacoesGerais.Name = "txtObservacoesGerais";
            txtObservacoesGerais.PasswordChar = '\0';
            txtObservacoesGerais.PrefixSuffixText = null;
            txtObservacoesGerais.ReadOnly = false;
            txtObservacoesGerais.RightToLeft = RightToLeft.No;
            txtObservacoesGerais.SelectedText = "";
            txtObservacoesGerais.SelectionLength = 0;
            txtObservacoesGerais.SelectionStart = 0;
            txtObservacoesGerais.ShortcutsEnabled = true;
            txtObservacoesGerais.Size = new Size(406, 48);
            txtObservacoesGerais.TabIndex = 10;
            txtObservacoesGerais.TabStop = false;
            txtObservacoesGerais.TextAlign = HorizontalAlignment.Left;
            txtObservacoesGerais.TrailingIcon = null;
            txtObservacoesGerais.UseSystemPasswordChar = false;
            // 
            // cboCliente
            // 
            cboCliente.AutoResize = false;
            cboCliente.BackColor = Color.FromArgb(255, 255, 255);
            cboCliente.Depth = 0;
            cboCliente.DrawMode = DrawMode.OwnerDrawVariable;
            cboCliente.DropDownHeight = 174;
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.DropDownWidth = 121;
            cboCliente.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboCliente.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboCliente.FormattingEnabled = true;
            cboCliente.Hint = "Cliente";
            cboCliente.IntegralHeight = false;
            cboCliente.ItemHeight = 43;
            cboCliente.Location = new Point(18, 70);
            cboCliente.MaxDropDownItems = 4;
            cboCliente.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(406, 49);
            cboCliente.StartIndex = 0;
            cboCliente.TabIndex = 11;
            // 
            // CadastroOrdemServico
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Location = new Point(0, 0);
            Name = "CadastroOrdemServico";
            Text = "Cadastro de Ordem de Servico";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DateTimePicker dtpDataAbertura;
        private ReaLTaiizor.Controls.MaterialComboBox materialComboBox1;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNumeroOS;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtObservacoesGerais;
        private ReaLTaiizor.Controls.MaterialCheckBox chkUrgente;
        private ReaLTaiizor.Controls.MaterialComboBox cboStatus;
        private DateTimePicker dtpDataConclusao;
        private ReaLTaiizor.Controls.MaterialComboBox cboCliente;
    }
}