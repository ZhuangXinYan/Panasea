using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Text;
using System.Linq;

namespace Siia.Common
{
    public class GetEnumOPtionsHelp
    {
        /// <summary>
        /// 获取泛型信息做下拉选项
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="EnumType"></param>
        /// <param name="AddSelect">是否添加请选择项</param>
        /// <returns></returns>
        public static IEnumerable<IntOptionView> GetEnumOPtions<T>(bool? AddSelect = true) where T : Enum
        {
            var result = new List<IntOptionView>() { };
            var _result = new List<StringOptionView>();
            var _result1 = new List<IntOptionView>();

            if (AddSelect ?? false)
            {
                result.Add(new IntOptionView { text = "请选择" });
            }
           

            FieldInfo[] fields = typeof(T).GetFields();
            foreach (FieldInfo field in fields)
            {
                if (field.FieldType.IsEnum)
                {
                    object[] attr = field.GetCustomAttributes(typeof(DescriptionAttribute), false);
                    string description = attr.Length == 0 ? field.Name : ((DescriptionAttribute)attr[0]).Description;
                    _result.Add(new StringOptionView() { value = field.Name, text = description });
                }
            }

            foreach (var temp in Enum.GetValues(typeof(T)))
            {
                _result1.Add(new IntOptionView() { value = Convert.ToInt32(temp), text = ((T)temp).ToString() });
            }

            var _list = from p in _result
                        join m in _result1
                        on p.value equals m.text
                        select new IntOptionView
                        {
                            value = m.value,
                            text = p.text
                        };
            result.AddRange(_list);
            return result;
        }


        /// <summary>
        /// 获取泛型信息做下拉选项
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="EnumType"></param>
        /// <param name="AddSelect">是否添加请选择项</param>
        /// <returns></returns>
        public static IEnumerable<StringOptionView> GetEnumStringOPtions<T>(bool? AddSelect = true) where T : Enum
        {
            var result = new List<StringOptionView>() { };

            if (AddSelect ?? false)
            {
                result.Add(new StringOptionView { text = "请选择" });
            }

            foreach (var temp in Enum.GetValues(typeof(T)))
            {
                result.Add(new StringOptionView { value = ((T)temp).ToString(), text = ((T)temp).ToString() });
            }

            return result;
        }

    }


    /// <summary>
    /// 选项视图，用户下拉框的选项
    /// </summary>
    public class Option<T>
    {
        /// <summary>
        /// 值
        /// </summary>
        public T value { get; set; }

        /// <summary>
        /// 文本
        /// </summary>
        public string text { get; set; }
    }

    /// <summary>
    /// 选择
    /// </summary>
    public class IntOptionView : Option<int?> { }

    public class LongOptionView : Option<long?> { }
    /// <summary>
    /// 选择
    /// </summary>
    public class StringOptionView : Option<string> { }
}
