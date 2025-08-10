// <copyright file="IOutput.cs" company="Z80IDE Contributors">
// Copyright © 2014 Robin Cornelius.
// Copyright © 2025 Neil McNeight.
// Licensed under MIT?
// </copyright>

namespace Z80IDE
{
    /// <summary>
    ///
    /// </summary>
    public interface IOutput
    {
        /// <summary>
        ///
        /// </summary>
        void Clear();

        /// <summary>
        ///
        /// </summary>
        /// <param name="message"></param>
        void Append(string message);
    }
}
