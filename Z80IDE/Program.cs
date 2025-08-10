// <copyright file="Program.cs" company="Z80IDE Contributors">
// Copyright © 2014 Robin Cornelius.
// Copyright © 2025 Neil McNeight.
// Licensed under MIT?
// </copyright>

using System;
using System.Windows.Forms;

namespace Z80IDE
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        ///
        [STAThread]
        private static void Main()
        {
#if NET6_0_OR_GREATER
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
#else
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
#endif
            Application.Run(new Z80IDE());
        }
    }
}
