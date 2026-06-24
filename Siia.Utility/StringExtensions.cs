using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.Utility
{
    public static class StringExtensions
    {
        public static string FormatCell(this string str)
        {
            return str.Replace("\n", "").Replace("\r\n", "").Replace(" ", "");
        }
    }
}
