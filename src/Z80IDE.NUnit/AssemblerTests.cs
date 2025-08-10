// <copyright file="AssemblerTests.cs" company="Z80IDE Contributors">
// Copyright © 2014 Robin Cornelius.
// Copyright © 2025 Neil McNeight.
// Licensed under MIT?
// </copyright>

using NUnit.Framework.Legacy;

namespace Z80IDE.NUnit
{
    public class AssemblerTests
    {
        Assembler z;

        [SetUp]
        public void Setup()
        {
            z = new Assembler();
            z.LoadCommands();
        }

        [Test]
        public void UnsupportedOpCodeTests()
        {
            z.Reset();

            //Currently unsupported non documented instructions

            ClassicAssert.AreEqual(z.getopcodes("ADC", "A", "IXp"), "DD 88+p");
            ClassicAssert.AreEqual(z.getopcodes("ADC", "A", "IYq"), "FD 88+q");
            ClassicAssert.AreEqual(z.getopcodes("ADD", "A", "IXp"), "DD 80+p");
            ClassicAssert.AreEqual(z.getopcodes("ADD", "A", "IYq"), "FD 80+q");
            ClassicAssert.AreEqual(z.getopcodes("AND", "IXp", string.Empty), "DD A0+p");
            ClassicAssert.AreEqual(z.getopcodes("AND", "IYq", string.Empty), "FD A0+q");
            ClassicAssert.AreEqual(z.getopcodes("AND", "A", "IXp"), "DD A0+p");
            ClassicAssert.AreEqual(z.getopcodes("AND", "A", "IYq"), "FD A0+q");
            ClassicAssert.AreEqual(z.getopcodes("CP", "IXp", string.Empty), "DD B8+p");
            ClassicAssert.AreEqual(z.getopcodes("CP", "IYq", string.Empty), "FD B8+q");
            ClassicAssert.AreEqual(z.getopcodes("DEC", "IXp", string.Empty), "DD 05+8*p");
            ClassicAssert.AreEqual(z.getopcodes("DEC", "IYq", string.Empty), "FD 05+8*q");
            ClassicAssert.AreEqual(z.getopcodes("INC", "IXp", string.Empty), "DD 04+8*p");
            ClassicAssert.AreEqual(z.getopcodes("INC", "IYq", string.Empty), "FD 04+8*q");
            ClassicAssert.AreEqual(z.getopcodes("LD", "A", "(IX+ACh)"), "DD 7E ACh");
            ClassicAssert.AreEqual(z.getopcodes("LD", "A", "(IY+ACh)"), "FD 7E ACh");
            ClassicAssert.AreEqual(z.getopcodes("LD", "A", "IXp"), "DD 78+p");
            ClassicAssert.AreEqual(z.getopcodes("LD", "A", "IYq"), "FD 78+q");
            ClassicAssert.AreEqual(z.getopcodes("SUB", "IXp", string.Empty), "DD 90+p");
            ClassicAssert.AreEqual(z.getopcodes("SUB", "IYq", string.Empty), "FD 90+q");
            ClassicAssert.AreEqual(z.getopcodes("XOR", "IXp", string.Empty), "DD A8+p");
            ClassicAssert.AreEqual(z.getopcodes("XOR", "IYq", string.Empty), "FD A8+q");
            ClassicAssert.AreEqual(z.getopcodes("LD", "E", "IXp"), "DD 58+p");
            ClassicAssert.AreEqual(z.getopcodes("LD", "E", "IYq"), "FD 58+q");
            ClassicAssert.AreEqual(z.getopcodes("LD", "B", "IXp"), "DD 40+p");
            ClassicAssert.AreEqual(z.getopcodes("LD", "B", "IYq"), "FD 40+q");
            ClassicAssert.AreEqual(z.getopcodes("LD", "D", "IXp"), "DD 50+p");
            ClassicAssert.AreEqual(z.getopcodes("LD", "D", "IYq"), "FD 50+q");
            ClassicAssert.AreEqual(z.getopcodes("LD", "C", "IXp"), "DD 48+p");
            ClassicAssert.AreEqual(z.getopcodes("LD", "C", "IYq"), "FD 48+q");
            ClassicAssert.AreEqual(z.getopcodes("OR", "IXp", string.Empty), "DD B0+p");
            ClassicAssert.AreEqual(z.getopcodes("OR", "IYq", string.Empty), "FD B0+q");
            ClassicAssert.AreEqual(z.getopcodes("OR", "A", "IXp"), "DD B0+p");
            ClassicAssert.AreEqual(z.getopcodes("OR", "A", "IYq"), "FD B0+q");
            ClassicAssert.AreEqual(z.getopcodes("SBC", "A", "IXp"), "DD 98+p");
            ClassicAssert.AreEqual(z.getopcodes("SBC", "A", "IYq"), "FD 98+q");
            ClassicAssert.AreEqual(z.getopcodes("LD", "IXh", "EEh"), "DD 26 EE");
            ClassicAssert.AreEqual(z.getopcodes("LD", "IXh", "p"), "DD 60+p");
            ClassicAssert.AreEqual(z.getopcodes("LD", "IXl", "EEh"), "DD 2E EE");
            ClassicAssert.AreEqual(z.getopcodes("LD", "IXl", "p"), "DD 68+p");
            ClassicAssert.AreEqual(z.getopcodes("LD", "IYh", "EEh"), "FD 26 EE");
            ClassicAssert.AreEqual(z.getopcodes("LD", "IYh", "q"), "FD 60+q");
            ClassicAssert.AreEqual(z.getopcodes("LD", "IYl", "EEh"), "FD 2E EE");
            ClassicAssert.AreEqual(z.getopcodes("LD", "IYl", "q"), "FD 68+q");
        }

