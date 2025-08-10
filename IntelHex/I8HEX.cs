// <copyright file="I8HEX.cs" company="Z80IDE Contributors">
// Copyright © 2014 Robin Cornelius.
// Copyright © 2025 Neil McNeight.
// Licensed under MIT?
// </copyright>

using System.Collections.ObjectModel;
using System.IO;

namespace IntelHex
{
    /// <summary>
    /// Intel hexadecimal object file format is a file format that conveys binary information in ASCII text form,
    /// making it possible to store on non-binary media such as paper tape, punch cards, etc., to display on text
    /// terminals or be printed on line-oriented printers.
    /// </summary>
    /// <remarks>
    /// <seealso href="https://en.wikipedia.org/wiki/Intel_HEX"/>
    /// </remarks>
    public class I8HEX
    {
        private enum ParseState
        {
            WaitingColon = 0,
            WaitingByteCount1,
            WaitingByteCount2,
            WaitingAddress1,
            WaitingAddress2,
            WaitingAddress3,
            WaitingAddress4,
            WaitingRecordType1,
            WaitingRecordType2,
            WaitingDataHi,
            WaitingDataLo,
            WaitingChecksum1,
            WaitingChecksum2,
        }

        private Collection<byte> _bin;

        /// <summary>
        ///
        /// </summary>
        /// <remarks>
        /// A 16-bit address space can access a maximum of 65,536 bytes.
        /// When specifying the dimension of an array, you must specify the number of elements to be allocated.
        /// Therefore, trying to specify a maximum array size using the maximum address is always one short.
        /// <code>public byte[] rom = new byte[0xFFFF];</code>
        /// only allocates 65,535 bytes, which is one short of the 16-bit address space.
        /// At some point, in a very unexpected way, you will hit the end of that array and wonder why you
        /// ran off the end of it.
        /// <code>public byte[] rom = new byte[65536];</code>
        /// will quickly and cleanly allocate 65,536 bytes, addressable from 0x0000 to 0xFFFF.
        /// </remarks>
        public Collection<byte> bin
        {
            get { return _bin; }
        }

        public I8HEX()
        {
            _bin = new Collection<byte>();
        }

        public void Save(string filename)
        {
            StreamWriter writer = new StreamWriter(filename);

            int count = 0;
            int addr = 0;
            byte csum = 0;
            foreach (int x in bin)
            {
                if (count == 0)
                {
                    writer.Write(':'); // Start Code
                    writer.Write($"{0x20:X2}"); // Byte count 32 bytes
                    writer.Write($"{addr:X4}"); // current address for this line
                    writer.Write($"{0x00:X2}"); // Record type 00 Data

                    csum += 0x20;
                    csum += (byte)(addr >> 8);
                    csum += (byte)(addr & 0xFF);
                }

                writer.Write($"{x:X2}"); // Data
                csum += (byte)x;

                if (count == 31)
                {
                    csum = (byte)(0x100 - csum);

                    writer.Write($"{csum:X2}\r\n"); // checksum
                }

                count++;
                addr++;

                if (count == 32)
                {
                    count = 0;
                    csum = 0;
                }
            }

            writer.Write(":00000001FF"); //END OF FILE

            writer.Close();
        }

        public void Load(string filename)
        {
            for (int x = 0; x < _bin.Count; x++)
            {
                bin[x] = 0xff;
            }

            ParseState pstate = ParseState.WaitingColon;
            byte[] otherData = File.ReadAllBytes(filename);

            int count = 0;
            int addr = 0;
            int dataread = 0;
            int chksum = 0;

            byte[] data = null;
            byte nibblebuffer = 0;

            foreach (byte b in otherData)
            {
                byte hexdcata = 0;
                if (b >= 48 && b <= 57)
                {
                    hexdcata = (byte)(b - (byte)48);
                }

                if (b >= 65 && b <= 70)
                {
                    hexdcata = (byte)(b - (byte)55);
                }

                if (b >= 97 && b <= 102)
                {
                    hexdcata = (byte)(b - (byte)87);
                }

                switch (pstate)
                {
                    case ParseState.WaitingColon:
                        if (b == ':')
                        {
                            //Console.WriteLine("Found :");
                            pstate = ParseState.WaitingByteCount1;
                        }
                        break;

                    case ParseState.WaitingByteCount1:
                        pstate = ParseState.WaitingByteCount2;
                        count = hexdcata * 0x10;
                        break;

                    case ParseState.WaitingByteCount2:
                        pstate = ParseState.WaitingAddress1;
                        count += hexdcata;

                        if (count == 0)
                        {
                            return;
                        }

                        data = new byte[count];
                        // Console.WriteLine("Byte count is " + count.ToString());
                        break;

                    case ParseState.WaitingAddress1:
                        pstate = ParseState.WaitingAddress2;
                        addr = hexdcata * 0x1000;
                        break;

                    case ParseState.WaitingAddress2:
                        pstate = ParseState.WaitingAddress3;
                        addr += hexdcata * 0x100;
                        break;

                    case ParseState.WaitingAddress3:
                        pstate = ParseState.WaitingAddress4;
                        addr += hexdcata * 0x10;
                        break;

                    case ParseState.WaitingAddress4:
                        pstate = ParseState.WaitingRecordType1;
                        addr += hexdcata;
                        //Console.WriteLine("Addr is " + addr.ToString());

                        break;

                    case ParseState.WaitingRecordType1:
                        pstate = ParseState.WaitingRecordType2;
                        break;

                    case ParseState.WaitingRecordType2:
                        pstate = ParseState.WaitingDataHi;
                        dataread = 0;
                        break;

                    case ParseState.WaitingDataHi:

                        nibblebuffer = (byte)(hexdcata * 16);
                        pstate = ParseState.WaitingDataLo;
                        break;

                    case ParseState.WaitingDataLo:

                        pstate = ParseState.WaitingDataHi;
                        nibblebuffer |= hexdcata;
                        data[dataread] = nibblebuffer;
                        // Console.WriteLine("Got data "+Convert.ToString(nibblebuffer, 16));
                        dataread++;
                        if (dataread == count)
                        {
                            pstate = ParseState.WaitingChecksum1;
                        }
                        break;

                    case ParseState.WaitingChecksum1:
                        chksum = hexdcata * 16;
                        pstate = ParseState.WaitingChecksum2;
                        break;

                    case ParseState.WaitingChecksum2:
                        chksum += hexdcata;
                        pstate = ParseState.WaitingColon;
                        //Console.WriteLine("Checksum is " + chksum.ToString());
                        for (int x = 0; x < count; x++)
                        {
                            bin[addr + x] = data[x];
                        }
                        break;
                }
            }
        }
    }
}
