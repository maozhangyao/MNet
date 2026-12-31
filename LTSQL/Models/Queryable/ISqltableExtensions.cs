using System;
using System.Collections.Generic;
using System.Text;

namespace LTSQL.Models.Queryable
{
    public static class ISqltableExtensions
    {
        public static T? GetMetadata<T>(this ISqlable src)
        {
            if (src == null)
                return default;

            foreach (var item in src.Metedata)
            {
                if (item is T)
                    return (T)item;
            }

            return default;
        }
    }
}
