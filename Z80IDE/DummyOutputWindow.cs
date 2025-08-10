// <copyright file="DummyOutputWindow.cs" company="Z80IDE Contributors">
// Copyright © 2014 Robin Cornelius.
// Copyright © 2025 Neil McNeight.
// Licensed under MIT?
// </copyright>

namespace Z80IDE
{
    public partial class DummyOutputWindow : ToolWindow, IOutput
    {
        public DummyOutputWindow()
        {
            InitializeComponent();
        }

        public void Clear()
        {
            textBox1.Clear();
        }

        public void Append(string msg)
        {
            textBox1.AppendText(msg + "\r\n");
        }
    }
}
