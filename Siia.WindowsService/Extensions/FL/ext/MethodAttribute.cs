using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsService.Extensions.FL.ext
{
    [AttributeUsage(AttributeTargets.Field)]
    public class MethodAttribute : Attribute
    {
        public MethodAttribute(string method)
        {
            Method = Method;
        }

        public string Method { get; set; }
    }
}
