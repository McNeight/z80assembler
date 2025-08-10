// <copyright file="Solution.cs" company="Z80IDE Contributors">
// Copyright © 2014 Robin Cornelius.
// Copyright © 2025 Neil McNeight.
// Licensed under MIT?
// </copyright>

namespace Z80IDE
{
    public class SolutionFile
    {
        //needed for XML serialisztion
        public SolutionFile()
        {
        }

        public SolutionFile(string name, string path)
        {
            this.name = name;
            this.path = path;
        }

        public string name;
        public string path;
        public bool assemblefile = true;
        public int order;
    }
}
