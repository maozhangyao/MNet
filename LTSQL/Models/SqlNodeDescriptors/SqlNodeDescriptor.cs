using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq.Expressions;
using System.Text;

namespace LTSQL.Models.SqlNodeDescriptors
{
    /// <summary>
    /// 数据操作描述符
    /// </summary>
    public abstract class SqlNodeDescriptor
    {
        public SqlNodeDescriptor(SqlNodeDescriptor? previous = null)
        {
            this.Previous = previous;
            this.Metadata = new List<object>();
        }


        public abstract SqlNodeType NodeType { get; }
        public IList<object> Metadata { get; }
        public SqlNodeDescriptor? Previous { get; protected set; }

        public virtual SqlNodeDescriptor Copy()
        {
            return (SqlNodeDescriptor)this.MemberwiseClone();
        }
    }

    public abstract class SourceNodeDescriptor : SqlNodeDescriptor
    {
        public SourceNodeDescriptor(SqlNodeDescriptor? previous = null) : base(previous)
        {

        }

        /// <summary>
        /// 数据源命名
        /// </summary>
        public string? Alias { get; protected set; }
    }

    public class TableDescriptor : SourceNodeDescriptor
    {
        public TableDescriptor(
            Type entityType,
            string? mappingTable = null,
            string? tableOwner = null,
            string? tableAlias = null,
            string? tableOwnerDb = null,
            object? original = null
            )
        {
            this.Original = original;
            this.TableOwner = tableOwner;
            this.TableAlias = tableAlias;
            this.TableOwnerDb = tableOwnerDb;
            this.MappingTable = mappingTable;
        }

        //原始对象引用
        public object? Original { get; }
        public string? TableAlias { get; }
        public string? TableOwner { get; }
        public string? TableOwnerDb { get; }
        public string? MappingTable { get; }
        public override SqlNodeType NodeType => SqlNodeType.Table;
    }

    public class FromDescriptor : SourceNodeDescriptor
    {
        public FromDescriptor(
            SqlNodeDescriptor previous,
            SourceNodeDescriptor source
            ) : base(previous)
        {
            this.Source = source;
        }

        public SqlNodeDescriptor Source { get; }
        public override SqlNodeType NodeType => SqlNodeType.From;
    }

    public class JoinDescriptor : SourceNodeDescriptor
    {
        public JoinDescriptor(
            SourceNodeDescriptor source1,
            SourceNodeDescriptor source2,
            
            Expression joinKeyOfSource1,
            Expression joinKeyOfSource2,
            Expression joinSelected,

            SourceJoinType joinType = SourceJoinType.None) : base(source1)
        {
            //this.Source1 = source1;
            this.Source2 = source2;

            this.Source1JoinKey = joinKeyOfSource1;
            this.Source2JoinKey = joinKeyOfSource2;
            
            this.JoinSelected = joinSelected;
            this.JoinType = joinType;
        }


        public SourceNodeDescriptor Source1 => (SourceNodeDescriptor)this.Previous!;
        public SourceNodeDescriptor Source2 { get; }
        public Expression Source1JoinKey { get; }
        public Expression Source2JoinKey { get; }
        public Expression JoinSelected { get; }
        public SourceJoinType JoinType { get; }

        public override SqlNodeType NodeType => SqlNodeType.Join;
    }

    public class WhereDescriptor : SqlNodeDescriptor
    {
        public WhereDescriptor(
            SqlNodeDescriptor previous,
            Expression condition
            ) : base(previous)
        {
            this.Condition = condition;
        }


        public Expression Condition { get; }
        public override SqlNodeType NodeType => SqlNodeType.Where;
    }

    public class GroupDescriptor : SqlNodeDescriptor
    {
        public GroupDescriptor(
            SqlNodeDescriptor previous,
            Expression groupObject,
            Expression groupKey
            )
        {
            this.GroupObject = groupObject;
            this.GroupKey = groupKey;
        }

        public Expression GroupObject { get; }
        public Expression GroupKey { get; }
        public override SqlNodeType NodeType => SqlNodeType.Group;
    }

    public class HavingDescriptor : SqlNodeDescriptor
    {
        public HavingDescriptor(
            GroupDescriptor previous,
            Expression condition
            ) : base(previous)
        {
            this.Condition = condition;
        }

        public Expression Condition { get; }
        public override SqlNodeType NodeType => SqlNodeType.Having;
    }

    public class OrderDescriptor : SqlNodeDescriptor
    {
        public OrderDescriptor(
            SqlNodeDescriptor previous,
            Expression orderKey,
            bool descending = false
            ) : base(previous)
        {
            this.OrderKey = orderKey;
            this.Descending = descending;
        }

        public bool Descending { get; }
        public Expression OrderKey { get; }
        public override SqlNodeType NodeType => SqlNodeType.Order;
    }

    /// <summary>
    /// 类型限制
    /// </summary>
    public class OrderThenDescriptor : OrderDescriptor
    {
        public OrderThenDescriptor(
            OrderDescriptor previous,
            Expression orderKey,
            bool descending = false
            ) : base(previous, orderKey, descending)
        { }
    }

    public class SelectDescriptor : SqlNodeDescriptor
    {
        public SelectDescriptor(
            SqlNodeDescriptor previous,
            Expression select
            ) : base(previous)
        {
            this.Select = select;
        }

        public Expression Select { get; }
        public override SqlNodeType NodeType => SqlNodeType.Select;
    }

    public class UnionDescriptor : SourceNodeDescriptor
    {
        public UnionDescriptor(
            SourceNodeDescriptor first,
            SourceNodeDescriptor second,
            bool distinct = false
            )
        {
            this.First = first;
            this.Second = second;
            this.Distinct = distinct;
        }

        public bool Distinct { get; }
        public SourceNodeDescriptor First { get; }
        public SourceNodeDescriptor Second { get; }
        public override SqlNodeType NodeType => SqlNodeType.Union;
    }
}
