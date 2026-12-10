namespace ServicosApp.Cadastros
{
    partial class CadastroEquipamento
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
            cboLocal = new ReaLTaiizor.Controls.MaterialComboBox();
            txtTipo = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtIdentificacao = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtNumeroPatrimonio = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtNumeroSerie = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            cboStatus = new ReaLTaiizor.Controls.MaterialComboBox();
            txtObservacoes = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(txtObservacoes);
            tabPageCadastro.Controls.Add(cboStatus);
            tabPageCadastro.Controls.Add(txtNumeroSerie);
            tabPageCadastro.Controls.Add(txtNumeroPatrimonio);
            tabPageCadastro.Controls.Add(txtIdentificacao);
            tabPageCadastro.Controls.Add(txtTipo);
            tabPageCadastro.Controls.Add(cboLocal);
            tabPageCadastro.Size = new Size(786, 355);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(cboLocal, 0);
            tabPageCadastro.Controls.SetChildIndex(txtTipo, 0);
            tabPageCadastro.Controls.SetChildIndex(txtIdentificacao, 0);
            tabPageCadastro.Controls.SetChildIndex(txtNumeroPatrimonio, 0);
            tabPageCadastro.Controls.SetChildIndex(txtNumeroSerie, 0);
            tabPageCadastro.Controls.SetChildIndex(cboStatus, 0);
            tabPageCadastro.Controls.SetChildIndex(txtObservacoes, 0);
            // 
            // tabControlCadastro
            // 
            tabControlCadastro.Size = new Size(794, 383);
            // 
            // txtId
            // 
            txtId.Enabled = false;
            // 
            // cboLocal
            // 
            cboLocal.AutoResize = false;
            cboLocal.BackColor = Color.FromArgb(255, 255, 255);
            cboLocal.Depth = 0;
            cboLocal.DrawMode = DrawMode.OwnerDrawVariable;
            cboLocal.DropDownHeight = 174;
            cboLocal.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocal.DropDownWidth = 121;
            cboLocal.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboLocal.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboLocal.FormattingEnabled = true;
            cboLocal.Hint = "Local";
            cboLocal.IntegralHeight = false;
            cboLocal.ItemHeight = 43;
            cboLocal.Location = new Point(357, 15);
            cboLocal.MaxDropDownItems = 4;
            cboLocal.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboLocal.Name = "cboLocal";
            cboLocal.Size = new Size(333, 49);
            cboLocal.StartIndex = 0;
            cboLocal.TabIndex = 4;
            // 
            // txtTipo
            // 
            txtTipo.AnimateReadOnly = false;
            txtTipo.AutoCompleteMode = AutoCompleteMode.None;
            txtTipo.AutoCompleteSource = AutoCompleteSource.None;
            txtTipo.BackgroundImageLayout = ImageLayout.None;
            txtTipo.CharacterCasing = CharacterCasing.Normal;
            txtTipo.Depth = 0;
            txtTipo.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtTipo.HideSelection = true;
            txtTipo.Hint = "Tipo";
            txtTipo.LeadingIcon = null;
            txtTipo.Location = new Point(18, 70);
            txtTipo.MaxLength = 32767;
            txtTipo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtTipo.Name = "txtTipo";
            txtTipo.PasswordChar = '\0';
            txtTipo.PrefixSuffixText = null;
            txtTipo.ReadOnly = false;
            txtTipo.RightToLeft = RightToLeft.No;
            txtTipo.SelectedText = "";
            txtTipo.SelectionLength = 0;
            txtTipo.SelectionStart = 0;
            txtTipo.ShortcutsEnabled = true;
            txtTipo.Size = new Size(333, 48);
            txtTipo.TabIndex = 5;
            txtTipo.TabStop = false;
            txtTipo.TextAlign = HorizontalAlignment.Left;
            txtTipo.TrailingIcon = null;
            txtTipo.UseSystemPasswordChar = false;
            // 
            // txtIdentificacao
            // 
            txtIdentificacao.AnimateReadOnly = false;
            txtIdentificacao.AutoCompleteMode = AutoCompleteMode.None;
            txtIdentificacao.AutoCompleteSource = AutoCompleteSource.None;
            txtIdentificacao.BackgroundImageLayout = ImageLayout.None;
            txtIdentificacao.CharacterCasing = CharacterCasing.Normal;
            txtIdentificacao.Depth = 0;
            txtIdentificacao.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtIdentificacao.HideSelection = true;
            txtIdentificacao.Hint = "Identificação";
            txtIdentificacao.LeadingIcon = null;
            txtIdentificacao.Location = new Point(357, 70);
            txtIdentificacao.MaxLength = 32767;
            txtIdentificacao.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtIdentificacao.Name = "txtIdentificacao";
            txtIdentificacao.PasswordChar = '\0';
            txtIdentificacao.PrefixSuffixText = null;
            txtIdentificacao.ReadOnly = false;
            txtIdentificacao.RightToLeft = RightToLeft.No;
            txtIdentificacao.SelectedText = "";
            txtIdentificacao.SelectionLength = 0;
            txtIdentificacao.SelectionStart = 0;
            txtIdentificacao.ShortcutsEnabled = true;
            txtIdentificacao.Size = new Size(333, 48);
            txtIdentificacao.TabIndex = 6;
            txtIdentificacao.TabStop = false;
            txtIdentificacao.TextAlign = HorizontalAlignment.Left;
            txtIdentificacao.TrailingIcon = null;
            txtIdentificacao.UseSystemPasswordChar = false;
            // 
            // txtNumeroPatrimonio
            // 
            txtNumeroPatrimonio.AnimateReadOnly = false;
            txtNumeroPatrimonio.AutoCompleteMode = AutoCompleteMode.None;
            txtNumeroPatrimonio.AutoCompleteSource = AutoCompleteSource.None;
            txtNumeroPatrimonio.BackgroundImageLayout = ImageLayout.None;
            txtNumeroPatrimonio.CharacterCasing = CharacterCasing.Normal;
            txtNumeroPatrimonio.Depth = 0;
            txtNumeroPatrimonio.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtNumeroPatrimonio.HideSelection = true;
            txtNumeroPatrimonio.Hint = "Número do patrimônio";
            txtNumeroPatrimonio.LeadingIcon = null;
            txtNumeroPatrimonio.Location = new Point(18, 124);
            txtNumeroPatrimonio.MaxLength = 32767;
            txtNumeroPatrimonio.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtNumeroPatrimonio.Name = "txtNumeroPatrimonio";
            txtNumeroPatrimonio.PasswordChar = '\0';
            txtNumeroPatrimonio.PrefixSuffixText = null;
            txtNumeroPatrimonio.ReadOnly = false;
            txtNumeroPatrimonio.RightToLeft = RightToLeft.No;
            txtNumeroPatrimonio.SelectedText = "";
            txtNumeroPatrimonio.SelectionLength = 0;
            txtNumeroPatrimonio.SelectionStart = 0;
            txtNumeroPatrimonio.ShortcutsEnabled = true;
            txtNumeroPatrimonio.Size = new Size(333, 48);
            txtNumeroPatrimonio.TabIndex = 7;
            txtNumeroPatrimonio.TabStop = false;
            txtNumeroPatrimonio.TextAlign = HorizontalAlignment.Left;
            txtNumeroPatrimonio.TrailingIcon = null;
            txtNumeroPatrimonio.UseSystemPasswordChar = false;
            // 
            // txtNumeroSerie
            // 
            txtNumeroSerie.AnimateReadOnly = false;
            txtNumeroSerie.AutoCompleteMode = AutoCompleteMode.None;
            txtNumeroSerie.AutoCompleteSource = AutoCompleteSource.None;
            txtNumeroSerie.BackgroundImageLayout = ImageLayout.None;
            txtNumeroSerie.CharacterCasing = CharacterCasing.Normal;
            txtNumeroSerie.Depth = 0;
            txtNumeroSerie.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtNumeroSerie.HideSelection = true;
            txtNumeroSerie.Hint = "Número de série";
            txtNumeroSerie.LeadingIcon = null;
            txtNumeroSerie.Location = new Point(357, 124);
            txtNumeroSerie.MaxLength = 32767;
            txtNumeroSerie.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtNumeroSerie.Name = "txtNumeroSerie";
            txtNumeroSerie.PasswordChar = '\0';
            txtNumeroSerie.PrefixSuffixText = null;
            txtNumeroSerie.ReadOnly = false;
            txtNumeroSerie.RightToLeft = RightToLeft.No;
            txtNumeroSerie.SelectedText = "";
            txtNumeroSerie.SelectionLength = 0;
            txtNumeroSerie.SelectionStart = 0;
            txtNumeroSerie.ShortcutsEnabled = true;
            txtNumeroSerie.Size = new Size(333, 48);
            txtNumeroSerie.TabIndex = 8;
            txtNumeroSerie.TabStop = false;
            txtNumeroSerie.TextAlign = HorizontalAlignment.Left;
            txtNumeroSerie.TrailingIcon = null;
            txtNumeroSerie.UseSystemPasswordChar = false;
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
            cboStatus.Items.AddRange(new object[] { "Ativo", "Em manutenção", "Inativo" });
            cboStatus.Location = new Point(18, 177);
            cboStatus.MaxDropDownItems = 4;
            cboStatus.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(333, 49);
            cboStatus.StartIndex = 0;
            cboStatus.TabIndex = 10;
            // 
            // txtObservacoes
            // 
            txtObservacoes.AnimateReadOnly = false;
            txtObservacoes.AutoCompleteMode = AutoCompleteMode.None;
            txtObservacoes.AutoCompleteSource = AutoCompleteSource.None;
            txtObservacoes.BackgroundImageLayout = ImageLayout.None;
            txtObservacoes.CharacterCasing = CharacterCasing.Normal;
            txtObservacoes.Depth = 0;
            txtObservacoes.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtObservacoes.HideSelection = true;
            txtObservacoes.Hint = "Observações";
            txtObservacoes.LeadingIcon = null;
            txtObservacoes.Location = new Point(18, 232);
            txtObservacoes.MaxLength = 32767;
            txtObservacoes.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtObservacoes.Name = "txtObservacoes";
            txtObservacoes.PasswordChar = '\0';
            txtObservacoes.PrefixSuffixText = null;
            txtObservacoes.ReadOnly = false;
            txtObservacoes.RightToLeft = RightToLeft.No;
            txtObservacoes.SelectedText = "";
            txtObservacoes.SelectionLength = 0;
            txtObservacoes.SelectionStart = 0;
            txtObservacoes.ShortcutsEnabled = true;
            txtObservacoes.Size = new Size(672, 48);
            txtObservacoes.TabIndex = 11;
            txtObservacoes.TabStop = false;
            txtObservacoes.TextAlign = HorizontalAlignment.Left;
            txtObservacoes.TrailingIcon = null;
            txtObservacoes.UseSystemPasswordChar = false;
            // 
            // CadastroEquipamento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Location = new Point(0, 0);
            Name = "CadastroEquipamento";
            Text = "Cadastro de Equipamento";
            tabPageCadastro.ResumeLayout(false);
            tabControlCadastro.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtObservacoes;
        private ReaLTaiizor.Controls.MaterialComboBox cboStatus;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNumeroSerie;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNumeroPatrimonio;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtIdentificacao;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtTipo;
        private ReaLTaiizor.Controls.MaterialComboBox cboLocal;
    }
}