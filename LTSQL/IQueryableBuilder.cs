using LTSQL.Models.Queryable;

namespace LTSQL
{
    public interface IQueryableBuilder<T>
    {
        ILTSQLQueryable<T> CreateSource();
    }
}