        [Test]
        public void SupportedOpCodeTests()
        {
            z.Reset();

            //All regular instructions

            ClassicAssert.AreEqual(z.getopcodes("ADC", "A", "(HL)"), "8E");
            ClassicAssert.AreEqual(z.getopcodes("ADC", "A", "(IX+5)"), "DD 8E 05");
            ClassicAssert.AreEqual(z.getopcodes("ADC", "A", "(IY+5)"), "FD 8E 05");
            ClassicAssert.AreEqual(z.getopcodes("ADC", "A", "56H"), "CE 56");
            ClassicAssert.AreEqual(z.getopcodes("ADC", "A", "a"), "8F");

            ClassicAssert.AreEqual(z.getopcodes("ADC", "HL", "BC"), "ED 4A");
            ClassicAssert.AreEqual(z.getopcodes("ADC", "HL", "DE"), "ED 5A");
            ClassicAssert.AreEqual(z.getopcodes("ADC", "HL", "HL"), "ED 6A");
            ClassicAssert.AreEqual(z.getopcodes("ADC", "HL", "SP"), "ED 7A");
            ClassicAssert.AreEqual(z.getopcodes("ADD", "A", "(HL)"), "86");
            ClassicAssert.AreEqual(z.getopcodes("ADD", "A", "(IX+10H)"), "DD 86 10");
            ClassicAssert.AreEqual(z.getopcodes("ADD", "A", "(IY+32H)"), "FD 86 32");
            ClassicAssert.AreEqual(z.getopcodes("ADD", "A", "56H"), "C6 56");
            ClassicAssert.AreEqual(z.getopcodes("ADD", "A", "b"), "80");

            ClassicAssert.AreEqual(z.getopcodes("ADD", "HL", "BC"), "09");
            ClassicAssert.AreEqual(z.getopcodes("ADD", "HL", "DE"), "19");
            ClassicAssert.AreEqual(z.getopcodes("ADD", "HL", "HL"), "29");
            ClassicAssert.AreEqual(z.getopcodes("ADD", "HL", "SP"), "39");
            ClassicAssert.AreEqual(z.getopcodes("ADD", "IX", "BC"), "DD 09");
            ClassicAssert.AreEqual(z.getopcodes("ADD", "IX", "DE"), "DD 19");
            ClassicAssert.AreEqual(z.getopcodes("ADD", "IX", "IX"), "DD 29");
            ClassicAssert.AreEqual(z.getopcodes("ADD", "IX", "SP"), "DD 39");
            ClassicAssert.AreEqual(z.getopcodes("ADD", "IY", "BC"), "FD 09");
            ClassicAssert.AreEqual(z.getopcodes("ADD", "IY", "DE"), "FD 19");
            ClassicAssert.AreEqual(z.getopcodes("ADD", "IY", "IY"), "FD 29");
            ClassicAssert.AreEqual(z.getopcodes("ADD", "IY", "SP"), "FD 39");
            ClassicAssert.AreEqual(z.getopcodes("AND", "(HL)", string.Empty), "A6");
            ClassicAssert.AreEqual(z.getopcodes("AND", "(IX+99h)", string.Empty), "DD A6 99");
            ClassicAssert.AreEqual(z.getopcodes("AND", "(IY+DEh)", string.Empty), "FD A6 DE");
            ClassicAssert.AreEqual(z.getopcodes("AND", "27h", string.Empty), "E6 27");
            ClassicAssert.AreEqual(z.getopcodes("AND", "b", string.Empty), "A0");

            ClassicAssert.AreEqual(z.getopcodes("AND", "A", "(HL)"), "A6");
            ClassicAssert.AreEqual(z.getopcodes("AND", "A", "(IX+DEh)"), "DD A6 DE");
            ClassicAssert.AreEqual(z.getopcodes("AND", "A", "(IY+FFh)"), "FD A6 FF");
            ClassicAssert.AreEqual(z.getopcodes("AND", "A", "34h"), "E6 34");
            ClassicAssert.AreEqual(z.getopcodes("AND", "A", "a"), "A7");

            ClassicAssert.AreEqual(z.getopcodes("BIT", "0", "(HL)"), "CB 46");
            ClassicAssert.AreEqual(z.getopcodes("BIT", "1", "(IX+22h)"), "DD CB 22 4E");
            ClassicAssert.AreEqual(z.getopcodes("BIT", "2", "(IY+ddh)"), "FD CB DD 56"); //46+8*b
            ClassicAssert.AreEqual(z.getopcodes("BIT", "2", "a"), "CB 57"); //CB 40+8*b+r
            ClassicAssert.AreEqual(z.getopcodes("CALL", "1234h", string.Empty), "CD 34 12");
            ClassicAssert.AreEqual(z.getopcodes("CALL", "C", "2310h"), "DC 10 23"); //Check Endianness
            ClassicAssert.AreEqual(z.getopcodes("CALL", "M", "9900h"), "FC 00 99");
            ClassicAssert.AreEqual(z.getopcodes("CALL", "NC", "AABBh"), "D4 BB AA");
            ClassicAssert.AreEqual(z.getopcodes("CALL", "NZ", "AABBh"), "C4 BB AA");
            ClassicAssert.AreEqual(z.getopcodes("CALL", "P", "AABBh"), "F4 BB AA");
            ClassicAssert.AreEqual(z.getopcodes("CALL", "PE", "AABBh"), "EC BB AA");
            ClassicAssert.AreEqual(z.getopcodes("CALL", "PO", "AABBh"), "E4 BB AA");
            ClassicAssert.AreEqual(z.getopcodes("CALL", "Z", "AABBh"), "CC BB AA");
            ClassicAssert.AreEqual(z.getopcodes("CCF", string.Empty, string.Empty), "3F");
            ClassicAssert.AreEqual(z.getopcodes("CP", "(HL)", string.Empty), "BE");
            ClassicAssert.AreEqual(z.getopcodes("CP", "(IX+10h)", string.Empty), "DD BE 10");
            ClassicAssert.AreEqual(z.getopcodes("CP", "(IY+10h)", string.Empty), "FD BE 10");
            ClassicAssert.AreEqual(z.getopcodes("CP", "10h", string.Empty), "FE 10");
            ClassicAssert.AreEqual(z.getopcodes("CP", "b", string.Empty), "B8");
            ClassicAssert.AreEqual(z.getopcodes("CPD", string.Empty, string.Empty), "ED A9");
            ClassicAssert.AreEqual(z.getopcodes("CPDR", string.Empty, string.Empty), "ED B9");
            ClassicAssert.AreEqual(z.getopcodes("CPI", string.Empty, string.Empty), "ED A1");
            ClassicAssert.AreEqual(z.getopcodes("CPIR", string.Empty, string.Empty), "ED B1");
            ClassicAssert.AreEqual(z.getopcodes("CPL", string.Empty, string.Empty), "2F");
            ClassicAssert.AreEqual(z.getopcodes("DAA", string.Empty, string.Empty), "27");
            ClassicAssert.AreEqual(z.getopcodes("DEC", "(HL)", string.Empty), "35");
            ClassicAssert.AreEqual(z.getopcodes("DEC", "(IX+33h)", string.Empty), "DD 35 33");
            ClassicAssert.AreEqual(z.getopcodes("DEC", "(IY+33h)", string.Empty), "FD 35 33");
            ClassicAssert.AreEqual(z.getopcodes("DEC", "A", string.Empty), "3D");
            ClassicAssert.AreEqual(z.getopcodes("DEC", "B", string.Empty), "05");
            ClassicAssert.AreEqual(z.getopcodes("DEC", "BC", string.Empty), "0B");
            ClassicAssert.AreEqual(z.getopcodes("DEC", "C", string.Empty), "0D");
            ClassicAssert.AreEqual(z.getopcodes("DEC", "D", string.Empty), "15");
            ClassicAssert.AreEqual(z.getopcodes("DEC", "DE", string.Empty), "1B");
            ClassicAssert.AreEqual(z.getopcodes("DEC", "E", string.Empty), "1D");
            ClassicAssert.AreEqual(z.getopcodes("DEC", "H", string.Empty), "25");
            ClassicAssert.AreEqual(z.getopcodes("DEC", "HL", string.Empty), "2B");
            ClassicAssert.AreEqual(z.getopcodes("DEC", "IX", string.Empty), "DD 2B");
            ClassicAssert.AreEqual(z.getopcodes("DEC", "IY", string.Empty), "FD 2B");

            ClassicAssert.AreEqual(z.getopcodes("DEC", "L", string.Empty), "2D");
            ClassicAssert.AreEqual(z.getopcodes("DEC", "SP", string.Empty), "3B");
            ClassicAssert.AreEqual(z.getopcodes("DI", string.Empty, string.Empty), "F3");
            ClassicAssert.AreEqual(z.getopcodes("DJNZ", "56h", string.Empty), "10 56");
            ClassicAssert.AreEqual(z.getopcodes("EI", string.Empty, string.Empty), "FB");
            ClassicAssert.AreEqual(z.getopcodes("EX", "(SP)", "HL"), "E3");
            ClassicAssert.AreEqual(z.getopcodes("EX", "(SP)", "IX"), "DD E3");
            ClassicAssert.AreEqual(z.getopcodes("EX", "(SP)", "IY"), "FD E3");
            ClassicAssert.AreEqual(z.getopcodes("EX", "AF", "AF'"), "08");
            ClassicAssert.AreEqual(z.getopcodes("EX", "DE", "HL"), "EB");
            ClassicAssert.AreEqual(z.getopcodes("EXX", string.Empty, string.Empty), "D9");
            ClassicAssert.AreEqual(z.getopcodes("HALT", string.Empty, string.Empty), "76");
            ClassicAssert.AreEqual(z.getopcodes("IM", "0", string.Empty), "ED 46");
            ClassicAssert.AreEqual(z.getopcodes("IM", "1", string.Empty), "ED 56");
            ClassicAssert.AreEqual(z.getopcodes("IM", "2", string.Empty), "ED 5E");
            ClassicAssert.AreEqual(z.getopcodes("IN", "A", "(C)"), "ED 78");
            ClassicAssert.AreEqual(z.getopcodes("IN", "A", "(EDh)"), "DB ED");
            ClassicAssert.AreEqual(z.getopcodes("IN", "B", "(C)"), "ED 40");
            ClassicAssert.AreEqual(z.getopcodes("IN", "C", "(C)"), "ED 48");
            ClassicAssert.AreEqual(z.getopcodes("IN", "D", "(C)"), "ED 50");
            ClassicAssert.AreEqual(z.getopcodes("IN", "E", "(C)"), "ED 58");
            ClassicAssert.AreEqual(z.getopcodes("IN", "H", "(C)"), "ED 60");
            ClassicAssert.AreEqual(z.getopcodes("IN", "L", "(C)"), "ED 68");
            ClassicAssert.AreEqual(z.getopcodes("IN", "F", "(C)"), "ED 70");
            ClassicAssert.AreEqual(z.getopcodes("INC", "(HL)", string.Empty), "34");
            ClassicAssert.AreEqual(z.getopcodes("INC", "(IX+30h)", string.Empty), "DD 34 30");
            ClassicAssert.AreEqual(z.getopcodes("INC", "(IY+60h)", string.Empty), "FD 34 60");
            ClassicAssert.AreEqual(z.getopcodes("INC", "A", string.Empty), "3C");
            ClassicAssert.AreEqual(z.getopcodes("INC", "B", string.Empty), "04");
            ClassicAssert.AreEqual(z.getopcodes("INC", "BC", string.Empty), "03");
            ClassicAssert.AreEqual(z.getopcodes("INC", "C", string.Empty), "0C");
            ClassicAssert.AreEqual(z.getopcodes("INC", "D", string.Empty), "14");
            ClassicAssert.AreEqual(z.getopcodes("INC", "DE", string.Empty), "13");
            ClassicAssert.AreEqual(z.getopcodes("INC", "E", string.Empty), "1C");
            ClassicAssert.AreEqual(z.getopcodes("INC", "H", string.Empty), "24");
            ClassicAssert.AreEqual(z.getopcodes("INC", "HL", string.Empty), "23");
            ClassicAssert.AreEqual(z.getopcodes("INC", "IX", string.Empty), "DD 23");
            ClassicAssert.AreEqual(z.getopcodes("INC", "IY", string.Empty), "FD 23");

            ClassicAssert.AreEqual(z.getopcodes("INC", "L", string.Empty), "2C");
            ClassicAssert.AreEqual(z.getopcodes("INC", "SP", string.Empty), "33");
            ClassicAssert.AreEqual(z.getopcodes("IND", string.Empty, string.Empty), "ED AA");
            ClassicAssert.AreEqual(z.getopcodes("INDR", string.Empty, string.Empty), "ED BA");
            ClassicAssert.AreEqual(z.getopcodes("INI", string.Empty, string.Empty), "ED A2");
            ClassicAssert.AreEqual(z.getopcodes("INIR", string.Empty, string.Empty), "ED B2");
            ClassicAssert.AreEqual(z.getopcodes("JP", "DDEEh", string.Empty), "C3 EE DD");
            ClassicAssert.AreEqual(z.getopcodes("JP", "(HL)", string.Empty), "E9");
            ClassicAssert.AreEqual(z.getopcodes("JP", "(IX)", string.Empty), "DD E9");
            ClassicAssert.AreEqual(z.getopcodes("JP", "(IY)", string.Empty), "FD E9");

            ClassicAssert.AreEqual(z.getopcodes("JP", "C", "1234h"), "DA 34 12");
            ClassicAssert.AreEqual(z.getopcodes("JP", "M", "1234h"), "FA 34 12");
            ClassicAssert.AreEqual(z.getopcodes("JP", "NC", "1234h"), "D2 34 12");
            ClassicAssert.AreEqual(z.getopcodes("JP", "NZ", "1234h"), "C2 34 12");
            ClassicAssert.AreEqual(z.getopcodes("JP", "P", "1234h"), "F2 34 12");
            ClassicAssert.AreEqual(z.getopcodes("JP", "PE", "1234h"), "EA 34 12");
            ClassicAssert.AreEqual(z.getopcodes("JP", "PO", "1234h"), "E2 34 12");
            ClassicAssert.AreEqual(z.getopcodes("JP", "Z", "1234h"), "CA 34 12");
            ClassicAssert.AreEqual(z.getopcodes("JR", "DDh", string.Empty), "18 DD");
            ClassicAssert.AreEqual(z.getopcodes("JR", "C", "DDh"), "38 DD");
            ClassicAssert.AreEqual(z.getopcodes("JR", "NC", "DDh"), "30 DD");
            ClassicAssert.AreEqual(z.getopcodes("JR", "NZ", "DDh"), "20 DD");
            ClassicAssert.AreEqual(z.getopcodes("JR", "Z", "DDh"), "28 DD");
            ClassicAssert.AreEqual(z.getopcodes("LD", "(BC)", "A"), "02");
            ClassicAssert.AreEqual(z.getopcodes("LD", "(DE)", "A"), "12");
            ClassicAssert.AreEqual(z.getopcodes("LD", "(HL)", "AAh"), "36 AA");
            ClassicAssert.AreEqual(z.getopcodes("LD", "(HL)", "a"), "77");
            ClassicAssert.AreEqual(z.getopcodes("LD", "(IX+38h)", "edh"), "DD 36 38 ED");
            ClassicAssert.AreEqual(z.getopcodes("LD", "(IX+ACh)", "a"), "DD 77 AC");
            ClassicAssert.AreEqual(z.getopcodes("LD", "(IY+43h)", "20h"), "FD 36 43 20");
            ClassicAssert.AreEqual(z.getopcodes("LD", "(IY+ACh)", "a"), "FD 77 AC");

            ClassicAssert.AreEqual(z.getopcodes("LD", "(5678h)", "A"), "32 78 56");
            ClassicAssert.AreEqual(z.getopcodes("LD", "(5678h)", "BC"), "ED 43 78 56");
            ClassicAssert.AreEqual(z.getopcodes("LD", "(5678h)", "DE"), "ED 53 78 56");
            ClassicAssert.AreEqual(z.getopcodes("LD", "(5678h)", "HL"), "22 78 56");
            ClassicAssert.AreEqual(z.getopcodes("LD", "(5678h)", "IX"), "DD 22 78 56");
            ClassicAssert.AreEqual(z.getopcodes("LD", "(5678h)", "IY"), "FD 22 78 56");
            ClassicAssert.AreEqual(z.getopcodes("LD", "(5678h)", "SP"), "ED 73 78 56");

            ClassicAssert.AreEqual(z.getopcodes("LD", "A", "(BC)"), "0A");
            ClassicAssert.AreEqual(z.getopcodes("LD", "A", "(DE)"), "1A");
            ClassicAssert.AreEqual(z.getopcodes("LD", "A", "(HL)"), "7E");

            string op = z.getopcodes("LD", "A", "(1234h)");
            ClassicAssert.AreEqual(op, "3A 34 12");
            ClassicAssert.AreEqual(z.getopcodes("LD", "A", "67h"), "3E 67");
            ClassicAssert.AreEqual(z.getopcodes("LD", "A", "b"), "78");

            ClassicAssert.AreEqual(z.getopcodes("LD", "A", "I"), "ED 57");
            ClassicAssert.AreEqual(z.getopcodes("LD", "A", "R"), "ED 5F");
            ClassicAssert.AreEqual(z.getopcodes("LD", "B", "(HL)"), "46");

            ClassicAssert.AreEqual(z.getopcodes("LD", "B", "(IX+26h)"), "DD 46 26");
            ClassicAssert.AreEqual(z.getopcodes("LD", "B", "(IY+26h)"), "FD 46 26");
            ClassicAssert.AreEqual(z.getopcodes("LD", "B", "18h"), "06 18");
            ClassicAssert.AreEqual(z.getopcodes("LD", "B", "a"), "47");

            ClassicAssert.AreEqual(z.getopcodes("LD", "BC", "(4567h)"), "ED 4B 67 45");
            ClassicAssert.AreEqual(z.getopcodes("LD", "BC", "34h"), "01 34 00");

            ClassicAssert.AreEqual(z.getopcodes("LD", "C", "(HL)"), "4E");
            ClassicAssert.AreEqual(z.getopcodes("LD", "C", "(IX+44h)"), "DD 4E 44");
            ClassicAssert.AreEqual(z.getopcodes("LD", "C", "(IY+44h)"), "FD 4E 44");
            ClassicAssert.AreEqual(z.getopcodes("LD", "C", "12h"), "0E 12");
            ClassicAssert.AreEqual(z.getopcodes("LD", "C", "b"), "48");

            ClassicAssert.AreEqual(z.getopcodes("LD", "D", "(HL)"), "56");

            ClassicAssert.AreEqual(z.getopcodes("LD", "D", "(IX+33h)"), "DD 56 33");
            ClassicAssert.AreEqual(z.getopcodes("LD", "D", "(IY+33h)"), "FD 56 33");

            ClassicAssert.AreEqual(z.getopcodes("LD", "D", "20h"), "16 20");
            ClassicAssert.AreEqual(z.getopcodes("LD", "D", "a"), "57");

            ClassicAssert.AreEqual(z.getopcodes("LD", "DE", "(2345h)"), "ED 5B 45 23");
            ClassicAssert.AreEqual(z.getopcodes("LD", "DE", "1234h"), "11 34 12");
            ClassicAssert.AreEqual(z.getopcodes("LD", "E", "(HL)"), "5E");
            ClassicAssert.AreEqual(z.getopcodes("LD", "E", "(IX+aah)"), "DD 5E AA");
            ClassicAssert.AreEqual(z.getopcodes("LD", "E", "(IY+aah)"), "FD 5E AA");
            ClassicAssert.AreEqual(z.getopcodes("LD", "E", "ACh"), "1E AC");
            ClassicAssert.AreEqual(z.getopcodes("LD", "E", "b"), "58");

            ClassicAssert.AreEqual(z.getopcodes("LD", "H", "(HL)"), "66");
            ClassicAssert.AreEqual(z.getopcodes("LD", "H", "(IX+FFh)"), "DD 66 FF");
            ClassicAssert.AreEqual(z.getopcodes("LD", "H", "(IY+EEh)"), "FD 66 EE");
            ClassicAssert.AreEqual(z.getopcodes("LD", "H", "EEh"), "26 EE");
            ClassicAssert.AreEqual(z.getopcodes("LD", "H", "a"), "67");
            ClassicAssert.AreEqual(z.getopcodes("LD", "HL", "(45h)"), "2A 45 00");
            ClassicAssert.AreEqual(z.getopcodes("LD", "HL", "45h"), "21 45 00");
            ClassicAssert.AreEqual(z.getopcodes("LD", "I", "A"), "ED 47");
            ClassicAssert.AreEqual(z.getopcodes("LD", "IX", "(45h)"), "DD 2A 45 00");
            ClassicAssert.AreEqual(z.getopcodes("LD", "IX", "45h"), "DD 21 45 00");

            ClassicAssert.AreEqual(z.getopcodes("LD", "IY", "(45h)"), "FD 2A 45 00");
            ClassicAssert.AreEqual(z.getopcodes("LD", "IY", "45h"), "FD 21 45 00");

            ClassicAssert.AreEqual(z.getopcodes("LD", "L", "(HL)"), "6E");
            ClassicAssert.AreEqual(z.getopcodes("LD", "L", "(IX+ACh)"), "DD 6E AC");
            ClassicAssert.AreEqual(z.getopcodes("LD", "L", "(IY+ACh)"), "FD 6E AC");
            ClassicAssert.AreEqual(z.getopcodes("LD", "L", "EEh"), "2E EE");
            ClassicAssert.AreEqual(z.getopcodes("LD", "L", "b"), "68");
            ClassicAssert.AreEqual(z.getopcodes("LD", "R", "A"), "ED 4F");
            ClassicAssert.AreEqual(z.getopcodes("LD", "SP", "(45h)"), "ED 7B 45 00");
            ClassicAssert.AreEqual(z.getopcodes("LD", "SP", "HL"), "F9");
            ClassicAssert.AreEqual(z.getopcodes("LD", "SP", "IX"), "DD F9");
            ClassicAssert.AreEqual(z.getopcodes("LD", "SP", "IY"), "FD F9");
            ClassicAssert.AreEqual(z.getopcodes("LD", "SP", "45h"), "31 45 00");
            ClassicAssert.AreEqual(z.getopcodes("LDD", string.Empty, string.Empty), "ED A8");
            ClassicAssert.AreEqual(z.getopcodes("LDDR", string.Empty, string.Empty), "ED B8");
            ClassicAssert.AreEqual(z.getopcodes("LDI", string.Empty, string.Empty), "ED A0");
            ClassicAssert.AreEqual(z.getopcodes("LDIR", string.Empty, string.Empty), "ED B0");
            ClassicAssert.AreEqual(z.getopcodes("MULUB", "A", "a"), "ED F9");
            ClassicAssert.AreEqual(z.getopcodes("MULUW", "HL", "BC"), "ED C3");
            ClassicAssert.AreEqual(z.getopcodes("MULUW", "HL", "SP"), "ED F3");
            ClassicAssert.AreEqual(z.getopcodes("NEG", string.Empty, string.Empty), "ED 44");
            ClassicAssert.AreEqual(z.getopcodes("NOP", string.Empty, string.Empty), "00");
            ClassicAssert.AreEqual(z.getopcodes("OR", "(HL)", string.Empty), "B6");
            ClassicAssert.AreEqual(z.getopcodes("OR", "(IX+ACh)", string.Empty), "DD B6 AC");
            ClassicAssert.AreEqual(z.getopcodes("OR", "(IY+ACh)", string.Empty), "FD B6 AC");
            ClassicAssert.AreEqual(z.getopcodes("OR", "EEh", string.Empty), "F6 EE");
            ClassicAssert.AreEqual(z.getopcodes("OR", "a", string.Empty), "B7");

            ClassicAssert.AreEqual(z.getopcodes("OR", "A", "(HL)"), "B6");
            ClassicAssert.AreEqual(z.getopcodes("OR", "A", "(IX+ACh)"), "DD B6 AC");
            ClassicAssert.AreEqual(z.getopcodes("OR", "A", "(IY+ACh)"), "FD B6 AC");
            ClassicAssert.AreEqual(z.getopcodes("OR", "A", "EEh"), "F6 EE");
            ClassicAssert.AreEqual(z.getopcodes("OR", "A", "a"), "B7");

            ClassicAssert.AreEqual(z.getopcodes("OTDR", string.Empty, string.Empty), "ED BB");
            ClassicAssert.AreEqual(z.getopcodes("OTIR", string.Empty, string.Empty), "ED B3");
            ClassicAssert.AreEqual(z.getopcodes("OUT", "(C)", "A"), "ED 79");
            ClassicAssert.AreEqual(z.getopcodes("OUT", "(C)", "B"), "ED 41");
            ClassicAssert.AreEqual(z.getopcodes("OUT", "(C)", "C"), "ED 49");
            ClassicAssert.AreEqual(z.getopcodes("OUT", "(C)", "D"), "ED 51");
            ClassicAssert.AreEqual(z.getopcodes("OUT", "(C)", "E"), "ED 59");
            ClassicAssert.AreEqual(z.getopcodes("OUT", "(C)", "H"), "ED 61");
            ClassicAssert.AreEqual(z.getopcodes("OUT", "(C)", "L"), "ED 69");
            ClassicAssert.AreEqual(z.getopcodes("OUT", "(EEh)", "A"), "D3 EE");
            ClassicAssert.AreEqual(z.getopcodes("OUTD", string.Empty, string.Empty), "ED AB");
            ClassicAssert.AreEqual(z.getopcodes("OUTI", string.Empty, string.Empty), "ED A3");
            ClassicAssert.AreEqual(z.getopcodes("POP", "AF", string.Empty), "F1");
            ClassicAssert.AreEqual(z.getopcodes("POP", "BC", string.Empty), "C1");
            ClassicAssert.AreEqual(z.getopcodes("POP", "DE", string.Empty), "D1");
            ClassicAssert.AreEqual(z.getopcodes("POP", "HL", string.Empty), "E1");
            ClassicAssert.AreEqual(z.getopcodes("POP", "IX", string.Empty), "DD E1");
            ClassicAssert.AreEqual(z.getopcodes("POP", "IY", string.Empty), "FD E1");
            ClassicAssert.AreEqual(z.getopcodes("PUSH", "AF", string.Empty), "F5");
            ClassicAssert.AreEqual(z.getopcodes("PUSH", "BC", string.Empty), "C5");
            ClassicAssert.AreEqual(z.getopcodes("PUSH", "DE", string.Empty), "D5");
            ClassicAssert.AreEqual(z.getopcodes("PUSH", "HL", string.Empty), "E5");
            ClassicAssert.AreEqual(z.getopcodes("PUSH", "IX", string.Empty), "DD E5");
            ClassicAssert.AreEqual(z.getopcodes("PUSH", "IY", string.Empty), "FD E5");
            ClassicAssert.AreEqual(z.getopcodes("RES", "3", "(HL)"), "CB 9E");
            ClassicAssert.AreEqual(z.getopcodes("RES", "3", "(IX+ACh)"), "DD CB AC 9E");
            ClassicAssert.AreEqual(z.getopcodes("RES", "3", "(IY+ACh)"), "FD CB AC 9E");
            ClassicAssert.AreEqual(z.getopcodes("RES", "3", "a"), "CB 9F");
            ClassicAssert.AreEqual(z.getopcodes("RET", string.Empty, string.Empty), "C9");
            ClassicAssert.AreEqual(z.getopcodes("RET", "C", string.Empty), "D8");
            ClassicAssert.AreEqual(z.getopcodes("RET", "M", string.Empty), "F8");
            ClassicAssert.AreEqual(z.getopcodes("RET", "NC", string.Empty), "D0");
            ClassicAssert.AreEqual(z.getopcodes("RET", "NZ", string.Empty), "C0");
            ClassicAssert.AreEqual(z.getopcodes("RET", "P", string.Empty), "F0");
            ClassicAssert.AreEqual(z.getopcodes("RET", "PE", string.Empty), "E8");
            ClassicAssert.AreEqual(z.getopcodes("RET", "PO", string.Empty), "E0");
            ClassicAssert.AreEqual(z.getopcodes("RET", "Z", string.Empty), "C8");
            ClassicAssert.AreEqual(z.getopcodes("RETI", string.Empty, string.Empty), "ED 4D");
            ClassicAssert.AreEqual(z.getopcodes("RETN", string.Empty, string.Empty), "ED 45");
            ClassicAssert.AreEqual(z.getopcodes("RL", "(HL)", string.Empty), "CB 16");
            ClassicAssert.AreEqual(z.getopcodes("RL", "(IX+12h)", string.Empty), "DD CB 12 16");
            ClassicAssert.AreEqual(z.getopcodes("RL", "(IY+12h)", string.Empty), "FD CB 12 16");
            ClassicAssert.AreEqual(z.getopcodes("RL", "a", string.Empty), "CB 17");
            ClassicAssert.AreEqual(z.getopcodes("RLA", string.Empty, string.Empty), "17");
            ClassicAssert.AreEqual(z.getopcodes("RLC", "(HL)", string.Empty), "CB 06");
            ClassicAssert.AreEqual(z.getopcodes("RLC", "(IX+ACh)", string.Empty), "DD CB AC 06");
            ClassicAssert.AreEqual(z.getopcodes("RLC", "(IY+ACh)", string.Empty), "FD CB AC 06");
            ClassicAssert.AreEqual(z.getopcodes("RLC", "a", string.Empty), "CB 07");
            ClassicAssert.AreEqual(z.getopcodes("RLCA", string.Empty, string.Empty), "07");
            ClassicAssert.AreEqual(z.getopcodes("RLD", string.Empty, string.Empty), "ED 6F");
            ClassicAssert.AreEqual(z.getopcodes("RR", "(HL)", string.Empty), "CB 1E");
            ClassicAssert.AreEqual(z.getopcodes("RR", "(IX+ACh)", string.Empty), "DD CB AC 1E");
            ClassicAssert.AreEqual(z.getopcodes("RR", "(IY+ACh)", string.Empty), "FD CB AC 1E");
            ClassicAssert.AreEqual(z.getopcodes("RR", "b", string.Empty), "CB 18");
            ClassicAssert.AreEqual(z.getopcodes("RRA", string.Empty, string.Empty), "1F");
            ClassicAssert.AreEqual(z.getopcodes("RRC", "(HL)", string.Empty), "CB 0E");
            ClassicAssert.AreEqual(z.getopcodes("RRC", "(IX+ACh)", string.Empty), "DD CB AC 0E");
            ClassicAssert.AreEqual(z.getopcodes("RRC", "(IY+ACh)", string.Empty), "FD CB AC 0E");
            ClassicAssert.AreEqual(z.getopcodes("RRC", "b", string.Empty), "CB 08");
            ClassicAssert.AreEqual(z.getopcodes("RRCA", string.Empty, string.Empty), "0F");
            ClassicAssert.AreEqual(z.getopcodes("RRD", string.Empty, string.Empty), "ED 67");
            ClassicAssert.AreEqual(z.getopcodes("RST", "0", string.Empty), "C7");
            ClassicAssert.AreEqual(z.getopcodes("RST", "8H", string.Empty), "CF");
            ClassicAssert.AreEqual(z.getopcodes("RST", "10H", string.Empty), "D7");
            ClassicAssert.AreEqual(z.getopcodes("RST", "18H", string.Empty), "DF");
            ClassicAssert.AreEqual(z.getopcodes("RST", "20H", string.Empty), "E7");
            ClassicAssert.AreEqual(z.getopcodes("RST", "28H", string.Empty), "EF");
            ClassicAssert.AreEqual(z.getopcodes("RST", "30H", string.Empty), "F7");
            ClassicAssert.AreEqual(z.getopcodes("RST", "38H", string.Empty), "FF");
            ClassicAssert.AreEqual(z.getopcodes("SBC", "A", "(HL)"), "9E");
            ClassicAssert.AreEqual(z.getopcodes("SBC", "A", "(IX+ACh)"), "DD 9E AC");
            ClassicAssert.AreEqual(z.getopcodes("SBC", "A", "(IY+ACh)"), "FD 9E AC");
            ClassicAssert.AreEqual(z.getopcodes("SBC", "A", "EEh"), "DE EE");
            ClassicAssert.AreEqual(z.getopcodes("SBC", "A", "b"), "98");

            ClassicAssert.AreEqual(z.getopcodes("SBC", "HL", "BC"), "ED 42");
            ClassicAssert.AreEqual(z.getopcodes("SBC", "HL", "DE"), "ED 52");
            ClassicAssert.AreEqual(z.getopcodes("SBC", "HL", "HL"), "ED 62");
            ClassicAssert.AreEqual(z.getopcodes("SBC", "HL", "SP"), "ED 72");
            ClassicAssert.AreEqual(z.getopcodes("SCF", string.Empty, string.Empty), "37");
            ClassicAssert.AreEqual(z.getopcodes("SET", "3", "(HL)"), "CB DE");
            ClassicAssert.AreEqual(z.getopcodes("SET", "3", "(IX+ACh)"), "DD CB AC DE");
            ClassicAssert.AreEqual(z.getopcodes("SET", "3", "(IY+ACh)"), "FD CB AC DE");
            ClassicAssert.AreEqual(z.getopcodes("SET", "3", "a"), "CB DF");
            ClassicAssert.AreEqual(z.getopcodes("SLA", "(HL)", string.Empty), "CB 26");
            ClassicAssert.AreEqual(z.getopcodes("SLA", "(IX+33h)", string.Empty), "DD CB 33 26");
            ClassicAssert.AreEqual(z.getopcodes("SLA", "(IY+44h)", string.Empty), "FD CB 44 26");
            ClassicAssert.AreEqual(z.getopcodes("SLA", "a", string.Empty), "CB 27");
            ClassicAssert.AreEqual(z.getopcodes("SRA", "(HL)", string.Empty), "CB 2E");
            ClassicAssert.AreEqual(z.getopcodes("SRA", "(IX+11h)", string.Empty), "DD CB 11 2E");
            ClassicAssert.AreEqual(z.getopcodes("SRA", "(IY+22h)", string.Empty), "FD CB 22 2E");

            ClassicAssert.AreEqual(z.getopcodes("SRA", "a", string.Empty), "CB 2F");

            ClassicAssert.AreEqual(z.getopcodes("SRL", "(HL)", string.Empty), "CB 3E");
            ClassicAssert.AreEqual(z.getopcodes("SRL", "(IX+cch)", string.Empty), "DD CB CC 3E");
            ClassicAssert.AreEqual(z.getopcodes("SRL", "(IY+ddh)", string.Empty), "FD CB DD 3E");
            ClassicAssert.AreEqual(z.getopcodes("SRL", "b", string.Empty), "CB 38");
            ClassicAssert.AreEqual(z.getopcodes("SUB", "(HL)", string.Empty), "96");
            ClassicAssert.AreEqual(z.getopcodes("SUB", "(IX+CCh)", string.Empty), "DD 96 CC");
            ClassicAssert.AreEqual(z.getopcodes("SUB", "(IY+CCh)", string.Empty), "FD 96 CC");
            ClassicAssert.AreEqual(z.getopcodes("SUB", "30h", string.Empty), "D6 30");
            ClassicAssert.AreEqual(z.getopcodes("SUB", "a", string.Empty), "97");

            ClassicAssert.AreEqual(z.getopcodes("XOR", "(HL)", string.Empty), "AE");
            ClassicAssert.AreEqual(z.getopcodes("XOR", "(IX+5h)", string.Empty), "DD AE 05");
            ClassicAssert.AreEqual(z.getopcodes("XOR", "(IY+5h)", string.Empty), "FD AE 05");
            ClassicAssert.AreEqual(z.getopcodes("XOR", "50h", string.Empty), "EE 50");
            ClassicAssert.AreEqual(z.getopcodes("XOR", "b", string.Empty), "A8");
        }

