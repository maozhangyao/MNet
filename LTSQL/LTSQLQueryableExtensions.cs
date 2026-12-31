using LTSQL.Models;
using LTSQL.Models.Queryable;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace LTSQL
{
    public static class LTSQLQueryableExtensions
    {
        private static void ThrowIfSoureceNull(ISqlable src)
        {
            if (src == null)
                throw new Exception("the query source is null");
        }

        /// <summary>
        /// 分页：跳过指定元素个数
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="src"></param>
        /// <param name="skip"></param>
        /// <returns></returns>
        public static ILTSQLQueryable<T> Skip<T>(this ILTSQLQueryable<T> src, int skip)
        {
            ThrowIfSoureceNull(src);

            return src.AppendPage(skip, -1);
        }
        /// <summary>
        ///  分页：仅取指定个数元素
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="src"></param>
        /// <param name="take"></param>
        /// <returns></returns>
        public static ILTSQLQueryable<T> Take<T>(this ILTSQLQueryable<T> src, int take)
        {
            ThrowIfSoureceNull(src);

            //TopTakeMetadata? meta = src.Metedata.FirstOrDefault(p => p is TopTakeMetadata) as TopTakeMetadata;
            //if (meta == null && take > -1)
            //{
            //    src.Metedata.Add(meta = new TopTakeMetadata(take));
            //}
            return src.AppendPage(-1, take);
        }
        /// <summary>
        /// 去重
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="src"></param>
        /// <returns></returns>
        public static ILTSQLQueryable<T> Distinct<T>(this ILTSQLQueryable<T> src)
        {
            ThrowIfSoureceNull(src);

            return src.AppendDistinct();
        }
        //where
        public static ILTSQLQueryable<T> Where<T>(this ILTSQLQueryable<T> src, Expression<Func<T, bool>> expr)
        {
            ThrowIfSoureceNull(src);
            return src.AppendWhere(expr);
        }
        //having
        public static ILTSQLQueryable<IGrouping<TKey, T>> Where<T, TKey>(this ILTSQLGroupQueryable<TKey, T> src, Expression<Func<IGrouping<TKey, T>, bool>> expr)
        {
            ThrowIfSoureceNull(src);
            return src.AppendHaving(expr);
        }
        //order
        public static ILTSQLOrderedQueryable<T> OrderBy<T, TKey>(this ILTSQLQueryable<T> src, Expression<Func<T, TKey>> keyExpr)
        {
            ThrowIfSoureceNull(src);
            return src.AppendOrder(keyExpr, false);
        }
        public static ILTSQLOrderedQueryable<T> OrderByDescending<T, TKey>(this ILTSQLQueryable<T> src, Expression<Func<T, TKey>> keyExpr)
        {
            ThrowIfSoureceNull(src);
            return src.AppendOrder(keyExpr, true);
        }
        public static ILTSQLOrderedQueryable<T> ThenBy<T, TKey>(this ILTSQLOrderedQueryable<T> src, Expression<Func<T, TKey>> keyExpr)
        {
            ThrowIfSoureceNull(src);
            return src.AppendThenOrder(keyExpr, false);
        }
        public static ILTSQLOrderedQueryable<T> ThenByDescending<T, TKey>(this ILTSQLOrderedQueryable<T> src, Expression<Func<T, TKey>> keyExpr)
        {
            ThrowIfSoureceNull(src);
            return src.AppendThenOrder(keyExpr, true);
        }
        //group
        public static ILTSQLQueryable<IGrouping<TKey, T>> GroupBy<T, TKey>(this ILTSQLQueryable<T> src, Expression<Func<T, TKey>> keyExpr)
        {
            ThrowIfSoureceNull(src);
            //默认的分组元素为整个对象
            return GroupBy(src, keyExpr, p => p);
        }
        public static ILTSQLQueryable<IGrouping<TKey, TElement>> GroupBy<T, TKey, TElement>(this ILTSQLQueryable<T> src, Expression<Func<T, TKey>> keyExpr, Expression<Func<T, TElement>> elementExpr)
        {
            ThrowIfSoureceNull(src);
            return src.AppendGroup(keyExpr, elementExpr);
        }

        //join
        public static ILTSQLQueryable<T> Left<T>(this ILTSQLQueryable<T> src)
        {
            ThrowIfSoureceNull(src);
            return src.WithJoin(SourceJoinType.Left);
        }
        public static ILTSQLQueryable<T> Right<T>(this ILTSQLQueryable<T> src)
        {
            ThrowIfSoureceNull(src);
            return src.WithJoin(SourceJoinType.Right);
        }
        public static ILTSQLQueryable<T> Inner<T>(this ILTSQLQueryable<T> src)
        {
            ThrowIfSoureceNull(src);
            return src.WithJoin(SourceJoinType.Right);
        }
        public static ILTSQLQueryable<T> WithJoin<T>(this ILTSQLQueryable<T> src, SourceJoinType joinType)
        {
            ThrowIfSoureceNull(src);

            JoinTypeMetadata? meta = src.Metedata.FirstOrDefault(p => p is JoinTypeMetadata) as JoinTypeMetadata;
            if (meta != null)
            {
                src.Metedata.Remove(meta);
            }
            else
            {
                src.Metedata.Add(meta = new JoinTypeMetadata(joinType));
            }

            return src;
        }
        public static ILTSQLQueryable<TResult> Join<TOuter, TInner, TKey, TResult>(this ILTSQLQueryable<TOuter> outer
            , ILTSQLQueryable<TInner> inner
            , Expression<Func<TOuter, TKey>> outerKey
            , Expression<Func<TInner, TKey>> innerKey
            , Expression<Func<TOuter, TInner, TResult>> joinSelect)
        {
            ThrowIfSoureceNull(outer);
            ThrowIfSoureceNull(inner);

            JoinTypeMetadata? meta = inner.GetMetadata<JoinTypeMetadata>();
            return outer.AppendJoin(inner, outerKey, innerKey, joinSelect, meta?.JoinType ?? SourceJoinType.Left);
        }

        // select Many : 注意：内部会调用TSource 和 TCollectioin 类型的构造函数，请确保构造函数无特定逻辑
        public static ILTSQLQueryable<TResult> SelectMany<TSource, TCollection, TResult>(this ILTSQLQueryable<TSource> source
            , Expression<Func<TSource, ILTSQLQueryable<TCollection>>> collectionSelector
            , Expression<Func<TSource, TCollection, TResult>> resultSelector)
        {
            return null;
        }

        //不支持 GroupJoin
        public static ILTSQLQueryable<TResult> GroupJoin<TOuter, TInner, TKey, TResult>(this ILTSQLQueryable<TOuter> outer
            , ILTSQLQueryable<TInner> inner
            , Expression<Func<TOuter, TKey>> outerKeySelector
            , Expression<Func<TInner, TKey>> innerKeySelector
            , Expression<Func<TOuter, IEnumerable<TInner>, TResult>> resultSelector)
        {
            throw new Exception("不支持Join into 写法，请使用Join代替。");
        }

        //select
        public static ILTSQLQueryable<TResult> Select<T, TResult>(this ILTSQLQueryable<T> src, Expression<Func<T, TResult>> expr)
        {
            ThrowIfSoureceNull(src);

            return src.Select(expr);
        }

    }
}
