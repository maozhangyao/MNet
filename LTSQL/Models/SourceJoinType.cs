using System;
using System.Collections.Generic;
using System.Text;

namespace LTSQL.Models
{
    /// <summary>
    /// 数据源连接类型
    /// </summary>
    public enum SourceJoinType
    {
        None,
        Left,
        Right,
        Inner,
    }
}