        [Test]
        public void Labels1()
        {
            z.Reset();

            //Check labels work
            z.pushcommand("nop", string.Empty, string.Empty, string.Empty);
            z.pushcommand("nop", string.Empty, string.Empty, string.Empty);
            z.pushcommand("nop", string.Empty, string.Empty, string.Empty);
            z.pushcommand("nop", string.Empty, string.Empty, string.Empty);
            z.pushcommand("nop", string.Empty, string.Empty, string.Empty);
            z.pushlabel("test");
            z.fixlabel("test");
            z.pushcommand("LD", "A", "(test)", " LD A,(test)");
            z.link();
            // Test is at address 5 so expect 05 00 jump address
            ClassicAssert.AreEqual(z.bytes[6], 05);
            ClassicAssert.AreEqual(z.bytes[7], 00);

            z.parse(" LD HL,test", string.Empty);
            ClassicAssert.AreEqual(0x21, z.bytes[8]);
            ClassicAssert.AreEqual(00, z.bytes[9]);
            ClassicAssert.AreEqual(00, z.bytes[10]);
            z.link();
            ClassicAssert.AreEqual(z.bytes[9], 0x05);
            ClassicAssert.AreEqual(z.bytes[10], 00);

            z.parse(" LD HL,5+5", string.Empty);
            ClassicAssert.AreEqual(z.bytes[11], 0x21);
            ClassicAssert.AreEqual(z.bytes[12], 0x0A);
            ClassicAssert.AreEqual(z.bytes[13], 0x00);

            //z.matchbreak = true;
            z.parse("    LD HL,(test+5)", string.Empty);
            z.link();
            ClassicAssert.AreEqual(z.bytes[14], 0x2A);
            ClassicAssert.AreEqual(z.bytes[15], 0x0A);
            ClassicAssert.AreEqual(z.bytes[16], 0x00);

            // DD CB oo C6+8*b
            //z.parse( "    SET 3, (IX+5)",string.Empty);
            //Assert.AreEqual(z.bytes[17] , 0xDD);
            //Assert.AreEqual(z.bytes[18] , 0xCB);
            //Assert.AreEqual(z.bytes[19] , 0x05);
            //Assert.AreEqual(z.bytes[20] , 0xC6+8*3);

            z.link();
        }

