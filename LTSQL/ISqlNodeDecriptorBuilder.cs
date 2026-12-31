using LTSQL.Models.SqlNodeDescriptors;

namespace LTSQL
{
    public interface ISqlNodeDecriptorBuilder
    {
        SqlNodeDescriptor Build();
    }

}
