namespace ServicosApp
{
    partial class FormPrincipal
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
            menuStrip1 = new MenuStrip();
            cadastrosToolStripMenuItem = new ToolStripMenuItem();
            clientesToolStripMenuItem = new ToolStripMenuItem();
            equipamentoToolStripMenuItem = new ToolStripMenuItem();
            localToolStripMenuItem = new ToolStripMenuItem();
            materialToolStripMenuItem = new ToolStripMenuItem();
            ordemDeServiçoToolStripMenuItem = new ToolStripMenuItem();
            prestadorToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { cadastrosToolStripMenuItem });
            menuStrip1.Location = new Point(3, 64);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(794, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // cadastrosToolStripMenuItem
            // 
            cadastrosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { clientesToolStripMenuItem, equipamentoToolStripMenuItem, localToolStripMenuItem, materialToolStripMenuItem, ordemDeServiçoToolStripMenuItem, prestadorToolStripMenuItem });
            cadastrosToolStripMenuItem.Name = "cadastrosToolStripMenuItem";
            cadastrosToolStripMenuItem.Size = new Size(71, 20);
            cadastrosToolStripMenuItem.Text = "Cadastros";
            // 
            // clientesToolStripMenuItem
            // 
            clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
            clientesToolStripMenuItem.Size = new Size(180, 22);
            clientesToolStripMenuItem.Text = "Clientes";
            clientesToolStripMenuItem.Click += clientesToolStripMenuItem_Click;
            // 
            // equipamentoToolStripMenuItem
            // 
            equipamentoToolStripMenuItem.Name = "equipamentoToolStripMenuItem";
            equipamentoToolStripMenuItem.Size = new Size(180, 22);
            equipamentoToolStripMenuItem.Text = "Equipamento";
            equipamentoToolStripMenuItem.Click += equipamentoToolStripMenuItem_Click;
            // 
            // localToolStripMenuItem
            // 
            localToolStripMenuItem.Name = "localToolStripMenuItem";
            localToolStripMenuItem.Size = new Size(180, 22);
            localToolStripMenuItem.Text = "Local";
            localToolStripMenuItem.Click += localToolStripMenuItem_Click;
            // 
            // materialToolStripMenuItem
            // 
            materialToolStripMenuItem.Name = "materialToolStripMenuItem";
            materialToolStripMenuItem.Size = new Size(180, 22);
            materialToolStripMenuItem.Text = "Material";
            materialToolStripMenuItem.Click += materialToolStripMenuItem_Click;
            // 
            // ordemDeServiçoToolStripMenuItem
            // 
            ordemDeServiçoToolStripMenuItem.Name = "ordemDeServiçoToolStripMenuItem";
            ordemDeServiçoToolStripMenuItem.Size = new Size(180, 22);
            ordemDeServiçoToolStripMenuItem.Text = "Ordem de Serviço";
            ordemDeServiçoToolStripMenuItem.Click += ordemDeServiçoToolStripMenuItem_Click;
            // 
            // prestadorToolStripMenuItem
            // 
            prestadorToolStripMenuItem.Name = "prestadorToolStripMenuItem";
            prestadorToolStripMenuItem.Size = new Size(180, 22);
            prestadorToolStripMenuItem.Text = "Prestador";
            prestadorToolStripMenuItem.Click += prestadorToolStripMenuItem_Click;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "FormPrincipal";
            Text = "FormPrincipal";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem cadastrosToolStripMenuItem;
        private ToolStripMenuItem clientesToolStripMenuItem;
        private ToolStripMenuItem equipamentoToolStripMenuItem;
        private ToolStripMenuItem localToolStripMenuItem;
        private ToolStripMenuItem materialToolStripMenuItem;
        private ToolStripMenuItem ordemDeServiçoToolStripMenuItem;
        private ToolStripMenuItem prestadorToolStripMenuItem;
    }
}