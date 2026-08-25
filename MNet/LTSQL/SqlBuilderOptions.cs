using System;
using System.Collections.Generic;
using System.Text;

namespace MNet.LTSQL
{
    /// <summary>
    /// sql builder 上下文
    /// </summary>
    public class SqlBuilderOptions
    {
        public DbTypes DbType { get; set; }
        public bool UseParameter { get; set; }
        // 生成的sql结果
        public StringBuilder Sql { get; set; }
        // sql写入器工厂
        public Func<ISqlWriter> SqlWriterFactory { get; set; }
        // 参数列表，如果需要参数化，则在生成sql时，参数部分用占位符(参数名)表示，并将参数值放入这个列表中
        public List<(string key, object value)> SqlParameters { get; set; }
        // 一个实例对象如何转成sql的一部分，主要用于不需要参数化的场景，日期格式化、GUID格式化、数字格式化等等
        public Func<object, SqlWriterContext, string> Obj2SqlPart { get; set; }
        // sql 标识符&关键字转义，常用于对表名字段名的转义，如mysql： `t1`.`Name`, sql server：[t1].[Name]
        public Func<string, SqlWriterContext, string> SqlKeyWordEscape { get; set; }
        // 如何格式化sql参数名，如mysql参数名的格式形如： @paras, oracle 参数名格式形如(冒号开头)： :paras
        public Func<string, SqlWriterContext, string> SqlParameterFormat { get; set; }
    }
}
