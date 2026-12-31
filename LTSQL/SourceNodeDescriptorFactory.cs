using LTSQL.Models.SqlNodeDescriptors;
using System.Linq.Expressions;
using System.Reflection;

namespace LTSQL
{
    public class SourceNodeDescriptorFactory
    {
        public SqlNodeDescriptor CreateFromTable(
            Type entity,
            string? mappingTable = null,
            string? tableOnwer = null,
            string? tableOwnerDb = null,
            string? tableAlias = null,
            object? original = null
            )
        {
            return null;
        }

        public SqlNodeDescriptor CreateFromSource(SqlNodeDescriptor source)
        {
            return null;
        }


        /// <summary>
        /// `() => new { Name = "", Age = 12 }`  => `select "" as Name, 12 as Age`
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name=""></param>
        /// <returns></returns>
        public SqlNodeDescriptor CreateSelect<T>(Expression<Func<T>> single)
        {
            return null;
        }

        public SqlNodeDescriptor CreateSelect(object entity, Func<MemberInfo, bool>? ignoredMember)
        {
            return null;
        }

        public SqlNodeDescriptor CreateSelect(List<object> list, Func<MemberInfo, bool>? ignoredMember)
        {
            return null;
        }
    }
}