        [Test]
        public void RAMLabels()
        {
            //NB ramstart will only take effect on a Reset()
            //and will be Reset by each call to parse
            //so to test ramlabels you need to feed in all the data in one go
            //as if it is read from a file
            z.ramstart = 0x4000;
            z.Reset();

            string lines = " .DATA \ntest: .db \ntest2: .db \n .CODE \n .ORG 0000\n ld hl,test \n ld hl,(test2)";

            z.parse(lines, string.Empty);
            z.link();
            z.finallink();

            ClassicAssert.AreEqual(0x21, z.bytes[0]);
            ClassicAssert.AreEqual(0x00, z.bytes[1]);
            ClassicAssert.AreEqual(0x40, z.bytes[2]);

            ClassicAssert.AreEqual(0x2A, z.bytes[3]);
            ClassicAssert.AreEqual(0x01, z.bytes[4]);
            ClassicAssert.AreEqual(0x40, z.bytes[5]);
        }

        //fail case extern not delcared
        [Test]
        public void Globals1()
        {
            z.ramstart = 0x4000;
            z.Reset();

            var wasCalled = false;
            z.DoErr += delegate (string file, int line, string description) { wasCalled = true; };

            string lines = " .global test \n nop\n nop\n nop\ntest: ld hl,test \n nop\n";
            z.parse(lines, string.Empty);
            z.link();
            z.PartialReset();

            ClassicAssert.IsFalse(wasCalled);

            lines = " nop\n nop\n nop\n ld hl,(test) \n nop\n";
            z.parse(lines, string.Empty);

            z.link();

            ClassicAssert.IsTrue(wasCalled);
        }

