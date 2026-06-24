using System;
using System.Runtime;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Siia.AdminWeb
{
    [AttributeUsage(AttributeTargets.Method)]
    public class LogInfoAttribute : Attribute
    {
        public string LogText { get; private set; }

        public LogInfoAttribute(string text)
        {
            this.LogText = text;
        }

    }
}
