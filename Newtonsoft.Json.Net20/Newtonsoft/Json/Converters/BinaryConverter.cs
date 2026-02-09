using System;
using System.Data.SqlTypes;
using System.Globalization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200000B RID: 11
	public class BinaryConverter : JsonConverter
	{
		// Token: 0x060000B1 RID: 177 RVA: 0x00004A78 File Offset: 0x00002C78
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			if (value == null)
			{
				writer.WriteNull();
				return;
			}
			byte[] byteArray = this.GetByteArray(value);
			writer.WriteValue(byteArray);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00004AA8 File Offset: 0x00002CA8
		private byte[] GetByteArray(object value)
		{
			if (value is SqlBinary)
			{
				return ((SqlBinary)value).Value;
			}
			throw new Exception("Unexpected value type when writing binary: {0}".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				value.GetType()
			}));
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00004AFC File Offset: 0x00002CFC
		public override object ReadJson(JsonReader reader, Type objectType, JsonSerializer serializer)
		{
			Type type = ReflectionUtils.IsNullableType(objectType) ? Nullable.GetUnderlyingType(objectType) : objectType;
			if (reader.TokenType == JsonToken.Null)
			{
				if (!ReflectionUtils.IsNullable(objectType))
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
				if (reader.TokenType != JsonToken.String)
				{
					throw new Exception("Unexpected token parsing binary. Expected String, got {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						reader.TokenType
					}));
				}
				string s = reader.Value.ToString();
				byte[] value = Convert.FromBase64String(s);
				if (type == typeof(SqlBinary))
				{
					return new SqlBinary(value);
				}
				throw new Exception("Unexpected object type when writing binary: {0}".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					objectType
				}));
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00004BF8 File Offset: 0x00002DF8
		public override bool CanConvert(Type objectType)
		{
			return objectType == typeof(SqlBinary) || objectType == typeof(SqlBinary?);
		}
	}
}
