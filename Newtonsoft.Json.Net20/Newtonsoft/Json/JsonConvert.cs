using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json
{
	// Token: 0x02000034 RID: 52
	public static class JsonConvert
	{
		// Token: 0x06000266 RID: 614 RVA: 0x0000B820 File Offset: 0x00009A20
		public static string ToString(DateTime value)
		{
			string result;
			using (StringWriter stringWriter = StringUtils.CreateStringWriter(64))
			{
				JsonConvert.WriteDateTimeString(stringWriter, value, JsonConvert.GetUtcOffset(value), value.Kind);
				result = stringWriter.ToString();
			}
			return result;
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000B874 File Offset: 0x00009A74
		private static TimeSpan GetUtcOffset(DateTime dateTime)
		{
			return TimeZone.CurrentTimeZone.GetUtcOffset(dateTime);
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000B884 File Offset: 0x00009A84
		internal static void WriteDateTimeString(TextWriter writer, DateTime value)
		{
			JsonConvert.WriteDateTimeString(writer, value, JsonConvert.GetUtcOffset(value), value.Kind);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000B89C File Offset: 0x00009A9C
		internal static void WriteDateTimeString(TextWriter writer, DateTime value, TimeSpan offset, DateTimeKind kind)
		{
			long value2 = JsonConvert.ConvertDateTimeToJavaScriptTicks(value, offset);
			writer.Write("\"\\/Date(");
			writer.Write(value2);
			switch (kind)
			{
			case DateTimeKind.Unspecified:
			case DateTimeKind.Local:
			{
				writer.Write((offset.Ticks >= 0L) ? "+" : "-");
				int num = Math.Abs(offset.Hours);
				if (num < 10)
				{
					writer.Write(0);
				}
				writer.Write(num);
				int num2 = Math.Abs(offset.Minutes);
				if (num2 < 10)
				{
					writer.Write(0);
				}
				writer.Write(num2);
				break;
			}
			}
			writer.Write(")\\/\"");
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000B954 File Offset: 0x00009B54
		private static long ToUniversalTicks(DateTime dateTime)
		{
			if (dateTime.Kind == DateTimeKind.Utc)
			{
				return dateTime.Ticks;
			}
			return JsonConvert.ToUniversalTicks(dateTime, JsonConvert.GetUtcOffset(dateTime));
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000B978 File Offset: 0x00009B78
		private static long ToUniversalTicks(DateTime dateTime, TimeSpan offset)
		{
			if (dateTime.Kind == DateTimeKind.Utc)
			{
				return dateTime.Ticks;
			}
			long num = dateTime.Ticks - offset.Ticks;
			if (num > 3155378975999999999L)
			{
				return 3155378975999999999L;
			}
			if (num < 0L)
			{
				return 0L;
			}
			return num;
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000B9D4 File Offset: 0x00009BD4
		internal static long ConvertDateTimeToJavaScriptTicks(DateTime dateTime, TimeSpan offset)
		{
			long universialTicks = JsonConvert.ToUniversalTicks(dateTime, offset);
			return JsonConvert.UniversialTicksToJavaScriptTicks(universialTicks);
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0000B9F4 File Offset: 0x00009BF4
		internal static long ConvertDateTimeToJavaScriptTicks(DateTime dateTime)
		{
			long universialTicks = JsonConvert.ToUniversalTicks(dateTime);
			return JsonConvert.UniversialTicksToJavaScriptTicks(universialTicks);
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000BA14 File Offset: 0x00009C14
		private static long UniversialTicksToJavaScriptTicks(long universialTicks)
		{
			return (universialTicks - JsonConvert.InitialJavaScriptDateTicks) / 10000L;
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000BA38 File Offset: 0x00009C38
		internal static DateTime ConvertJavaScriptTicksToDateTime(long javaScriptTicks)
		{
			DateTime result = new DateTime(javaScriptTicks * 10000L + JsonConvert.InitialJavaScriptDateTicks, DateTimeKind.Utc);
			return result;
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000BA60 File Offset: 0x00009C60
		public static string ToString(bool value)
		{
			if (!value)
			{
				return JsonConvert.False;
			}
			return JsonConvert.True;
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000BA74 File Offset: 0x00009C74
		public static string ToString(char value)
		{
			return JsonConvert.ToString(char.ToString(value));
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000BA84 File Offset: 0x00009C84
		public static string ToString(Enum value)
		{
			return value.ToString("D");
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000BA94 File Offset: 0x00009C94
		public static string ToString(int value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000BAA4 File Offset: 0x00009CA4
		public static string ToString(short value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000BAB4 File Offset: 0x00009CB4
		public static string ToString(ushort value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000BAC4 File Offset: 0x00009CC4
		public static string ToString(uint value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000BAD4 File Offset: 0x00009CD4
		public static string ToString(long value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000BAE4 File Offset: 0x00009CE4
		public static string ToString(ulong value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000BAF4 File Offset: 0x00009CF4
		public static string ToString(float value)
		{
			return JsonConvert.EnsureDecimalPlace((double)value, value.ToString("R", CultureInfo.InvariantCulture));
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000BB10 File Offset: 0x00009D10
		public static string ToString(double value)
		{
			return JsonConvert.EnsureDecimalPlace(value, value.ToString("R", CultureInfo.InvariantCulture));
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000BB2C File Offset: 0x00009D2C
		private static string EnsureDecimalPlace(double value, string text)
		{
			if (double.IsNaN(value) || double.IsInfinity(value) || text.IndexOf('.') != -1 || text.IndexOf('E') != -1)
			{
				return text;
			}
			return text + ".0";
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000BB7C File Offset: 0x00009D7C
		private static string EnsureDecimalPlace(string text)
		{
			if (text.IndexOf('.') != -1)
			{
				return text;
			}
			return text + ".0";
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000BB9C File Offset: 0x00009D9C
		public static string ToString(byte value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000BBAC File Offset: 0x00009DAC
		public static string ToString(sbyte value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000BBBC File Offset: 0x00009DBC
		public static string ToString(decimal value)
		{
			return JsonConvert.EnsureDecimalPlace(value.ToString(null, CultureInfo.InvariantCulture));
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000BBD0 File Offset: 0x00009DD0
		public static string ToString(Guid value)
		{
			return '"' + value.ToString("D", CultureInfo.InvariantCulture) + '"';
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000BBF8 File Offset: 0x00009DF8
		public static string ToString(string value)
		{
			return JsonConvert.ToString(value, '"');
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000BC04 File Offset: 0x00009E04
		public static string ToString(string value, char delimter)
		{
			return JavaScriptUtils.ToEscapedJavaScriptString(value, delimter, true);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000BC10 File Offset: 0x00009E10
		public static string ToString(object value)
		{
			if (value == null)
			{
				return JsonConvert.Null;
			}
			IConvertible convertible = value as IConvertible;
			if (convertible != null)
			{
				switch (convertible.GetTypeCode())
				{
				case TypeCode.DBNull:
					return JsonConvert.Null;
				case TypeCode.Boolean:
					return JsonConvert.ToString(convertible.ToBoolean(CultureInfo.InvariantCulture));
				case TypeCode.Char:
					return JsonConvert.ToString(convertible.ToChar(CultureInfo.InvariantCulture));
				case TypeCode.SByte:
					return JsonConvert.ToString(convertible.ToSByte(CultureInfo.InvariantCulture));
				case TypeCode.Byte:
					return JsonConvert.ToString(convertible.ToByte(CultureInfo.InvariantCulture));
				case TypeCode.Int16:
					return JsonConvert.ToString(convertible.ToInt16(CultureInfo.InvariantCulture));
				case TypeCode.UInt16:
					return JsonConvert.ToString(convertible.ToUInt16(CultureInfo.InvariantCulture));
				case TypeCode.Int32:
					return JsonConvert.ToString(convertible.ToInt32(CultureInfo.InvariantCulture));
				case TypeCode.UInt32:
					return JsonConvert.ToString(convertible.ToUInt32(CultureInfo.InvariantCulture));
				case TypeCode.Int64:
					return JsonConvert.ToString(convertible.ToInt64(CultureInfo.InvariantCulture));
				case TypeCode.UInt64:
					return JsonConvert.ToString(convertible.ToUInt64(CultureInfo.InvariantCulture));
				case TypeCode.Single:
					return JsonConvert.ToString(convertible.ToSingle(CultureInfo.InvariantCulture));
				case TypeCode.Double:
					return JsonConvert.ToString(convertible.ToDouble(CultureInfo.InvariantCulture));
				case TypeCode.Decimal:
					return JsonConvert.ToString(convertible.ToDecimal(CultureInfo.InvariantCulture));
				case TypeCode.DateTime:
					return JsonConvert.ToString(convertible.ToDateTime(CultureInfo.InvariantCulture));
				case TypeCode.String:
					return JsonConvert.ToString(convertible.ToString(CultureInfo.InvariantCulture));
				}
			}
			throw new ArgumentException("Unsupported type: {0}. Use the JsonSerializer class to get the object's JSON representation.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				value.GetType()
			}));
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000BDC0 File Offset: 0x00009FC0
		private static bool IsJsonPrimitiveTypeCode(TypeCode typeCode)
		{
			switch (typeCode)
			{
			case TypeCode.DBNull:
			case TypeCode.Boolean:
			case TypeCode.Char:
			case TypeCode.SByte:
			case TypeCode.Byte:
			case TypeCode.Int16:
			case TypeCode.UInt16:
			case TypeCode.Int32:
			case TypeCode.UInt32:
			case TypeCode.Int64:
			case TypeCode.UInt64:
			case TypeCode.Single:
			case TypeCode.Double:
			case TypeCode.Decimal:
			case TypeCode.DateTime:
			case TypeCode.String:
				return true;
			}
			return false;
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000BE28 File Offset: 0x0000A028
		internal static bool IsJsonPrimitiveType(Type type)
		{
			return type == typeof(byte[]) || JsonConvert.IsJsonPrimitiveTypeCode(Type.GetTypeCode(type));
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000BE48 File Offset: 0x0000A048
		internal static bool IsJsonPrimitive(object value)
		{
			if (value == null)
			{
				return true;
			}
			IConvertible convertible = value as IConvertible;
			if (convertible != null)
			{
				return JsonConvert.IsJsonPrimitiveTypeCode(convertible.GetTypeCode());
			}
			return value is byte[];
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000BE88 File Offset: 0x0000A088
		public static string SerializeObject(object value)
		{
			return JsonConvert.SerializeObject(value, Formatting.None, null);
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000BE94 File Offset: 0x0000A094
		public static string SerializeObject(object value, Formatting formatting)
		{
			return JsonConvert.SerializeObject(value, formatting, null);
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000BEA0 File Offset: 0x0000A0A0
		public static string SerializeObject(object value, params JsonConverter[] converters)
		{
			return JsonConvert.SerializeObject(value, Formatting.None, converters);
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000BEAC File Offset: 0x0000A0AC
		public static string SerializeObject(object value, Formatting formatting, params JsonConverter[] converters)
		{
			JsonSerializerSettings settings = (converters != null && converters.Length > 0) ? new JsonSerializerSettings
			{
				Converters = converters
			} : null;
			return JsonConvert.SerializeObject(value, formatting, settings);
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000BEEC File Offset: 0x0000A0EC
		public static string SerializeObject(object value, Formatting formatting, JsonSerializerSettings settings)
		{
			JsonSerializer jsonSerializer = JsonSerializer.Create(settings);
			StringBuilder sb = new StringBuilder(128);
			StringWriter stringWriter = new StringWriter(sb, CultureInfo.InvariantCulture);
			using (JsonTextWriter jsonTextWriter = new JsonTextWriter(stringWriter))
			{
				jsonTextWriter.Formatting = formatting;
				jsonSerializer.Serialize(jsonTextWriter, value);
			}
			return stringWriter.ToString();
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000BF58 File Offset: 0x0000A158
		public static object DeserializeObject(string value)
		{
			return JsonConvert.DeserializeObject(value, null, null);
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000BF64 File Offset: 0x0000A164
		public static object DeserializeObject(string value, Type type)
		{
			return JsonConvert.DeserializeObject(value, type, null);
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000BF70 File Offset: 0x0000A170
		public static T DeserializeObject<T>(string value)
		{
			return JsonConvert.DeserializeObject<T>(value, null);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000BF7C File Offset: 0x0000A17C
		public static T DeserializeAnonymousType<T>(string value, T anonymousTypeObject)
		{
			return JsonConvert.DeserializeObject<T>(value);
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000BF84 File Offset: 0x0000A184
		public static T DeserializeObject<T>(string value, params JsonConverter[] converters)
		{
			return (T)((object)JsonConvert.DeserializeObject(value, typeof(T), converters));
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000BF9C File Offset: 0x0000A19C
		public static T DeserializeObject<T>(string value, JsonSerializerSettings settings)
		{
			return (T)((object)JsonConvert.DeserializeObject(value, typeof(T), settings));
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000BFB4 File Offset: 0x0000A1B4
		public static object DeserializeObject(string value, Type type, params JsonConverter[] converters)
		{
			JsonSerializerSettings settings = (converters != null && converters.Length > 0) ? new JsonSerializerSettings
			{
				Converters = converters
			} : null;
			return JsonConvert.DeserializeObject(value, type, settings);
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000BFF4 File Offset: 0x0000A1F4
		public static object DeserializeObject(string value, Type type, JsonSerializerSettings settings)
		{
			StringReader reader = new StringReader(value);
			JsonSerializer jsonSerializer = JsonSerializer.Create(settings);
			object result;
			using (JsonReader jsonReader = new JsonTextReader(reader))
			{
				result = jsonSerializer.Deserialize(jsonReader, type);
				if (jsonReader.Read() && jsonReader.TokenType != JsonToken.Comment)
				{
					throw new JsonSerializationException("Additional text found in JSON string after finishing deserializing object.");
				}
			}
			return result;
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000C064 File Offset: 0x0000A264
		public static void PopulateObject(string value, object target)
		{
			JsonConvert.PopulateObject(value, target, null);
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000C070 File Offset: 0x0000A270
		public static void PopulateObject(string value, object target, JsonSerializerSettings settings)
		{
			StringReader reader = new StringReader(value);
			JsonSerializer jsonSerializer = JsonSerializer.Create(settings);
			using (JsonReader jsonReader = new JsonTextReader(reader))
			{
				jsonSerializer.Populate(jsonReader, target);
				if (jsonReader.Read() && jsonReader.TokenType != JsonToken.Comment)
				{
					throw new JsonSerializationException("Additional text found in JSON string after finishing deserializing object.");
				}
			}
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000C0E0 File Offset: 0x0000A2E0
		public static string SerializeXmlNode(XmlNode node)
		{
			XmlNodeConverter xmlNodeConverter = new XmlNodeConverter();
			return JsonConvert.SerializeObject(node, new JsonConverter[]
			{
				xmlNodeConverter
			});
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000C110 File Offset: 0x0000A310
		public static XmlNode DeserializeXmlNode(string value)
		{
			return JsonConvert.DeserializeXmlNode(value, null);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000C11C File Offset: 0x0000A31C
		public static XmlNode DeserializeXmlNode(string value, string deserializeRootElementName)
		{
			XmlNodeConverter xmlNodeConverter = new XmlNodeConverter();
			xmlNodeConverter.DeserializeRootElementName = deserializeRootElementName;
			return (XmlDocument)JsonConvert.DeserializeObject(value, typeof(XmlDocument), new JsonConverter[]
			{
				xmlNodeConverter
			});
		}

		// Token: 0x040000B0 RID: 176
		public static readonly string True = "true";

		// Token: 0x040000B1 RID: 177
		public static readonly string False = "false";

		// Token: 0x040000B2 RID: 178
		public static readonly string Null = "null";

		// Token: 0x040000B3 RID: 179
		public static readonly string Undefined = "undefined";

		// Token: 0x040000B4 RID: 180
		public static readonly string PositiveInfinity = "Infinity";

		// Token: 0x040000B5 RID: 181
		public static readonly string NegativeInfinity = "-Infinity";

		// Token: 0x040000B6 RID: 182
		public static readonly string NaN = "NaN";

		// Token: 0x040000B7 RID: 183
		internal static readonly long InitialJavaScriptDateTicks = 621355968000000000L;
	}
}
