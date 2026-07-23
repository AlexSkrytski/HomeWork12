using System;
using System.Collections.Generic;
using System.Text;

namespace HomeWork12
{
    public class CustomCsvSerializer
    {
        // Сериализация объекта в CSV строку
        public string Serialize(UserRecord obj)
        {
            if (obj == null) throw new ArgumentNullException(nameof(obj));

            var type = obj.GetType();

            // Находим все свойства, помеченные нашим атрибутом, и сортируем их по Order
            var propertiesToSerialize = type.GetProperties()
                .Where(prop => Attribute.IsDefined(prop, typeof(CustomSerializeFieldAttribute)))
                .Select(prop => new
                {
                    Property = prop,
                    Attribute = (CustomSerializeFieldAttribute)Attribute.GetCustomAttribute(prop, typeof(CustomSerializeFieldAttribute))
                })
                .OrderBy(x => x.Attribute.Order)
                .ToList();

            var values = new StringBuilder();

            foreach (var item in propertiesToSerialize)
            {
                var value = item.Property.GetValue(obj, null)?.ToString() ?? "";
                values.Append($"{value},");
            }

            // Удаляем последнюю запятую и возвращаем результат
            if (values.Length > 0)
            {
                values.Length--;
            }

            return values.ToString();
        }
    }
}
