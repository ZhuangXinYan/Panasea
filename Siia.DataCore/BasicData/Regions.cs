using Siia.DataCore.DataModel.BaseModel;
using Siia.DataCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.DataCore.BasicData
{
    /// <summary>
    /// 区域信息
    /// </summary>
    [TableInfo("regions")]
    public class Regions : BaseIntModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        [KeyInfo("RegionId")]
        public override int Id { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        public int? AreaId { get; set; }

        /// <summary>
        /// 父级编号
        /// </summary>
        public int? ParentId { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string RegionName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Spell { get; set; }

        /// <summary>
        /// 简拼
        /// </summary>
        public string SpellShort { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int? DisplaySequence { get; set; }

        /// <summary>
        /// 层级结构
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// Depth
        /// </summary>
        public int? Depth { get; set; }
    }
}
