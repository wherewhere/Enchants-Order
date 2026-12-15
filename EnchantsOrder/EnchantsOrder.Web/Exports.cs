using EnchantsOrder;
using EnchantsOrder.Models;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.InteropServices.JavaScript;
using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>
/// Exports for JavaScript.
/// </summary>
public static partial class Exports
{
    /// <inheritdoc cref="EnchantsOrder.EnchantsOrder.Ordering(IEnumerable{IEnchantment}, byte)" />
    [JSExport]
    public static JSObject Ordering(JSObject[] wantedList, byte initialPenalty) =>
        JSONParse(JsonSerializer.Serialize(wantedList.Select(AsJSEnchantment).Ordering(initialPenalty), SourceGenerationContext.Default.OrderingResults));

    /// <summary>
    /// The JSON.parse() static method parses a JSON string, constructing the JavaScript value or object described by the string. An optional reviver function can be provided to perform a transformation on the resulting object before it is returned.
    /// </summary>
    /// <param name="text">The string to parse as JSON. See the JSON object for a description of JSON syntax.</param>
    /// <returns>The Object, Array, string, number, boolean, or null value corresponding to the given JSON <paramref name="text"/>.</returns>
    [JSImport("globalThis.JSON.parse")]
    public static partial JSObject JSONParse([StringSyntax(StringSyntaxAttribute.Json)] string text);

    private readonly struct JSEnchantment(JSObject @object) : IEnchantment
    {
        /// <inheritdoc/>
        public string Name
        {
            get => @object.GetPropertyAsString("name");
            set => @object.SetProperty("name", value);
        }

        /// <inheritdoc/>
        public uint Level
        {
            get => @object.GetPropertyAsUInt32("level");
            set => @object.SetProperty("level", value);
        }

        /// <inheritdoc/>
        public uint Weight
        {
            get => @object.GetPropertyAsUInt32("weight");
            set => @object.SetProperty("weight", value);
        }
    }

    private static JSEnchantment AsJSEnchantment(this JSObject @object) => new(@object);

    /// <inheritdoc cref="JSObject.GetPropertyAsInt32"/>
    private static uint GetPropertyAsUInt32(this JSObject @object, string propertyName) => checked((uint)@object.GetPropertyAsInt32(propertyName));

    [JsonSerializable(typeof(OrderingResults))]
    private partial class SourceGenerationContext : JsonSerializerContext;
}
