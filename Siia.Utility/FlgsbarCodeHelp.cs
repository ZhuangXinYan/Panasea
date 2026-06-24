using System.Collections.Generic;
using System.Linq;

namespace Siia.Utility
{
    /// <summary>
    /// 验证码方法  2021-04-06  由于添加10位以01开头的外部单件码，与原长度为10的箱码发生冲突，故移除物流码常量，添加静态物流码判断方法
    /// </summary>
    public class FlgsbarCodeHelp
    {
        /// <summary>
        /// 箱码长度
        /// </summary>
        private const int MiddleCodeLength = 10;

        /// <summary>
        /// 件码长度
        /// </summary>
        private const int SingleCodeLength = 12;

        /// <summary>
        /// 国产码长度
        /// </summary>
        private const int ExternalCodeLength = 8;

        /// <summary>
        /// 国产码长度  针对长度为10的国产码
        /// </summary>
        private const int NExternalCodeLength = 10;

        /// <summary>
        /// 针对长度为10的国产码的头
        /// </summary>
        private const string ExternalHead = "0";

        /// <summary>
        /// 验证国产外部码
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public static bool IsExternalCode(string code)
        {

            if (string.IsNullOrEmpty(code))
            {
                return false;
            }

            if ((code ?? "").Length == ExternalCodeLength && new List<char>() { 'F', '8', '9', 'C', '3', '7', 'Q' }.Any(p => code.ToUpper().First() == p))
            {
                return true;
            }

            //物流码10位以01开头可以导入
            if ((code ?? "").Length == NExternalCodeLength && code.ToUpper().StartsWith(ExternalHead))
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 是国产码或者有防伪标的单件码
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public static bool IsSingleOrExternalCode(string code)
        {
            return (IsExternalCode(code) || IsSingleCode(code));
        }

        /// <summary>
        /// 判断是否为有防伪标的单件码
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public static bool IsSingleCode(string code)
        {
            return ((code ?? "").Length == SingleCodeLength && !IsExternalCode(code ?? ""));
        }

        /// <summary>
        /// 判断是否为10位箱码
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public static bool IsMiddleCode(string code)
        {
            return ((code ?? "").Length == MiddleCodeLength && !IsExternalCode(code ?? ""));
        }

        /// <summary>
        /// 系统可用的物流码
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public static bool IsFlgsbarCode(string code)
        {
            return (IsSingleOrExternalCode(code) || IsMiddleCode(code));
        }

        /// <summary>
        /// 包含防伪码的件码或者包含防伪码的件码的箱码
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public static bool IsHaveAntifakeCode(string code)
        {
            return IsSingleCode(code) || IsMiddleCode(code);
        }
    }
}
