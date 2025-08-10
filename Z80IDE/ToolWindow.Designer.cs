namespace Z80IDE
{
    partial class ToolWindow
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
            this.components = new System.ComponentModel.Container();
            this.cms = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiOption1 = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiOption2 = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiOption3 = new System.Windows.Forms.ToolStripMenuItem();
            this.cms.SuspendLayout();
            this.SuspendLayout();
            // 
            // cms
            // 
            this.cms.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiOption1,
            this.tsmiOption2,
            this.tsmiOption3});
            this.cms.Name = "contextMenuStrip1";
            this.cms.Size = new System.Drawing.Size(121, 70);
            // 
            // tsmiOption1
            // 
            this.tsmiOption1.Name = "tsmiOption1";
            this.tsmiOption1.Size = new System.Drawing.Size(120, 22);
            this.tsmiOption1.Text = "Option &1";
            // 
            // tsmiOption2
            // 
            this.tsmiOption2.Name = "tsmiOption2";
            this.tsmiOption2.Size = new System.Drawing.Size(120, 22);
            this.tsmiOption2.Text = "Option &2";
            // 
            // tsmiOption3
            // 
            this.tsmiOption3.Name = "tsmiOption3";
            this.tsmiOption3.Size = new System.Drawing.Size(120, 22);
            this.tsmiOption3.Text = "Option &3";
            // 
            // ToolWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(292, 266);
            this.DockAreas = ((WeifenLuo.WinFormsUI.Docking.DockAreas)(((((WeifenLuo.WinFormsUI.Docking.DockAreas.Float | WeifenLuo.WinFormsUI.Docking.DockAreas.DockLeft) 
            | WeifenLuo.WinFormsUI.Docking.DockAreas.DockRight) 
            | WeifenLuo.WinFormsUI.Docking.DockAreas.DockTop) 
            | WeifenLuo.WinFormsUI.Docking.DockAreas.DockBottom)));
            this.Name = "ToolWindow";
            this.TabPageContextMenuStrip = this.cms;
            this.TabText = "ToolWindow";
            this.Text = "ToolWindow";
            this.cms.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ContextMenuStrip cms;
        private System.Windows.Forms.ToolStripMenuItem tsmiOption1;
        private System.Windows.Forms.ToolStripMenuItem tsmiOption2;
        private System.Windows.Forms.ToolStripMenuItem tsmiOption3;
    }
}