        //fail case global not declared
        [Test]
        public void Globals2()
        {
            z.ramstart = 0x4000;
            z.Reset();

            var wasCalled = false;
            z.DoErr += delegate (string file, int line, string description) { wasCalled = true; };

            string lines = " nop\n nop\n nop\ntest: ld hl,test \n nop\n";
            z.parse(lines, string.Empty);
            z.link();
            z.PartialReset();

            ClassicAssert.IsFalse(wasCalled);

            lines = " .extern test \n nop\n nop\n nop\n ld hl,(test) \n nop\n";
            z.parse(lines, string.Empty);

            z.link();

            ClassicAssert.IsFalse(wasCalled);

            z.finallink();

            ClassicAssert.IsTrue(wasCalled);
        }

        //correct syntax casse
        [Test]
        public void Globals3()
        {
            z.ramstart = 0x4000;
            z.Reset();

            var wasCalled = false;
            z.DoErr += delegate (string file, int line, string description) { wasCalled = true; };

            string lines = " .global test \n nop\n nop\n nop\ntest: ld hl,test \n nop\n";
            z.parse(lines, string.Empty);
            z.link();
            z.PartialReset();

            ClassicAssert.IsFalse(wasCalled);

            lines = " .extern test \n nop\n nop\n nop\n ld hl,(test) \n nop\n";
            z.parse(lines, string.Empty);

            z.link();

            ClassicAssert.IsFalse(wasCalled);

            z.finallink();

            ClassicAssert.IsFalse(wasCalled);
        }

