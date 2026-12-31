using System;
using System.Collections.Generic;
using System.Text;

namespace LTSQL.Models
{
    /// <summary>
    /// 去重
    /// </summary>
    public class DistinctMetadata
    { }

    /// <summary>
    /// 指定 TOP N 信息，用于老版本SQL Server 的分页
    /// </summary>
    public class TopTakeMetadata
    {
        public TopTakeMetadata(int take)
        {
            this.Take = take;
        }

        public int Take { get; }

    }

    /// <summary>
    /// 指定连接类型
    /// </summary>
    public class JoinTypeMetadata
    {
        public JoinTypeMetadata(SourceJoinType joinType) 
        {
            this.JoinType = joinType;
        }

        public SourceJoinType JoinType { get; }
    }
}
