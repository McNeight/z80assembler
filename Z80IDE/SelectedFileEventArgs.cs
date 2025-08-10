// <copyright file="DummySolutionExplorer.cs" company="Z80IDE Contributors">
// Copyright © 2014 Robin Cornelius.
// Copyright © 2025 Neil McNeight.
// Licensed under MIT?
// </copyright>

using System;

namespace Z80IDE
{
    public class SelectedFileEventArgs : EventArgs
    {
        public SelectedFileEventArgs(string name, bool rootnode = false)
        {
            this.name = name;
            IsRoot = rootnode;
        }

        public string name { get; private set; }
        public bool IsRoot { get; private set; }
    }
}
