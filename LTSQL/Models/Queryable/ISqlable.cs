using LTSQL.Models.SqlNodeDescriptors;

namespace LTSQL.Models.Queryable
{
    public interface ISqlable
    {
        IList<object> Metedata { get; }
        SqlNodeDescriptor Root { get; protected set; }
    }
}
