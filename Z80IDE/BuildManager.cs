// <copyright file="BuildManager.cs" company="Z80IDE Contributors">
// Copyright © 2014 Robin Cornelius.
// Copyright © 2025 Neil McNeight.
// Licensed under MIT?
// </copyright>

using System.Collections.Generic;

namespace Z80IDE
{
    internal class BuildManager
    {
        private Solution solution;
        private IOutput outtarget;
        private Assembler assembler;

        public delegate void ErrHandler(string file, int line, string description);

        public event ErrHandler DoErr;

        public BuildManager(Solution sol, IOutput outtarget)
        {
            assembler = new Assembler();
            assembler.LoadCommands();

            assembler.DoErr += new Assembler.ErrorHandler(assembler_DoErr);

            solution = sol;
            this.outtarget = outtarget;
        }

        private bool error;

        private void assembler_DoErr(string file, int line, string description)
        {
            error = true;
            if (DoErr != null)
            {
                DoErr(file, line, description);
            }
        }

        public bool build()
        {
            error = false;
            assembler_Msg(" -------- BUILD STARTING -------------");

            assembler.basepath = solution.getbasepath();
            //assembler.ramstart = solution.details.ramstart;
            assembler.ramstart = 0x4000;

            assembler.Msg += new Assembler.MsgHandler(assembler_Msg);

            assembler.Reset();

            foreach (SolutionFile f in solution.details.files)
            {
                if (f.assemblefile == true)
                {
                    assembler_Msg("\r\n Staring file " + f.name);
                    assembler.PartialReset();
                    assembler.parse(solution.loadfile(f.name), f.name);
                    assembler.link(); // This is the per file link
                }
            }

            assembler_Msg(" \r\n-------- LINKING -------------\r\n ");

            assembler.finallink(); // This is the per file link

            assembler_Msg("\r\n --------DONE -------------");

            return error;
        }

        private void assembler_Msg(string msg)
        {
            outtarget.Append(msg);
        }

        public byte[] getoutput()
        {
            byte[] b = new byte[0xFFFF];

            if (assembler != null)
            {
                foreach (KeyValuePair<int, byte> d in assembler.bytes)
                {
                    b[d.Key] = d.Value;
                }
            }

            return b;
        }

        public void saveIntelHex(string filename)
        {
            IntelHex.I8HEX ih = new IntelHex.I8HEX();

            foreach (KeyValuePair<int, byte> kvp in assembler.bytes)
            {
                ih.bin[kvp.Key] = kvp.Value;
            }

            ih.Save(filename);
        }
    }
}
