using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.Common
{
    public class DebugHelp
    {
        /// <summary>
        /// 是否调试状态
        /// </summary>
        public static bool IsDebug
        {
            get
            {
#if DEBUG
                return true;
#else
                    return false;
#endif
            }
        }
    }
}
