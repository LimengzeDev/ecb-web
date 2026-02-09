using System;
using System.Globalization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000029 RID: 41
	public class JavaScriptDateTimeConverter : DateTimeConverterBase
	{
		// Token: 0x060001E4 RID: 484 RVA: 0x000088B0 File Offset: 0x00006AB0
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			if (value is DateTime)
			{
				DateTime dateTime = ((DateTime)value).ToUniversalTime();
				long value2 = JsonConvert.ConvertDateTimeToJavaScriptTicks(dateTime);
				writer.WriteStartConstructor("Date");
				writer.WriteValue(value2);
				writer.WriteEndConstructor();
				return;
			}
			throw new Exception("Expected date object value.");
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0000890C File Offset: 0x00006B0C
		public override object ReadJson(JsonReader reader, Type objectType, JsonSerializer serializer)
		{
			if (ReflectionUtils.IsNullableType(objectType))
			{
				Nullable.GetUnderlyingType(objectType);
			}
			if (reader.TokenType == JsonToken.Null)
			{
				if (!ReflectionUtils.IsNullableType(objectType))
				{
					throw new Exception("Cannot convert null value to {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						objectType
					}));
				}
				return null;
			}
			else
			{
				if (reader.TokenType != JsonToken.StartConstructor || string.Compare(reader.Value.ToString(), "Date", StringComparison.Ordinal) != 0)
				{
					throw new Exception("Unexpected token or value when parsing date. Token: {0}, Value: {1}".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						reader.TokenType,
						reader.Value
					}));
				}
				reader.Read();
				if (reader.TokenType != JsonToken.Integer)
				{
					throw new Exception("Unexpected token parsing date. Expected Integer, got {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						reader.TokenType
					}));
				}
				long javaScriptTicks = (long)reader.Value;
				DateTime dateTime = JsonConvert.ConvertJavaScriptTicksToDateTime(javaScriptTicks);
				reader.Read();
				if (reader.TokenType != JsonToken.EndConstructor)
				{
					throw new Exception("Unexpected token parsing date. Expected EndConstructor, got {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						reader.TokenType
					}));
				}
				return dateTime;
			}
		}
	}
}
