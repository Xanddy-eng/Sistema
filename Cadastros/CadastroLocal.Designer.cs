namespace ServicosApp.Cadastros
{
    partial class CadastroLocal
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
            cboCliente = new ReaLTaiizor.Controls.MaterialComboBox();
            txtNome = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtResponsavel = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtRua = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtNumero = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtBairro = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtReferencia = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtObservacoes = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(txtObservacoes);
            tabPageCadastro.Controls.Add(txtReferencia);
            tabPageCadastro.Controls.Add(txtBairro);
            tabPageCadastro.Controls.Add(txtNumero);
            tabPageCadastro.Controls.Add(txtRua);
            tabPageCadastro.Controls.Add(txtResponsavel);
            tabPageCadastro.Controls.Add(txtNome);
            tabPageCadastro.Controls.Add(cboCliente);
            tabPageCadastro.Size = new Size(786, 355);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(cboCliente, 0);
            tabPageCadastro.Controls.SetChildIndex(txtNome, 0);
            tabPageCadastro.Controls.SetChildIndex(txtResponsavel, 0);
            tabPageCadastro.Controls.SetChildIndex(txtRua, 0);
            tabPageCadastro.Controls.SetChildIndex(txtNumero, 0);
            tabPageCadastro.Controls.SetChildIndex(txtBairro, 0);
            tabPageCadastro.Controls.SetChildIndex(txtReferencia, 0);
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
            cboCliente.IntegralHeight = false;
            cboCliente.ItemHeight = 43;
            cboCliente.Location = new Point(102, 15);
            cboCliente.MaxDropDownItems = 4;
            cboCliente.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(261, 49);
            cboCliente.StartIndex = 0;
            cboCliente.TabIndex = 4;
            // 
            // txtNome
            // 
            txtNome.AnimateReadOnly = false;
            txtNome.AutoCompleteMode = AutoCompleteMode.None;
            txtNome.AutoCompleteSource = AutoCompleteSource.None;
            txtNome.BackgroundImageLayout = ImageLayout.None;
            txtNome.CharacterCasing = CharacterCasing.Normal;
            txtNome.Depth = 0;
            txtNome.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtNome.HideSelection = true;
            txtNome.Hint = "Nome";
            txtNome.LeadingIcon = null;
            txtNome.Location = new Point(18, 70);
            txtNome.MaxLength = 32767;
            txtNome.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtNome.Name = "txtNome";
            txtNome.PasswordChar = '\0';
            txtNome.PrefixSuffixText = null;
            txtNome.ReadOnly = false;
            txtNome.RightToLeft = RightToLeft.No;
            txtNome.SelectedText = "";
            txtNome.SelectionLength = 0;
            txtNome.SelectionStart = 0;
            txtNome.ShortcutsEnabled = true;
            txtNome.Size = new Size(345, 48);
            txtNome.TabIndex = 5;
            txtNome.TabStop = false;
            txtNome.TextAlign = HorizontalAlignment.Left;
            txtNome.TrailingIcon = null;
            txtNome.UseSystemPasswordChar = false;
            // 
            // txtResponsavel
            // 
            txtResponsavel.AnimateReadOnly = false;
            txtResponsavel.AutoCompleteMode = AutoCompleteMode.None;
            txtResponsavel.AutoCompleteSource = AutoCompleteSource.None;
            txtResponsavel.BackgroundImageLayout = ImageLayout.None;
            txtResponsavel.CharacterCasing = CharacterCasing.Normal;
            txtResponsavel.Depth = 0;
            txtResponsavel.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtResponsavel.HideSelection = true;
            txtResponsavel.Hint = "Responsavel";
            txtResponsavel.LeadingIcon = null;
            txtResponsavel.Location = new Point(369, 70);
            txtResponsavel.MaxLength = 32767;
            txtResponsavel.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtResponsavel.Name = "txtResponsavel";
            txtResponsavel.PasswordChar = '\0';
            txtResponsavel.PrefixSuffixText = null;
            txtResponsavel.ReadOnly = false;
            txtResponsavel.RightToLeft = RightToLeft.No;
            txtResponsavel.SelectedText = "";
            txtResponsavel.SelectionLength = 0;
            txtResponsavel.SelectionStart = 0;
            txtResponsavel.ShortcutsEnabled = true;
            txtResponsavel.Size = new Size(345, 48);
            txtResponsavel.TabIndex = 6;
            txtResponsavel.TabStop = false;
            txtResponsavel.TextAlign = HorizontalAlignment.Left;
            txtResponsavel.TrailingIcon = null;
            txtResponsavel.UseSystemPasswordChar = false;
            // 
            // txtRua
            // 
            txtRua.AnimateReadOnly = false;
            txtRua.AutoCompleteMode = AutoCompleteMode.None;
            txtRua.AutoCompleteSource = AutoCompleteSource.None;
            txtRua.BackgroundImageLayout = ImageLayout.None;
            txtRua.CharacterCasing = CharacterCasing.Normal;
            txtRua.Depth = 0;
            txtRua.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtRua.HideSelection = true;
            txtRua.Hint = "Rua";
            txtRua.LeadingIcon = null;
            txtRua.Location = new Point(18, 124);
            txtRua.MaxLength = 32767;
            txtRua.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtRua.Name = "txtRua";
            txtRua.PasswordChar = '\0';
            txtRua.PrefixSuffixText = null;
            txtRua.ReadOnly = false;
            txtRua.RightToLeft = RightToLeft.No;
            txtRua.SelectedText = "";
            txtRua.SelectionLength = 0;
            txtRua.SelectionStart = 0;
            txtRua.ShortcutsEnabled = true;
            txtRua.Size = new Size(345, 48);
            txtRua.TabIndex = 7;
            txtRua.TabStop = false;
            txtRua.TextAlign = HorizontalAlignment.Left;
            txtRua.TrailingIcon = null;
            txtRua.UseSystemPasswordChar = false;
            // 
            // txtNumero
            // 
            txtNumero.AnimateReadOnly = false;
            txtNumero.AutoCompleteMode = AutoCompleteMode.None;
            txtNumero.AutoCompleteSource = AutoCompleteSource.None;
            txtNumero.BackgroundImageLayout = ImageLayout.None;
            txtNumero.CharacterCasing = CharacterCasing.Normal;
            txtNumero.Depth = 0;
            txtNumero.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtNumero.HideSelection = true;
            txtNumero.Hint = "Número";
            txtNumero.LeadingIcon = null;
            txtNumero.Location = new Point(369, 124);
            txtNumero.MaxLength = 32767;
            txtNumero.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtNumero.Name = "txtNumero";
            txtNumero.PasswordChar = '\0';
            txtNumero.PrefixSuffixText = null;
            txtNumero.ReadOnly = false;
            txtNumero.RightToLeft = RightToLeft.No;
            txtNumero.SelectedText = "";
            txtNumero.SelectionLength = 0;
            txtNumero.SelectionStart = 0;
            txtNumero.ShortcutsEnabled = true;
            txtNumero.Size = new Size(345, 48);
            txtNumero.TabIndex = 8;
            txtNumero.TabStop = false;
            txtNumero.TextAlign = HorizontalAlignment.Left;
            txtNumero.TrailingIcon = null;
            txtNumero.UseSystemPasswordChar = false;
            // 
            // txtBairro
            // 
            txtBairro.AnimateReadOnly = false;
            txtBairro.AutoCompleteMode = AutoCompleteMode.None;
            txtBairro.AutoCompleteSource = AutoCompleteSource.None;
            txtBairro.BackgroundImageLayout = ImageLayout.None;
            txtBairro.CharacterCasing = CharacterCasing.Normal;
            txtBairro.Depth = 0;
            txtBairro.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtBairro.HideSelection = true;
            txtBairro.Hint = "Bairro";
            txtBairro.LeadingIcon = null;
            txtBairro.Location = new Point(18, 178);
            txtBairro.MaxLength = 32767;
            txtBairro.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtBairro.Name = "txtBairro";
            txtBairro.PasswordChar = '\0';
            txtBairro.PrefixSuffixText = null;
            txtBairro.ReadOnly = false;
            txtBairro.RightToLeft = RightToLeft.No;
            txtBairro.SelectedText = "";
            txtBairro.SelectionLength = 0;
            txtBairro.SelectionStart = 0;
            txtBairro.ShortcutsEnabled = true;
            txtBairro.Size = new Size(345, 48);
            txtBairro.TabIndex = 9;
            txtBairro.TabStop = false;
            txtBairro.TextAlign = HorizontalAlignment.Left;
            txtBairro.TrailingIcon = null;
            txtBairro.UseSystemPasswordChar = false;
            // 
            // txtReferencia
            // 
            txtReferencia.AnimateReadOnly = false;
            txtReferencia.AutoCompleteMode = AutoCompleteMode.None;
            txtReferencia.AutoCompleteSource = AutoCompleteSource.None;
            txtReferencia.BackgroundImageLayout = ImageLayout.None;
            txtReferencia.CharacterCasing = CharacterCasing.Normal;
            txtReferencia.Depth = 0;
            txtReferencia.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtReferencia.HideSelection = true;
            txtReferencia.Hint = "Referência";
            txtReferencia.LeadingIcon = null;
            txtReferencia.Location = new Point(369, 178);
            txtReferencia.MaxLength = 32767;
            txtReferencia.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtReferencia.Name = "txtReferencia";
            txtReferencia.PasswordChar = '\0';
            txtReferencia.PrefixSuffixText = null;
            txtReferencia.ReadOnly = false;
            txtReferencia.RightToLeft = RightToLeft.No;
            txtReferencia.SelectedText = "";
            txtReferencia.SelectionLength = 0;
            txtReferencia.SelectionStart = 0;
            txtReferencia.ShortcutsEnabled = true;
            txtReferencia.Size = new Size(345, 48);
            txtReferencia.TabIndex = 10;
            txtReferencia.TabStop = false;
            txtReferencia.TextAlign = HorizontalAlignment.Left;
            txtReferencia.TrailingIcon = null;
            txtReferencia.UseSystemPasswordChar = false;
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
            txtObservacoes.Size = new Size(696, 48);
            txtObservacoes.TabIndex = 11;
            txtObservacoes.TabStop = false;
            txtObservacoes.TextAlign = HorizontalAlignment.Left;
            txtObservacoes.TrailingIcon = null;
            txtObservacoes.UseSystemPasswordChar = false;
            // 
            // CadastroLocal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Location = new Point(0, 0);
            Name = "CadastroLocal";
            Text = "Cadastro de Local";
            tabPageCadastro.ResumeLayout(false);
            tabControlCadastro.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNome;
        private ReaLTaiizor.Controls.MaterialComboBox cboCliente;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtResponsavel;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtObservacoes;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtReferencia;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtBairro;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNumero;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtRua;
    }
}