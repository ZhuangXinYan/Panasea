using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
namespace Siia.CodeGenerate
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var text = this.textBox1.Text.Trim();
            if (text.Length > 0)
            {
                var list = text.Replace("\r\n", "\r").Split(new char[] { '\r' }).ToList();
                foreach (var item in list)
                {
                    Generate(item);
                }
            }
            MessageBox.Show("完成");
        }

        public void Generate(string modelName)
        {
            var viewModelName = modelName + "View";

            var searchModelName = modelName + "Search";

            var _baseRoot = System.AppDomain.CurrentDomain.BaseDirectory;

            var _basePath = _baseRoot + "/File/" + textBox2.Text + "/";
            var _templatePath = _baseRoot + "/Template/";


            WriteTxt txt = new WriteTxt();

            #region VeiwModel

            var _viewPath = _basePath + "View/";

            var _viewContent = string.Format(@"using Siia.DataCore.DataModel;
namespace Siia.ModelViews.Views
{{
    public class {0} : {1}
    {{
    }}
}}
", viewModelName, modelName);


            txt.Write(_viewPath, viewModelName + ".cs", _viewContent);

            #endregion

            #region SearchModel

            var _searchPath = _basePath + "SearchView/";

            var _searchContent = string.Format(@"using Siia.Model.Infrastructure;
namespace Siia.ModelViews.SearchView
{{
    public class {0} : BaseSearch
    {{
    }}
}}", searchModelName);


            txt.Write(_searchPath, searchModelName + ".cs", _searchContent);

            #endregion

            #region  Siia.IRepository

            var _irePath = _basePath + "Siia.IRepository/";

            var _irname = string.Format("I{0}Repository", modelName);

            var _ireContent = txt.ReadTxtFile(_templatePath + "IRepository.txt");

            _ireContent = _ireContent.Select(p => (p ?? "").Replace("{0}", modelName).Replace("{1}", searchModelName)).ToList();

            txt.WriteLineAsync(_irePath, _irname + ".cs", _ireContent);
            #endregion

            #region  Siia.Repository
            var _rePath = _basePath + "Siia.Repository/";

            var _rname = string.Format("{0}Repository", modelName);

            var _reContent = txt.ReadTxtFile(_templatePath + "Repository.txt");

            _reContent = _reContent.Select(p => (p ?? "").Replace("{0}", modelName).Replace("{1}", searchModelName)).ToList();

            txt.WriteLineAsync(_rePath, _rname + ".cs", _reContent);
            #endregion

            #region  Siia.IServices
            var _isPath = _basePath + "Siia.IServices/";

            var _isname = string.Format("I{0}Service", modelName);

            var _isContent = txt.ReadTxtFile(_templatePath + "IServices.txt");

            _isContent = _isContent.Select(p => (p ?? "").Replace("{0}", modelName).Replace("{1}", searchModelName)).ToList();

            txt.WriteLineAsync(_isPath, _isname + ".cs", _isContent);
            #endregion

            #region  Siia.Services

            var _sPath = _basePath + "Siia.Services/";

            var _sname = string.Format("{0}Service", modelName);

            var _sContent = txt.ReadTxtFile(_templatePath + "Services.txt");

            _sContent = _sContent.Select(p => (p ?? "").Replace("{0}", modelName).Replace("{1}", searchModelName)).ToList();

            txt.WriteLineAsync(_sPath, _sname + ".cs", _sContent);

            #endregion

        }
    }
}
