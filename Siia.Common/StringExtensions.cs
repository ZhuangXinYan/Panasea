using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.Common
{
    public static class StringExtensions
    {
        public static string FormatCell(this string str)
        {
            return str.Replace("\n", "").Replace("\r\n", "").Replace(" ", "");
        }
    }
}
