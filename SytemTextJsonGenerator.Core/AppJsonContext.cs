using System.Text.Json.Serialization;
using SytemTextJsonGenerator.Core.Models;

namespace SytemTextJsonGenerator.Core;

[JsonSerializable(typeof(Product))]
[JsonSerializable(typeof(List<Product>))]

[JsonSerializable(typeof(Employee))]
[JsonSerializable(typeof(List<Employee>))]

[JsonSerializable(typeof(MPNPricing))]
[JsonSerializable(typeof(List<MPNPricing>))]
public partial class AppJsonContext : JsonSerializerContext
{
}
