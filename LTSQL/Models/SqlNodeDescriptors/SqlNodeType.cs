namespace LTSQL.Models.SqlNodeDescriptors
{
    public enum SqlNodeType
    {
        None = 0,
        Table,
        Union,
        From,
        Join,
        Where,
        Group,
        Having,
        Order,
        Select,
        Page
    }
}
