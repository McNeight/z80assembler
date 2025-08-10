// <copyright file="Macro.cs" company="Z80IDE Contributors">
// Copyright © 2014 Robin Cornelius.
// Copyright © 2025 Neil McNeight.
// Licensed under MIT?
// </copyright>

using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Z80IDE
{
    public partial class Assembler
    {
        public class Macro
        {
            public string command;
            private List<string> _arguments = new List<string>();
            private List<string> _lines = new List<string>();
            private List<string> _inargs;

            private int _pos;

            public int Count => _arguments.Count;

            public bool Done => _pos >= _lines.Count;

            public string Name { get; private set; }

            public Macro()
            {

            }

            public Macro(string line)
            {
                // Name = GetCol(line, 0).Replace(":", string.Empty);
                // _arguments = new List<string>(GetCSV(GetCol(line, 2), 10000));

                // Debug.Assert(GetCol(line, 1) == "MACRO");
                for (int i = 0; i < _arguments.Count; i++)
                {
                    Debug.Assert(_arguments[i] == _arguments[i].ToUpper());
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="args"></param>
            public void SetArguments(List<string> args) => _arguments = args;

            public void AddLine(string line) => _lines.Add(line);

            public string getnextline()
            {
                if (_pos < _lines.Count)
                {
                    string line = _lines[_pos];
                    _pos++;

                    for (int argi = 0; argi < _arguments.Count; argi++)
                    {
                        if (_arguments[argi].Length == 0 || _inargs[argi].Length == 0)
                        {
                            continue;
                        }

                        line = line.Replace(_arguments[argi], _inargs[argi]);
                    }

                    return line;
                }

                return "";
            }

            public void Reset() => _pos = 0;

            public void subargs(List<string> inargs)
            {
                if (_arguments.Count != inargs.Count)
                {
                    throw new Exception("Macro argument count mismatch");
                }

                _inargs = inargs;
                _pos = 0;
            }
        }
    }
}
