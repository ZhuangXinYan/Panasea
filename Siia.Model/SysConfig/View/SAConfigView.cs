using Siia.DataCore.DataModel;
using System.ComponentModel;
namespace Siia.ModelViews.Views
{
    public class SAConfigView : SAConfig
    {

    }

    public enum ConfigTypeEnum
    {
        [Description("文本")]
        Text,
        [Description("数字")]
        Number,
        [Description("图片")]
        Picture,
        [Description("富文本")]
        RichText,
        [Description("视频")]
        Video
    }
}

