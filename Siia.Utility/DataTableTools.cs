using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Reflection;
using System.Text;

namespace Siia.Utility
{
    public class DataTableTools
    {
        /// <summary>
        /// 判断DataTable是否为Null
        /// </summary>
        /// <param name="ds"></param>
        /// <returns></returns>
        public static bool DataTableIsNull(DataTable dt)
        {
            if (null != dt && dt.Columns.Count != 0 && dt.Rows.Count != 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        public static DataTable GetTableData(string[] Columns, DataTable Data)
        {
            DataTable tab = new DataTable();
            foreach (string col in Columns)
            {
                tab.Columns.Add(col);
            }
            foreach (DataRow dr in Data.Rows)
            {
                DataRow drt = tab.NewRow();
                foreach (string col in Columns)
                {
                    drt[col] = dr[col];
                }
                tab.Rows.Add(drt);
            }
            return tab;
        }

        /// <summary>
        /// 检查DataTable 是否有数据行
        /// </summary>
        /// <param name="dt">DataTable</param>
        /// <returns></returns>
        public static bool IsHaveRows(DataTable dt)
        {
            if (dt != null && dt.Rows.Count > 0)
                return true;

            return false;
        }
        /// <summary>
        /// 针对DataTable表头与实体一致的转换
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="table"></param>
        /// <returns></returns>
        public static IList<T> DataTableToListA<T>(DataTable table)
            where T : class
        {
            if (!IsHaveRows(table))
                return new List<T>();

            IList<T> list = new List<T>();
            T model = default(T);
            foreach (DataRow dr in table.Rows)
            {
                model = Activator.CreateInstance<T>();

                foreach (DataColumn dc in dr.Table.Columns)
                {
                    object drValue = dr[dc.ColumnName];
                    PropertyInfo pi = model.GetType().GetProperty(dc.ColumnName);

                    if (pi != null && pi.CanWrite && (drValue != null && !Convert.IsDBNull(drValue)))
                    {
                        pi.SetValue(model, drValue, null);
                    }
                }

                list.Add(model);
            }
            return list;
        }
        /// <summary>
        /// 针对不包含实体属性的datatable转换,实体类要定义description
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="table"></param>
        /// <returns></returns>
        public static IList<T> DataTableToListB<T>(DataTable table)
            where T : class
        {
            if (!IsHaveRows(table))
                return new List<T>();

            IList<T> list = new List<T>();
            T model = default(T);

            for (int i = 1; i < table.Rows.Count; i++)//去除标题行
            {
                model = Activator.CreateInstance<T>();
                var propertys = model.GetType().GetProperties(); // 获得此模型的公共属性     
                foreach (var pi in propertys)
                {
                    var des = ((DescriptionAttribute)Attribute.GetCustomAttribute(pi, typeof(DescriptionAttribute)))?.Description;// 属性值
                    if (table.Columns.Contains(des))
                    {
                        object value = table.Rows[i][des];
                        if (value != DBNull.Value)
                        {
                            switch (pi.PropertyType.ToString())
                            {
                                case "System.DateTime":
                                case "System.Nullable`1[System.DateTime]":
                                    pi.SetValue(model, Convert.ToDateTime(value), null);
                                    break;
                                default:
                                    pi.SetValue(model, value, null);
                                    break;
                            }


                        }

                    }
                }
                list.Add(model);
            }
            return list;
        }

    }
}
