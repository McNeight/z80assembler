// <copyright file="EditorWindow.cs" company="Z80IDE Contributors">
// Copyright © 2014 Robin Cornelius.
// Copyright © 2025 Neil McNeight.
// Licensed under MIT?
// </copyright>

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

using FastColoredTextBoxNS;

using WeifenLuo.WinFormsUI.Docking;

namespace Z80IDE
{
    public partial class EditorWindow : DockContent
    {
        public delegate void EditorClosingHandler(object sender, EventArgs e);

        public event EditorClosingHandler EditorClosing;

        private bool dirty;

        public string filename;
        private Solution sol;

        private MarkerStyle RedStyle = new MarkerStyle(new SolidBrush(Color.FromArgb(180, Color.Red)));

        private List<int> errorlines = new List<int>();

        public EditorWindow(string name, Solution sol)
        {
            this.sol = sol;
            InitializeComponent();
            Text = name;
            filename = name;

            FormClosing += new FormClosingEventHandler(EditorWindow_FormClosing);

            fctb.TextChanged += new EventHandler<FastColoredTextBoxNS.TextChangedEventArgs>(fastColoredTextBox1_TextChanged);

            fctb.Language = FastColoredTextBoxNS.Language.Custom;

            fctb.DescriptionFile = "syntax.xml";

            fctb.AddStyle(RedStyle);//red will be rendering over yellow
        }

        private void fastColoredTextBox1_TextChanged(object sender, FastColoredTextBoxNS.TextChangedEventArgs e)
        {
            setdirty();
        }

        private void EditorWindow_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (EditorClosing != null)
            {
                EditorClosing(this, new EventArgs());
            }
        }

        public void settext(string data)
        {
            fctb.Text = data;
            setclean();
        }

        public string gettext()
        {
            return fctb.Text;
        }

        public void setdirty()
        {
            TabText = "*" + filename;
            dirty = true;
        }

        public void setclean()
        {
            TabText = filename;
            dirty = false;
        }

        public bool isdirty()
        {
            return dirty;
        }

        private void toolStripMenuItem_redo_Click(object sender, EventArgs e)
        {
            fctb.Redo();
        }

        private void toolStripMenuItem_undo_Click(object sender, EventArgs e)
        {
            fctb.Undo();
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctb.Cut();
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctb.Copy();
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fctb.Paste();
        }

        private void toolStripButton_save_Click(object sender, EventArgs e)
        {
            sol.savefile(filename);
        }

        public void highlighterror(int lineno)
        {
            //FastColoredTextBoxNS.VisualMarker vs = new FastColoredTextBoxNS.VisualMarker(

            errorlines.Add(lineno);
            //FIX ME not painting if in view refresh required
        }

        private void fastColoredTextBox1_PaintLine(object sender, PaintLineEventArgs e)
        {
            if (errorlines.Contains(e.LineIndex))
            {
                using (var brush = new LinearGradientBrush(new Rectangle(0, e.LineRect.Top, 15, 15), Color.LightPink, Color.Red, 45))
                {
                    e.Graphics.FillEllipse(brush, 0, e.LineRect.Top, 15, 15);
                }
            }
        }
    }
}
