namespace Z80IDE
{
    partial class HexView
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
            this.hb = new Be.Windows.Forms.HexBox();
            this.ts = new System.Windows.Forms.ToolStrip();
            this.SuspendLayout();
            // 
            // hb
            // 
            this.hb.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hb.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hb.LineInfoVisible = true;
            this.hb.Location = new System.Drawing.Point(0, 0);
            this.hb.Name = "hb";
            this.hb.ShadowSelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(60)))), ((int)(((byte)(188)))), ((int)(((byte)(255)))));
            this.hb.Size = new System.Drawing.Size(292, 266);
            this.hb.StringViewVisible = true;
            this.hb.TabIndex = 0;
            this.hb.UseFixedBytesPerLine = true;
            this.hb.VScrollBarVisible = true;
            // 
            // ts
            // 
            this.ts.Location = new System.Drawing.Point(0, 0);
            this.ts.Name = "ts";
            this.ts.Size = new System.Drawing.Size(292, 25);
            this.ts.TabIndex = 1;
            this.ts.Text = "toolStrip1";
            this.ts.Visible = false;
            // 
            // HexView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(292, 266);
            this.Controls.Add(this.ts);
            this.Controls.Add(this.hb);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "HexView";
            this.Text = "HexView";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Be.Windows.Forms.HexBox hb;
        private System.Windows.Forms.ToolStrip ts;
    }
}