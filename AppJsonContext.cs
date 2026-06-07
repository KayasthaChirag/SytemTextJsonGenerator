using System.Text.Json.Serialization;
using SytemTextJsonGenerator.Core.Models;

namespace SytemTextJsonGenerator;

[JsonSerializable(typeof(Product))]
[JsonSerializable(typeof(List<Product>))]

[JsonSerializable(typeof(Employee))]
[JsonSerializable(typeof(List<Employee>))]
public partial class AppJsonContext : JsonSerializerContext
{
}
