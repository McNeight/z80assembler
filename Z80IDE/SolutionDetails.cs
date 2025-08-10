// <copyright file="Solution.cs" company="Z80IDE Contributors">
// Copyright © 2014 Robin Cornelius.
// Copyright © 2025 Neil McNeight.
// Licensed under MIT?
// </copyright>

using System.Collections.Generic;
using System.Xml.Serialization;

namespace Z80IDE
{
    public class SolutionDetails
    {
        public string name;
        public string basefolder;
        public string filefolder;

        [XmlArray(ElementName = "files", IsNullable = true)]
        public List<SolutionFile> files = new List<SolutionFile>();

        public int ramstart;
    }
}