        [Test]
        public void equs1()
        {
            z.ramstart = 0x4000;
            z.Reset();

            var wasCalled = false;
            z.DoErr += delegate (string file, int line, string description) { wasCalled = true; };

            string lines = "meh equ 5\nmeh2 .equ 6 nop\n nop\n nop\n ld a,meh \n ld a,meh2\n";

            z.parse(lines, string.Empty);
            ClassicAssert.IsFalse(wasCalled);

            //33 nn case

            ClassicAssert.AreEqual(0x3e, z.bytes[0]);
            ClassicAssert.AreEqual(0x05, z.bytes[1]);
            ClassicAssert.AreEqual(0x3e, z.bytes[2]);
            ClassicAssert.AreEqual(0x06, z.bytes[3]);
        }

        [Test]
        public void equsmath1()
        {
            z.ramstart = 0x4000;
            z.Reset();

            var wasCalled = false;
            z.DoErr += delegate (string file, int line, string description) { wasCalled = true; };

            string lines = "meh equ 5\nmeh2 .equ 6 nop\n nop\n nop\n ld a,meh + 1\n ld a,meh2+1\n";

            z.parse(lines, string.Empty);
            ClassicAssert.IsFalse(wasCalled);

            //33 nn case

            ClassicAssert.AreEqual(0x3e, z.bytes[0]);
            ClassicAssert.AreEqual(0x06, z.bytes[1]);
            ClassicAssert.AreEqual(0x3e, z.bytes[2]);
            ClassicAssert.AreEqual(0x07, z.bytes[3]);
        }

