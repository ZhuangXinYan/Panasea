using NPOI.HPSF;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Siia.Common
{
    public class NPOIHelper
    {
        /// <summary>
        /// DataTable导出到Excel文件
        /// </summary>
        /// <param name="dtSource">源DataTable</param>
        /// <param name="strHeaderText">表头文本</param>
        /// <param name="strFileName">保存位置</param>
        public static void Export(DataTable dtSource, string strHeaderText, string strFileName, string[] columnNames)
        {
            using (var ms = Export(dtSource, strHeaderText, columnNames))
            {
                using (var fs = new FileStream(strFileName, FileMode.Create, FileAccess.Write))
                {
                    var data = ms.ToArray();
                    fs.Write(data, 0, data.Length);
                    fs.Flush();
                }
            }
        }

        /// DataTable导出到Excel的MemoryStream
        /// </summary>
        /// <param name="dtSource">源DataTable</param>
        /// <param name="strHeaderText">表头文本</param>
        /// <param name="columnNames">列名</param>
        public static MemoryStream Export(DataTable dtSource, string strHeaderText, string[] columnNames, double widthTimes = 1.0)
        {
            if (columnNames != null && columnNames.Length != dtSource.Columns.Count)
            {
                throw new ArgumentException("参数不正确:columnNames,数组元素的个数需要和数据源列的数量相同!");
            }

            if (dtSource != null && dtSource.Rows.Count > 1048576)
            {
                throw new ArgumentException("xlsx导出只支持1048576行，数据量过大!");
            }


            var workbook = new XSSFWorkbook();
            var sheet = workbook.CreateSheet();

            #region 右击文件 属性信息
            //{
            //    var dsi = PropertySetFactory.CreateDocumentSummaryInformation();
            //    dsi.Company = "上海驰亚防伪科技有限公司";
            //    workbook.DocumentSummaryInformation = dsi;

            //    var si = PropertySetFactory.CreateSummaryInformation();
            //    si.Author = "技术部";
            //    si.Title = strHeaderText;
            //    si.CreateDateTime = DateTime.Now;
            //    workbook.SummaryInformation = si;
            //}
            #endregion

            var dateStyle = workbook.CreateCellStyle();
            var format = workbook.CreateDataFormat();
            dateStyle.DataFormat = format.GetFormat("yyyy-mm-dd HH:mm:ss");

            ICellStyle style0 = workbook.CreateCellStyle();
            IDataFormat dataformat = workbook.CreateDataFormat();
            //style0.DataFormat = dataformat.GetFormat("@");\
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);    //使用gb2312读文本报错 .NET Core 在默认情况下是没有注册EncodeProvider，需要我们们手动自己去注册
            //取得列宽
            var arrColWidth = new int[columnNames.Length];
            for (var i = 0; i < arrColWidth.Length; i++)
            {
                arrColWidth[i] = Encoding.GetEncoding(936).GetBytes(columnNames[i].ToString()).Length;
            }

            for (var i = 0; i < dtSource.Rows.Count; i++)
            {
                for (var j = 0; j < dtSource.Columns.Count; j++)
                {
                    var intTemp = Encoding.GetEncoding(936).GetBytes(dtSource.Rows[i][j].ToString()).Length;
                    if (intTemp > arrColWidth[j])
                    {
                        arrColWidth[j] = intTemp;
                    }
                }
            }

            //取得标题的宽
            var HeaderWidth = (int)((Encoding.GetEncoding(936).GetBytes(strHeaderText.ToString()).Length) * 256 * 2 * widthTimes);
            var colsAllWidth = 0;
            var colWidth = 0;
            for (var i = 0; i < arrColWidth.Length; i++)
            {
                colsAllWidth += (int)(arrColWidth[i] * 256 * widthTimes);
            }
            if (HeaderWidth > colsAllWidth)
            {
                colWidth = (int)(1.0 * (HeaderWidth - colsAllWidth) / dtSource.Columns.Count) + 1;
            }

            //var rowIndex = 0;

            var rowIndex = string.IsNullOrEmpty(strHeaderText) ? 1 : 2;
            //导出模板 写入表头
            CreateHead(sheet, strHeaderText, dtSource, columnNames, arrColWidth, widthTimes, colWidth);

            if (dtSource != null && dtSource.Rows.Count > 0)
            {
                foreach (DataRow row in dtSource.Rows)
                {
                    #region 新建表，填充表头，填充列头，样式
                    //if (rowIndex == 65535 || rowIndex == 0)
                    //{
                    //    if (rowIndex != 0)
                    //    {
                    //        sheet = workbook.CreateSheet();
                    //    }

                    //    CreateHead(sheet, strHeaderText, dtSource, columnNames, arrColWidth, widthTimes, colWidth);

                    //    rowIndex = 2;
                    //}
                    #endregion


                    #region 填充内容
                    var dataRow = sheet.CreateRow(rowIndex);
                    foreach (DataColumn column in dtSource.Columns)
                    {
                        var newCell = dataRow.CreateCell(column.Ordinal);

                        var drValue = row[column].ToString();

                        switch (column.DataType.ToString())
                        {
                            case "System.String"://字符串类型
                                                 //newCell.SetCellType(CellType.String);
                                newCell.CellStyle = style0;
                                newCell.SetCellValue(drValue);
                                break;
                            case "System.DateTime"://日期类型
                                DateTime dateV;
                                DateTime.TryParse(drValue, out dateV);
                                if (!String.IsNullOrEmpty(drValue))
                                    newCell.SetCellValue(dateV.ToString("yyyy-MM-dd HH:mm:ss"));
                                else
                                    newCell.SetCellValue(drValue);
                                newCell.CellStyle = dateStyle;//格式化显示
                                break;
                            case "System.Boolean"://布尔型
                                var boolV = false;
                                bool.TryParse(drValue, out boolV);
                                newCell.SetCellValue(boolV);
                                break;
                            case "System.Int16"://整型
                            case "System.Int32":
                            case "System.Int64":
                            case "System.Byte":
                            case "System.Single":
                                var intV = 0;
                                int.TryParse(drValue, out intV);
                                newCell.SetCellValue(intV);
                                break;
                            case "System.Decimal"://浮点型
                            case "System.Double":
                                double doubV = 0;
                                double.TryParse(drValue, out doubV);
                                newCell.SetCellValue(doubV);
                                break;
                            case "System.DBNull"://空值处理
                                newCell.SetCellValue("");
                                break;
                            default:
                                newCell.SetCellValue("");
                                break;
                        }

                    }
                    #endregion

                    rowIndex++;
                }
            }

            using (var ms = new MemoryStream())
            {
                workbook.Write(ms);
                ms.Flush();
                //ms.Position = 0;
                ms.Close();

                //sheet.Dispose();
                //workbook.Dispose();//一般只用写这一个就OK了，他会遍历并释放所有资源，但当前版本有问题所以只释放sheet
                return ms;
            }
        }

        public static void CreateHead(ISheet sheet, string strHeaderText, DataTable dtSource, string[] columnNames, int[] arrColWidth, double widthTimes, int colWidth)
        {
            #region 表头及样式
            {
                var headerRow = sheet.CreateRow(0);
                headerRow.HeightInPoints = 25;
                headerRow.CreateCell(0).SetCellValue(strHeaderText);

                var headStyle = sheet.Workbook.CreateCellStyle();
                headStyle.Alignment = HorizontalAlignment.Center;
                var font = sheet.Workbook.CreateFont();
                font.IsBold = true;
                font.FontHeightInPoints = 20;
                headStyle.SetFont(font);
                headerRow.GetCell(0).CellStyle = headStyle;
                sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, dtSource.Columns.Count - 1));
            }
            #endregion


            #region 列头及样式
            {
                var headerRow = sheet.CreateRow(1);
                var headStyle = sheet.Workbook.CreateCellStyle();
                headStyle.Alignment = HorizontalAlignment.Center;
                var font = sheet.Workbook.CreateFont();
                font.FontHeightInPoints = 10;
                font.IsBold = true;
                headStyle.SetFont(font);

                foreach (DataColumn column in dtSource.Columns)
                {
                    var columnName = column.ColumnName;
                    if (columnNames != null)
                    {
                        columnName = columnNames[column.Ordinal];
                    }
                    headerRow.CreateCell(column.Ordinal).SetCellValue(columnNames[column.Ordinal]);
                    headerRow.GetCell(column.Ordinal).CellStyle = headStyle;

                    if (arrColWidth[column.Ordinal] > 255)
                    {
                        arrColWidth[column.Ordinal] = 255;
                    }

                    //设置列宽
                    sheet.SetColumnWidth(column.Ordinal, (int)((arrColWidth[column.Ordinal] + 1) * 256 * widthTimes + colWidth));
                }
            }
            #endregion
        }



        #region List泛型集合转换为DataTable
        /// <summary>
        /// 将泛型集合类转换成DataTable
        /// </summary>
        /// <typeparam name="T">集合项类型</typeparam>
        /// <param name="list">集合</param>
        /// <returns>数据集(表)</returns>
        public static DataTable ToDataTable<T>(IList<T> list)
        {
            return ToDataTable<T>(list, null);
        }

        /// <summary>
        /// 将泛型集合类转换成DataTable
        /// </summary>
        /// <typeparam name="T">集合项类型</typeparam>
        /// <param name="list">集合</param>
        /// <param name="propertyName">需要返回的列的列名</param>
        /// <returns>数据集(表)</returns>
        public static DataTable ToDataTable<T>(IList<T> list, params string[] propertyName)
        {

            var propertys = typeof(T).GetProperties();
            var propertysActual = new List<PropertyInfo>();//实际属性
            if (propertyName != null)
            {
                foreach (var Name in propertyName)
                {
                    propertysActual.Add(propertys.FirstOrDefault(v => v.Name == Name));
                }
            }
            else
            {
                propertysActual.AddRange(propertys);
            }

            var result = new DataTable();
            //获取表的列

            foreach (var pi in propertysActual)
            {
                result.Columns.Add(pi.Name);
            }
            //获取数据
            if (list != null && list.Count > 0)
            {
                for (var i = 0; i < list.Count; i++)
                {
                    var tempList = new ArrayList();
                    foreach (var pi in propertysActual)
                    {
                        var obj = pi.GetValue(list[i], null);
                        //如果是枚举类型，获取枚举的描述
                        if (pi.PropertyType.BaseType.Name == "Enum")
                        {
                            obj = GetEnumDescription(obj as Enum);
                        }
                        tempList.Add(obj);
                    }
                    var array = tempList.ToArray();
                    result.LoadDataRow(array, true);
                }
            }
            return result;
        }

        //获取枚举的描述
        public static string GetEnumDescription(Enum en)
        {
            var t = en.GetType();
            var finfo = t.GetField(en.ToString());
            if (finfo == null)
            {
                return "";
            }
            var attr = finfo.GetCustomAttributes(typeof(DescriptionAttribute), false);
            if (attr == null)
            {
                return "";
            }
            return (attr as DescriptionAttribute[])[0].Description;
        }

        //根据枚举的Description转换为值
        public static int? GetEnumValueByDescription(Type t, string Description)
        {
            if (string.IsNullOrEmpty(Description))
            {
                return null;
            }
            var fInfos = t.GetFields();
            foreach (var fInfo in fInfos)
            {
                var attr = fInfo.GetCustomAttributes(typeof(DescriptionAttribute), false) as DescriptionAttribute[];
                foreach (var de in attr)
                {
                    if (de.Description == Description)
                    {
                        return Convert.ToInt32(fInfo.GetValue(t));
                    }
                }
            }
            return null;


        }



        /// <summary>
        /// DataSetToList
        /// </summary>
        /// <typeparam name="T">转换类型</typeparam>
        /// <param name="ds">一个DataSet实例，也就是数据源</param>
        /// <param name="tableIndext">DataSet容器里table的下标，只有用于取得哪个table，也就是需要转换表的索引</param>
        /// <returns></returns>
        public static List<T> DataSetToList<T>(DataSet ds, int tableIndext)
        {
            //确认参数有效
            if (ds == null || ds.Tables.Count <= 0 || tableIndext < 0)
            {
                return null;
            }
            var dt = ds.Tables[tableIndext]; //取得DataSet里的一个表dt

            return DataTableToList<T>(dt);

        }


        public static List<T> DataTableToList<T>(DataTable dt, string[] columNames = null)
        {

            var list = new List<T>(); //实例化一个list
            if (columNames != null && dt.Columns.Count != columNames.Length)
            {
                return list;
            }
            for (var i = 0; i < dt.Rows.Count; i++)
            {
                //创建泛型对象。为什么这里要创建一个泛型对象呢？是因为目前我不确定泛型的类型。
                var t = Activator.CreateInstance<T>();
                //或者写成这样，同样也是创建一个发泛型对象。
                //t = default(T);

                //获取t对象类型的所有公有属性
                var tMembersAll = t.GetType().GetProperties();


                for (var j = 0; j < dt.Columns.Count; j++)  // 1 2 3
                {
                    var ColumnName = dt.Columns[j].ColumnName.ToUpper();
                    if (columNames != null)
                    {
                        ColumnName = columNames[j].ToUpper();
                    }
                    //遍历tMembersAll
                    var tMember = tMembersAll.ToList().FirstOrDefault(v => v.Name.ToUpper() == ColumnName);
                    if (tMember != null)
                    {
                        //dt.Rows[i][j]表示取dt表里的第i行的第j列；DBNull是指数据库中当一个字段没有被设置值的时候的值，相当于数据库中的“空值”。 
                        if (dt.Rows[i][j] != DBNull.Value)
                        {
                            var str = "" + dt.Rows[i][j];
                            if (tMember.PropertyType.Name == "Nullable`1" && str == "")
                            {
                                //可空类型
                                tMember.SetValue(t, null, null);
                            }
                            else
                            {
                                var proFullName = tMember.PropertyType.FullName;
                                if (proFullName.Contains("DateTime"))
                                {
                                    //日期
                                    DateTime dateV;
                                    DateTime.TryParse(str, out dateV);

                                    tMember.SetValue(t, dateV, null);
                                }
                                else if (proFullName.Contains("Boolean"))
                                {
                                    //布尔
                                    var boolV = false;
                                    switch (str.Trim())
                                    {
                                        case "是":
                                            str = System.Boolean.TrueString;
                                            break;
                                        case "否":
                                            str = System.Boolean.FalseString;
                                            break;
                                        default:
                                            break;
                                    }


                                    bool.TryParse(str, out boolV);
                                    tMember.SetValue(t, boolV, null);
                                }
                                else if (proFullName.Contains("Int16") || proFullName.Contains("Int32") || proFullName.Contains("Int64") || proFullName.Contains("Byte"))
                                {
                                    //整型
                                    var intV = 0;
                                    int.TryParse(str, out intV);
                                    tMember.SetValue(t, intV, null);
                                }
                                else if (proFullName.Contains("Decimal") || proFullName.Contains("Double"))
                                {
                                    //浮点型
                                    var intV = 0;
                                    int.TryParse(str, out intV);
                                    tMember.SetValue(t, intV, null);
                                }
                                else
                                {
                                    var obj = dt.Rows[i][j];
                                    if (tMember.PropertyType.BaseType.Name == "Enum" && !Enum.IsDefined(tMember.PropertyType, obj))
                                    {
                                        obj = GetEnumValueByDescription(tMember.PropertyType, "" + dt.Rows[i][j]);
                                    }

                                    tMember.SetValue(t, obj, null);
                                }
                            }

                            //SetValue是指：将指定属性设置为指定值。 tMember是T泛型对象t的一个公有成员，整条代码的意思就是：将dt.Rows[i][j]赋值给t对象的tMember成员,参数详情请参照http://msdn.microsoft.com/zh-cn/library/3z2t396t(v=vs.100).aspx/html
                        }
                        else
                        {
                            tMember.SetValue(t, null, null);
                        }
                    }
                }

                list.Add(t);
            }
            return list;
        }

        /// <summary>
        /// 将泛型集合类转换成DataTable
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <param name="DateTimeFormat">时间格式，默认 yyyy-MM-dd </param>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        public static DataTable ToDataTableDataFormat<T>(IList<T> list, string DateTimeFormat = "yyyy-MM-dd", params string[] propertyName)
        {
            var propertys = typeof(T).GetProperties();
            var propertysActual = new List<PropertyInfo>();//实际属性
            if (propertyName != null)
            {
                foreach (var name in propertyName)
                {
                    foreach (var propertyInfo in propertys)
                    {
                        if (propertyInfo.Name == name)
                        {
                            propertysActual.Add(propertyInfo);
                        }
                    }
                    //propertysActual.Add(propertys.FirstOrDefault(v => v.Name == name));
                }
            }
            else
            {
                propertysActual.AddRange(propertys);
            }

            var result = new DataTable();
            //获取表的列

            foreach (var pi in propertysActual)
            {
                //result.Columns.Add(pi.Name,pi.PropertyType);
                if (pi.PropertyType.BaseType.Name == "Enum" || pi.PropertyType.FullName.ToLower().Contains("boolean"))
                {
                    result.Columns.Add(pi.Name);
                    continue;
                }
                Type colType = pi.PropertyType;
                if (colType.IsGenericType && colType.GetGenericTypeDefinition() == typeof(Nullable<>))
                {
                    colType = colType.GetGenericArguments()[0];
                    if (colType.BaseType.FullName.Contains("Enum"))
                    {
                        result.Columns.Add(pi.Name);
                        continue;
                    }
                }
                result.Columns.Add(pi.Name, colType);
            }
            //获取数据
            if (list != null && list.Count > 0)
            {
                for (var i = 0; i < list.Count; i++)
                {
                    var tempList = new ArrayList();
                    foreach (var pi in propertysActual)
                    {
                        var obj = pi.GetValue(list[i], null);
                        //如果是枚举类型，获取枚举的描述
                        if (pi.PropertyType.BaseType.Name == "Enum")
                        {
                            obj = GetEnumDescription(obj as Enum);
                        }
                        else if (pi.PropertyType.FullName.ToLower().Contains("boolean"))
                        {
                            obj = obj != null && (bool)obj ? "是" : "否";
                        }
                        else if (pi.PropertyType.FullName.ToLower().Contains("datetime"))
                        {
                            obj = (obj != null ? Convert.ToDateTime(obj).ToString(DateTimeFormat) : null);
                        }
                        tempList.Add(obj);
                    }
                    var array = tempList.ToArray();
                    result.LoadDataRow(array, true);
                }
            }
            return result;
        }
        #endregion


        #region 导入

        /// <summary>
        /// 由Excel导入DataTable
        /// </summary>
        /// <param name="excelFileStream">Excel文件流</param>
        /// <param name="fileName">文件名</param>
        /// <param name="sheetIndex">Excel工作表索引</param>
        /// <param name="headerRowIndex">Excel表头行索引[以第几行为题头]</param>
        /// <param name="dataRowIndex"></param>
        /// <returns>DataTable</returns>
        public static DataTable ImportDataTableFromExcel(Stream excelFileStream, string fileName, int sheetIndex, int headerRowIndex, int dataRowIndex = 2)
        {
            IWorkbook workbook;
            if (fileName.Contains(".xlsx"))//07以上创建的office文件
            {
                workbook = new XSSFWorkbook(excelFileStream);
            }
            else
            {
                workbook = new HSSFWorkbook(excelFileStream);
            }

            var sheet = workbook.GetSheetAt(sheetIndex);

            var table = new DataTable();

            var headerRow = sheet.GetRow(headerRowIndex);
            int cellCount = headerRow.LastCellNum;

            for (int i = headerRow.FirstCellNum; i < cellCount; i++)
            {
                if (headerRow.GetCell(i) == null || headerRow.GetCell(i).StringCellValue.Trim() == "")
                {
                    // 如果遇到第一个空列，则不再继续向后读取
                    cellCount = i + 1;
                    break;
                }
                var column = new DataColumn(headerRow.GetCell(i).StringCellValue);
                table.Columns.Add(column);
            }

            for (var i = sheet.FirstRowNum + dataRowIndex; i <= sheet.LastRowNum; i++)//这里做过修改sheet.FirstRowNum + 1
            {
                var row = sheet.GetRow(i);
                if (row == null || row.GetCell(0) == null || row.GetCell(0).ToString().Trim() == "")
                {
                    // 如果遇到第一个空行，则不再继续向后读取
                    break;
                }

                var dataRow = table.NewRow();
                for (int j = row.FirstCellNum; j < cellCount; j++)
                {
                    dataRow[j] = row.GetCell(j);
                }
                table.Rows.Add(dataRow);
            }
            excelFileStream.Close();
            return table;
        }


        public static List<T> ImportFromExcel<T>(Stream excelFileStream, string fileName, int sheetIndex, int headerRowIndex, int dataRowIndex = 1)
        {
            IWorkbook workbook;
            if (fileName.Contains(".xlsx"))workbook = new XSSFWorkbook(excelFileStream);//07以上创建的office文件
            else workbook = new HSSFWorkbook(excelFileStream);
            var sheet = workbook.GetSheetAt(sheetIndex);
            var headerRow = sheet.GetRow(headerRowIndex);
            int cellCount = headerRow.LastCellNum; 
            var logisticsCodes = new List<T>();
            var props = typeof(T).GetProperties();
            for (var i = sheet.FirstRowNum + dataRowIndex; i <= sheet.LastRowNum; i++)
            {
                var row = sheet.GetRow(i);
                if (row == null || row.GetCell(0) == null || row.GetCell(0).StringCellValue.Trim() == "") break;
                var logisticsCode = Activator.CreateInstance<T>();
                for (int j = row.FirstCellNum; j < cellCount; j++)
                {
                    var cell = row.GetCell(j);
                    if (cell == null) continue;
                    var prop = props.FirstOrDefault(p => p.Name == headerRow.GetCell(j).ToString());
                    if (prop == null) continue;
                    if (prop.PropertyType == typeof(string))
                    {
                        prop.SetValue(logisticsCode, cell.ToString());
                    }
                    else if (prop.PropertyType == typeof(int))
                    {
                        prop.SetValue(logisticsCode, Convert.ToInt32(cell.ToString()));
                    }
                    else if (prop.PropertyType == typeof(DateTime))
                    {
                        prop.SetValue(logisticsCode, Convert.ToDateTime(cell.ToString()));
                    }
                }
                logisticsCodes.Add(logisticsCode);
            }
            return logisticsCodes;
        }
        #endregion
    }
}
