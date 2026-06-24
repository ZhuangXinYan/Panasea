using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Siia.Utility
{
    public class FileOP
    {

        /// <summary>
        /// 写文件
        /// </summary>
        /// <param name="path"></param>
        /// <param name="info"></param>
        public static void Write(string path, string FileName, string info = "")
        {
            if (Directory.Exists(path) == false)
            {
                Directory.CreateDirectory(path);
            }

            using (FileStream fs = new FileStream(path + FileName, FileMode.OpenOrCreate))
            {
                using (StreamWriter sw = new StreamWriter(fs))
                {
                    sw.BaseStream.Seek(0, SeekOrigin.End);
                    //开始写入
                    sw.WriteLine(info);
                    //清空缓冲区
                    sw.Flush();
                    //关闭流
                    sw.Close();
                    fs.Close();
                }
            }
        }



        /// <summary>
        /// 写文件
        /// </summary>
        /// <param name="path"></param>
        /// <param name="info"></param>
        public static void WriteLine(string path, string FileName, string info = "")
        {
            if (Directory.Exists(path) == false)
            {
                Directory.CreateDirectory(path);
            }

            using (FileStream fs = new FileStream(path + FileName, FileMode.OpenOrCreate))
            {
                using (StreamWriter sw = new StreamWriter(fs))
                {
                    sw.BaseStream.Seek(0, SeekOrigin.End);
                    //开始写入
                    sw.WriteLineAsync(info);
                    //清空缓冲区
                    sw.Flush();
                    //关闭流
                    sw.Close();
                    fs.Close();
                }
            }
        }


        /// <summary>
        /// 写文件
        /// </summary>
        /// <param name="path"></param>
        /// <param name="info"></param>
        public static void WriteLine(string path, string FileName, IEnumerable<string> list)
        {

            if (Directory.Exists(path) == false)
            {
                Directory.CreateDirectory(path);
            }

            try
            {
                using (FileStream fs = new FileStream(path + FileName, FileMode.OpenOrCreate))
                {
                    using (StreamWriter sw = new StreamWriter(fs))
                    {
                        sw.BaseStream.Seek(0, SeekOrigin.End);

                        //开始写入
                        foreach (var item in list)
                        {
                            sw.WriteLine(item);
                        }
                        //清空缓冲区
                        sw.Flush();
                        //关闭流
                        sw.Close();
                        fs.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// 读文件
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static List<string> ReadTxtFile(string path)
        {
            List<string> result = new List<string>();
            try
            {
                StreamReader sr = new StreamReader(path, Encoding.Default);
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    result.Add(line);
                }
            }
            catch (IOException e)
            {
                throw e;
            }
            return result;
        }
    }
}
