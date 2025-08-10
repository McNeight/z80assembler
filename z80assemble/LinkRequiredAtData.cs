// <copyright file="linkrequiredatdata.cs" company="Z80IDE Contributors">
// Copyright © 2014 Robin Cornelius.
// Copyright © 2025 Neil McNeight.
// Licensed under MIT?
// </copyright>

namespace Z80IDE
{
    public partial class Assembler
    {
        public class LinkRequiredAtData
        {
            public LinkRequiredAtData(int size, string label, int offset, bool realitive = false, int org = 0)
            {
                this.size = size;
                this.label = label;
                this.realitive = realitive;
                this.org = org;
                this.offset = offset;
            }

            public int size;
            public string label;
            public bool realitive;
            public int org;
            public int offset;
        }
    }
}
