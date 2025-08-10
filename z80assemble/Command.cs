// <copyright file="Command.cs" company="Z80IDE Contributors">
// Copyright © 2014 Robin Cornelius.
// Copyright © 2025 Neil McNeight.
// Licensed under MIT?
// </copyright>

namespace Z80IDE
{
    public partial class Assembler
    {
        public class Command
        {
            public string Mnemonic;
            public string Operand1;
            public argtype at1;
            public string Operand2;
            public argtype at2;
            public string opcode;
            public int size;

            public Command(string cmd, string arg1, argtype at1, string arg2, argtype at2, string bytestring, int size)
            {
                Mnemonic = cmd;
                Operand1 = arg1;
                Operand2 = arg2;
                opcode = bytestring;
                this.size = size;
                this.at1 = at1;
                this.at2 = at2;
            }

            public void GetType(string arg)
            {
                string uarg = arg.ToUpper();
            }
        }
    }
}