        [Test]
        public void equsmath2()
        {
            z.ramstart = 0x4000;
            z.Reset();

            var wasCalled = false;
            z.DoErr += delegate (string file, int line, string description) { wasCalled = true; };

            string lines = "meh equ 5\nmeh2 .equ 6 nop\n nop\n nop\n ld a,meh + 2 * 2\n ld a,meh2+1*2\n";

            z.parse(lines, string.Empty);
            ClassicAssert.IsFalse(wasCalled);

            //33 nn case

            ClassicAssert.AreEqual(0x3e, z.bytes[0]);
            ClassicAssert.AreEqual(0x09, z.bytes[1]);
            ClassicAssert.AreEqual(0x3e, z.bytes[2]);
            ClassicAssert.AreEqual(0x08, z.bytes[3]);
        }

        [Test]
        public void LabelMath1()
        {
            z.ramstart = 0x4000;
            z.Reset();

            var wasCalled = false;
            z.DoErr += delegate (string file, int line, string description) { wasCalled = true; };

            //string lines = "test: .db 10,20,30,40\n ld hl,(test+1) \n ";
            string lines = " ld hl,(test+1) \ntest: .db 10,20,30,40";

            z.parse(lines, string.Empty);
            ClassicAssert.IsFalse(wasCalled);

            z.link();
            ClassicAssert.IsFalse(wasCalled);

            //33 nn case

            ClassicAssert.AreEqual(42, z.bytes[0]);
            ClassicAssert.AreEqual(04, z.bytes[1]);
            ClassicAssert.AreEqual(00, z.bytes[2]);
            ClassicAssert.AreEqual(10, z.bytes[3]);
            ClassicAssert.AreEqual(20, z.bytes[4]);
        }

