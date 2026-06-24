using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    /// <summary>
    /// 单位分页
    /// </summary>
    public class UnitResponseDto:LgsBaseResponseDto
    {
        public new PageResponse<Unit> data { get; set; }
    }

    public class Unit
    {
        /// <summary>
        /// 编号
        /// </summary>
        public string packCode { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string packName { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string description { get; set; }
        /// <summary>
        /// 等级
        /// </summary>
        public int packLevel { get; set; }
        /// <summary>
        /// id
        /// </summary>
        public int id { get; set; }
        /// <summary>
        /// 扩展字段
        /// </summary>
        public ExtendFields extendFields { get; set; }
    }
}
