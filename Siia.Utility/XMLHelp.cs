using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Siia.Utility
{
    public static class XMLHelp
    {
        /// <summary>
        /// 加载数据
        /// </summary>
        /// <typeparam name="TView"></typeparam>
        /// <param name="model"></param>
        /// <param name="doc"></param>
        /// <returns></returns>
        public static TView LoadModel<TView>(this TView model, XmlNode node) where TView : class
        {
            var type = typeof(TView);

            foreach (var p in type.GetProperties())
            {
                var _text = node[p.Name]?.InnerText;

                if (_text != null)
                {
                    p.SetValue(model, _text);
                }
            }

            return model;
        }

    }
}
