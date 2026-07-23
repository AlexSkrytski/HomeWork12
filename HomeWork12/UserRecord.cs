using System;
using System.Collections.Generic;
using System.Text;

namespace HomeWork12
{
    public class UserRecord
    {
        [CustomSerializeField(order: 1)]
        public string Username { get; set; }

        [CustomSerializeField(order: 2)]
        public int Age { get; set; }

        // Это свойство будет проигнорировано сериализатором
        public string PasswordHash { get; set; }
    }
}
