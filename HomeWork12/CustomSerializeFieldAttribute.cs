using System;
using System.Collections.Generic;
using System.Text;

namespace HomeWork12
{
    [AttributeUsage(AttributeTargets.Property)]
    public class CustomSerializeFieldAttribute : Attribute
    {
        public int Order { get; }

        public CustomSerializeFieldAttribute(int order)
        {
            Order = order;
        }
    }
}
