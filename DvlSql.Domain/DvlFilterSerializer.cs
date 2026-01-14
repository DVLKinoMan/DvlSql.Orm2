// using System;
// using System.Text;
// using System.Reflection;
// using System.Collections.Generic;
// using System.Linq;
//
// namespace DvlSql.Domain;
//
// // Custom serializer attribute to mark classes
// [AttributeUsage(AttributeTargets.Class)]
// public class CustomSerializableAttribute : Attribute { }
//
// // Attribute to exclude properties from serialization
// [AttributeUsage(AttributeTargets.Property)]
// public class SerializeIgnoreAttribute : Attribute { }
//
// // Custom serializer class
// public class DvlFilterSerializer
// {
//     public string Serialize<T>(T? filter)
//         where T : IDvlFilter
//     {
//         if (filter == null)
//             return "null";
//         
//         var sb = new StringBuilder();
//         var type = filter.GetType();
//         
//         sb.AppendLine($"{{");
//         sb.AppendLine($"  \"_type\": \"{type.Name}\",");
//         
//         var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
//             .Where(p => !p.GetCustomAttributes<IgnoreAttribute>().Any());
//         
//         var propList = properties.ToList();
//         for (int i = 0; i < propList.Count; i++)
//         {
//             var prop = propList[i];
//             var value = prop.GetValue(filter);
//             var comma = i < propList.Count - 1 ? "," : "";
//             
//             sb.AppendLine($"  \"{prop.Name}\": {FormatValue(value)}{comma}");
//         }
//         
//         sb.AppendLine("}");
//         return sb.ToString();
//     }
//     
//     private string FormatValue(object? value)
//     {
//         if (value is null)
//             return "null";
//         
//         if (value is string s)
//             return $"\"{s}\"";
//         
//         if (value is bool b)
//             return b.ToString().ToLower();
//         
//         if (value is int or long or float or double or decimal)
//             return value.ToString();
//         
//         if (value is DateTime dt)
//             return $"\"{dt:yyyy-MM-ddTHH:mm:ss}\"";
//         
//         // Handle collections
//         if (value is System.Collections.IEnumerable enumerable && !(value is string))
//         {
//             var items = enumerable.Cast<object>().Select(FormatValue);
//             return $"[{string.Join(", ", items)}]";
//         }
//         
//         // For complex objects, recursively serialize
//         return Serialize(value).Replace("\n", "\n  ");
//     }
//     
//     public T Deserialize<T>(string data) where T : class, new()
//     {
//         // Basic implementation - you'd expand this for full deserialization
//         var obj = new T();
//         var lines = data.Split('\n')
//             .Where(l => l.Contains(':'))
//             .ToList();
//         
//         var type = typeof(T);
//         var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
//         
//         foreach (var line in lines)
//         {
//             var parts = line.Split(new[] { ':' }, 2);
//             if (parts.Length != 2) continue;
//             
//             var propName = parts[0].Trim().Trim('"', ' ');
//             var propValue = parts[1].Trim().TrimEnd(',').Trim();
//             
//             if (propName == "_type") continue;
//             
//             var prop = properties.FirstOrDefault(p => p.Name == propName);
//             if (prop != null)
//             {
//                 SetPropertyValue(obj, prop, propValue);
//             }
//         }
//         
//         return obj;
//     }
//     
//     private void SetPropertyValue(object obj, PropertyInfo prop, string value)
//     {
//         value = value.Trim('"');
//         
//         if (prop.PropertyType == typeof(string))
//             prop.SetValue(obj, value);
//         else if (prop.PropertyType == typeof(int))
//             prop.SetValue(obj, int.Parse(value));
//         else if (prop.PropertyType == typeof(bool))
//             prop.SetValue(obj, bool.Parse(value));
//         else if (prop.PropertyType == typeof(DateTime))
//             prop.SetValue(obj, DateTime.Parse(value));
//         // Add more type conversions as needed
//     }
// }
//
// // Example usage with classes
// [CustomSerializable]
// public class Person
// {
//     public string Name { get; set; }
//     public int Age { get; set; }
//     public string Email { get; set; }
//     
//     [SerializeIgnore]
//     public string Password { get; set; } // This won't be serialized
// }
//
// [CustomSerializable]
// public class Product
// {
//     public string Id { get; set; }
//     public string Name { get; set; }
//     public decimal Price { get; set; }
//     public bool InStock { get; set; }
//     public List<string> Tags { get; set; }
// }
//
// // Extension method approach for easy serialization
// public static class SerializerExtensions
// {
//     private static readonly CustomSerializer _serializer = new CustomSerializer();
//     
//     public static string ToCustomFormat(this object obj)
//     {
//         return _serializer.Serialize(obj);
//     }
//     
//     public static T FromCustomFormat<T>(this string data) where T : class, new()
//     {
//         return _serializer.Deserialize<T>(data);
//     }
// }