        [Test]
        public void LabelMath2()
        {
            z.ramstart = 0x4000;
            z.Reset();

            var wasCalled = false;
            z.DoErr += delegate (string file, int line, string description) { wasCalled = true; };

            string lines = " .global test\n nop\n nop\ntest: .db 10,20,30";

            z.parse(lines, string.Empty);
            ClassicAssert.IsFalse(wasCalled);

            z.link();
            ClassicAssert.IsFalse(wasCalled);

            lines = " .extern test\n nop\n nop\n ld a,(test+1)";

            z.PartialReset();
            z.parse(lines, string.Empty);
            ClassicAssert.IsFalse(wasCalled);

            z.link();
            ClassicAssert.IsFalse(wasCalled);

            z.finallink();
            ClassicAssert.IsFalse(wasCalled);
        }

        [Test]
        public void LabelMath3()
        {
            z.ramstart = 0x4000;
            z.Reset();

            var wasCalled = false;
            z.DoErr += delegate (string file, int line, string description) { wasCalled = true; };

            string lines = "CHLEVS:         .ds     5\n ld DE,CHLEVS+1";
            z.parse(lines, string.Empty);
            ClassicAssert.IsFalse(wasCalled);

            z.link();
            ClassicAssert.IsFalse(wasCalled);

            z.finallink();
            ClassicAssert.IsFalse(wasCalled);
        }

        [Test]
        public void DefineData1()
        {
            z.ramstart = 0x4000;
            z.Reset();

            var wasCalled = false;
            z.DoErr += delegate (string file, int line, string description) { wasCalled = true; };

            string lines = "test: .db 10h,20h,30h,40h\ntest1: .db 'Hello World',0";
            z.parse(lines, string.Empty);
            ClassicAssert.IsFalse(wasCalled);

            ClassicAssert.AreEqual(0x10, z.bytes[0]);
            ClassicAssert.AreEqual(0x20, z.bytes[1]);
            ClassicAssert.AreEqual(0x30, z.bytes[2]);
            ClassicAssert.AreEqual(0x40, z.bytes[3]);
            ClassicAssert.AreEqual('H', z.bytes[4]);
            ClassicAssert.AreEqual('e', z.bytes[5]);
            ClassicAssert.AreEqual('l', z.bytes[6]);
            ClassicAssert.AreEqual('l', z.bytes[7]);
            ClassicAssert.AreEqual('o', z.bytes[8]);
            ClassicAssert.AreEqual(' ', z.bytes[9]);
            ClassicAssert.AreEqual('W', z.bytes[10]);
            ClassicAssert.AreEqual('o', z.bytes[11]);
            ClassicAssert.AreEqual('r', z.bytes[12]);
            ClassicAssert.AreEqual('l', z.bytes[13]);
            ClassicAssert.AreEqual('d', z.bytes[14]);
            ClassicAssert.AreEqual(0, z.bytes[15]);
        }

        [Test]
        public void Labels2()
        {
            z.ramstart = 0x4000;
            z.Reset();

            var wasCalled = false;
            z.DoErr += delegate (string file, int line, string description) { wasCalled = true; };

            string lines = "test: .db 10h,20h,30h,40h\n ld ix,test";
            z.parse(lines, string.Empty);
            ClassicAssert.IsFalse(wasCalled);

            z.link();
            ClassicAssert.IsFalse(wasCalled);
        }
    }
}
