using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using System.Xml.Linq;

namespace LTSQL.Models.Queryable
{
    /// <summary>
    /// 查询SQL
    /// </summary>
    public interface ILTSQLQueryable : ISqlable
    {

    }

    /// <summary>
    /// 查询接口
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface ILTSQLQueryable<T> : ILTSQLQueryable, IEnumerable<T>
    {
        ILTSQLQueryable<TResult>  AppendJoin<T2, TKey, TResult>(
            ILTSQLQueryable<T2> source,
            Expression<Func<T, TKey>> key1,
            Expression<Func<T2, TKey>> key2,
            Expression<Func<T, T2, TResult>> joinSelect,
            SourceJoinType joinType = SourceJoinType.None
        );

        //ILTSQLQueryable<TResult> Union<TResult>();
        ILTSQLQueryable<T> AppendDistinct();
        ILTSQLQueryable<T> AppendPage(int skip, int take);
        ILTSQLQueryable<T> AppendWhere(Expression<Func<T, bool>> condition);
        ILTSQLOrderedQueryable<T> AppendOrder<TKey>(Expression<Func<T, TKey>> orderKey, bool descsending);
        ILTSQLGroupQueryable<TKey, TElement> AppendGroup<TKey, TElement>(Expression<Func<T, TKey>> groupKey, Expression<Func<T, TElement>> groupElement);
        ILTSQLQueryable<TResult> AppendSelect<TResult>(Expression<Func<T, TResult>> select);
    }

    /// <summary>
    /// 排序
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface ILTSQLOrderedQueryable<T> : ILTSQLQueryable<T>
    {
        ILTSQLOrderedQueryable<T> AppendThenOrder<TKey>(Expression<Func<T, TKey>> orderKey, bool descsending);
    }

    /// <summary>
    /// 分组
    /// </summary>
    /// <typeparam name="TKey">分组依据</typeparam>
    /// <typeparam name="T">分组对象</typeparam>
    public interface ILTSQLGroupQueryable<TKey, T> : ILTSQLQueryable<IGrouping<TKey, T>>
    {
        ILTSQLGroupQueryable<TKey, T> AppendHaving(Expression<Func<IGrouping<TKey, T>, bool>> condition);
    }
}
