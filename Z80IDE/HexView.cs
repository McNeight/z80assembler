// <copyright file="HexView.cs" company="Z80IDE Contributors">
// Copyright © 2014 Robin Cornelius.
// Copyright © 2025 Neil McNeight.
// Licensed under MIT?
// </copyright>

using WeifenLuo.WinFormsUI.Docking;

namespace Z80IDE
{
    public partial class HexView : DockContent
    {
        private MemoryByteProvider mb = new MemoryByteProvider();

        public HexView()
        {
            InitializeComponent();
        }

        public void setdata(byte[] data)
        {
            hb.ByteProvider = mb;

            long pos = 0;
            foreach (byte b in data)
            {
                mb.WriteByte(pos++, b);
            }
            hb.Update();
            hb.Invalidate();
        }
    }
}
