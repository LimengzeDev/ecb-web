using System;
using System.Collections.Generic;
using System.Reflection;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200001F RID: 31
	public class KeyValuePairConverter : JsonConverter
	{
		// Token: 0x0600014F RID: 335 RVA: 0x00006660 File Offset: 0x00004860
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			Type type = value.GetType();
			PropertyInfo property = type.GetProperty("Key");
			PropertyInfo property2 = type.GetProperty("Value");
			DefaultContractResolver defaultContractResolver = serializer.ContractResolver as DefaultContractResolver;
			writer.WriteStartObject();
			writer.WritePropertyName((defaultContractResolver != null) ? defaultContractResolver.GetResolvedPropertyName("Key") : "Key");
			serializer.Serialize(writer, ReflectionUtils.GetMemberValue(property, value));
			writer.WritePropertyName((defaultContractResolver != null) ? defaultContractResolver.GetResolvedPropertyName("Value") : "Value");
			serializer.Serialize(writer, ReflectionUtils.GetMemberValue(property2, value));
			writer.WriteEndObject();
		}

		// Token: 0x06000150 RID: 336 RVA: 0x000066F8 File Offset: 0x000048F8
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			bool flag = ReflectionUtils.IsNullableType(objectType);
			if (reader.TokenType != JsonToken.Null)
			{
				Type type = flag ? Nullable.GetUnderlyingType(objectType) : objectType;
				IList<Type> genericArguments = type.GetGenericArguments();
				Type objectType2 = genericArguments[0];
				Type objectType3 = genericArguments[1];
				object obj = null;
				object obj2 = null;
				reader.Read();
				while (reader.TokenType == JsonToken.PropertyName)
				{
					string a = reader.Value.ToString();
					if (string.Equals(a, "Key", StringComparison.OrdinalIgnoreCase))
					{
						reader.Read();
						obj = serializer.Deserialize(reader, objectType2);
					}
					else if (string.Equals(a, "Value", StringComparison.OrdinalIgnoreCase))
					{
						reader.Read();
						obj2 = serializer.Deserialize(reader, objectType3);
					}
					else
					{
						reader.Skip();
					}
					reader.Read();
				}
				return ReflectionUtils.CreateInstance(type, new object[]
				{
					obj,
					obj2
				});
			}
			if (!flag)
			{
				throw JsonSerializationException.Create(reader, "Cannot convert null value to KeyValuePair.");
			}
			return null;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x000067E4 File Offset: 0x000049E4
		public override bool CanConvert(Type objectType)
		{
			Type type = ReflectionUtils.IsNullableType(objectType) ? Nullable.GetUnderlyingType(objectType) : objectType;
			return type.IsValueType() && type.IsGenericType() && type.GetGenericTypeDefinition() == typeof(KeyValuePair<, >);
		}

		// Token: 0x04000080 RID: 128
		private const string KeyName = "Key";

		// Token: 0x04000081 RID: 129
		private const string ValueName = "Value";
	}
}
