using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json
{
	// Token: 0x02000071 RID: 113
	public static class JsonConvert
	{
		// Token: 0x060004A9 RID: 1193 RVA: 0x00011388 File Offset: 0x0000F588
		public static string ToString(DateTime value)
		{
			return JsonConvert.ToString(value, DateFormatHandling.IsoDateFormat, DateTimeZoneHandling.RoundtripKind);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00011394 File Offset: 0x0000F594
		public static string ToString(DateTime value, DateFormatHandling format, DateTimeZoneHandling timeZoneHandling)
		{
			DateTime dateTime = JsonConvert.EnsureDateTime(value, timeZoneHandling);
			string result;
			using (StringWriter stringWriter = StringUtils.CreateStringWriter(64))
			{
				JsonConvert.WriteDateTimeString(stringWriter, dateTime, dateTime.GetUtcOffset(), dateTime.Kind, format, '"');
				result = stringWriter.ToString();
			}
			return result;
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x000113EC File Offset: 0x0000F5EC
		internal static DateTime EnsureDateTime(DateTime value, DateTimeZoneHandling timeZone)
		{
			switch (timeZone)
			{
			case DateTimeZoneHandling.Local:
				value = JsonConvert.SwitchToLocalTime(value);
				break;
			case DateTimeZoneHandling.Utc:
				value = JsonConvert.SwitchToUtcTime(value);
				break;
			case DateTimeZoneHandling.Unspecified:
				value = new DateTime(value.Ticks, DateTimeKind.Unspecified);
				break;
			case DateTimeZoneHandling.RoundtripKind:
				break;
			default:
				throw new ArgumentException("Invalid date time handling value.");
			}
			return value;
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00011444 File Offset: 0x0000F644
		public static string ToString(DateTimeOffset value)
		{
			return JsonConvert.ToString(value, DateFormatHandling.IsoDateFormat);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0001144D File Offset: 0x0000F64D
		public static string ToString(DateTimeOffset value, DateFormatHandling format)
		{
			return JsonConvert.ToString(value, format, '"');
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00011458 File Offset: 0x0000F658
		internal static string ToString(DateTimeOffset value, DateFormatHandling format, char quoteChar)
		{
			string result;
			using (StringWriter stringWriter = StringUtils.CreateStringWriter(64))
			{
				JsonConvert.WriteDateTimeString(stringWriter, (format == DateFormatHandling.IsoDateFormat) ? value.DateTime : value.UtcDateTime, value.Offset, DateTimeKind.Local, format, quoteChar);
				result = stringWriter.ToString();
			}
			return result;
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x000114B4 File Offset: 0x0000F6B4
		internal static void WriteDateTimeString(TextWriter writer, DateTime value, DateFormatHandling format, char quoteChar)
		{
			JsonConvert.WriteDateTimeString(writer, value, value.GetUtcOffset(), value.Kind, format, quoteChar);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x000114CC File Offset: 0x0000F6CC
		internal static void WriteDateTimeString(TextWriter writer, DateTime value, TimeSpan offset, DateTimeKind kind, DateFormatHandling format, char quoteChar)
		{
			if (format == DateFormatHandling.MicrosoftDateFormat)
			{
				long value2 = JsonConvert.ConvertDateTimeToJavaScriptTicks(value, offset);
				writer.Write(quoteChar);
				writer.Write("\\/Date(");
				writer.Write(value2);
				switch (kind)
				{
				case DateTimeKind.Unspecified:
					if (value != DateTime.MaxValue && value != DateTime.MinValue)
					{
						JsonConvert.WriteDateTimeOffset(writer, offset, format);
					}
					break;
				case DateTimeKind.Local:
					JsonConvert.WriteDateTimeOffset(writer, offset, format);
					break;
				}
				writer.Write(")\\/");
				writer.Write(quoteChar);
				return;
			}
			writer.Write(quoteChar);
			writer.Write(value.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFF", CultureInfo.InvariantCulture));
			switch (kind)
			{
			case DateTimeKind.Utc:
				writer.Write("Z");
				break;
			case DateTimeKind.Local:
				JsonConvert.WriteDateTimeOffset(writer, offset, format);
				break;
			}
			writer.Write(quoteChar);
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x000115AC File Offset: 0x0000F7AC
		internal static void WriteDateTimeOffset(TextWriter writer, TimeSpan offset, DateFormatHandling format)
		{
			writer.Write((offset.Ticks >= 0L) ? "+" : "-");
			int num = Math.Abs(offset.Hours);
			if (num < 10)
			{
				writer.Write(0);
			}
			writer.Write(num);
			if (format == DateFormatHandling.IsoDateFormat)
			{
				writer.Write(':');
			}
			int num2 = Math.Abs(offset.Minutes);
			if (num2 < 10)
			{
				writer.Write(0);
			}
			writer.Write(num2);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00011621 File Offset: 0x0000F821
		private static long ToUniversalTicks(DateTime dateTime)
		{
			if (dateTime.Kind == DateTimeKind.Utc)
			{
				return dateTime.Ticks;
			}
			return JsonConvert.ToUniversalTicks(dateTime, dateTime.GetUtcOffset());
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00011644 File Offset: 0x0000F844
		private static long ToUniversalTicks(DateTime dateTime, TimeSpan offset)
		{
			if (dateTime.Kind == DateTimeKind.Utc || dateTime == DateTime.MaxValue || dateTime == DateTime.MinValue)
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

		// Token: 0x060004B4 RID: 1204 RVA: 0x000116AC File Offset: 0x0000F8AC
		internal static long ConvertDateTimeToJavaScriptTicks(DateTime dateTime, TimeSpan offset)
		{
			long universialTicks = JsonConvert.ToUniversalTicks(dateTime, offset);
			return JsonConvert.UniversialTicksToJavaScriptTicks(universialTicks);
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x000116C7 File Offset: 0x0000F8C7
		internal static long ConvertDateTimeToJavaScriptTicks(DateTime dateTime)
		{
			return JsonConvert.ConvertDateTimeToJavaScriptTicks(dateTime, true);
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x000116D0 File Offset: 0x0000F8D0
		internal static long ConvertDateTimeToJavaScriptTicks(DateTime dateTime, bool convertToUtc)
		{
			long universialTicks = convertToUtc ? JsonConvert.ToUniversalTicks(dateTime) : dateTime.Ticks;
			return JsonConvert.UniversialTicksToJavaScriptTicks(universialTicks);
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x000116F8 File Offset: 0x0000F8F8
		private static long UniversialTicksToJavaScriptTicks(long universialTicks)
		{
			return (universialTicks - JsonConvert.InitialJavaScriptDateTicks) / 10000L;
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00011718 File Offset: 0x0000F918
		internal static DateTime ConvertJavaScriptTicksToDateTime(long javaScriptTicks)
		{
			DateTime result = new DateTime(javaScriptTicks * 10000L + JsonConvert.InitialJavaScriptDateTicks, DateTimeKind.Utc);
			return result;
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0001173C File Offset: 0x0000F93C
		private static DateTime SwitchToLocalTime(DateTime value)
		{
			switch (value.Kind)
			{
			case DateTimeKind.Unspecified:
				return new DateTime(value.Ticks, DateTimeKind.Local);
			case DateTimeKind.Utc:
				return value.ToLocalTime();
			case DateTimeKind.Local:
				return value;
			default:
				return value;
			}
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00011780 File Offset: 0x0000F980
		private static DateTime SwitchToUtcTime(DateTime value)
		{
			switch (value.Kind)
			{
			case DateTimeKind.Unspecified:
				return new DateTime(value.Ticks, DateTimeKind.Utc);
			case DateTimeKind.Utc:
				return value;
			case DateTimeKind.Local:
				return value.ToUniversalTime();
			default:
				return value;
			}
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x000117C2 File Offset: 0x0000F9C2
		public static string ToString(bool value)
		{
			if (!value)
			{
				return JsonConvert.False;
			}
			return JsonConvert.True;
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x000117D2 File Offset: 0x0000F9D2
		public static string ToString(char value)
		{
			return JsonConvert.ToString(char.ToString(value));
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x000117DF File Offset: 0x0000F9DF
		public static string ToString(Enum value)
		{
			return value.ToString("D");
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x000117EC File Offset: 0x0000F9EC
		public static string ToString(int value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x000117FB File Offset: 0x0000F9FB
		public static string ToString(short value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0001180A File Offset: 0x0000FA0A
		[CLSCompliant(false)]
		public static string ToString(ushort value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00011819 File Offset: 0x0000FA19
		[CLSCompliant(false)]
		public static string ToString(uint value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00011828 File Offset: 0x0000FA28
		public static string ToString(long value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00011837 File Offset: 0x0000FA37
		[CLSCompliant(false)]
		public static string ToString(ulong value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00011846 File Offset: 0x0000FA46
		public static string ToString(float value)
		{
			return JsonConvert.EnsureDecimalPlace((double)value, value.ToString("R", CultureInfo.InvariantCulture));
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00011860 File Offset: 0x0000FA60
		public static string ToString(double value)
		{
			return JsonConvert.EnsureDecimalPlace(value, value.ToString("R", CultureInfo.InvariantCulture));
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00011879 File Offset: 0x0000FA79
		private static string EnsureDecimalPlace(double value, string text)
		{
			if (double.IsNaN(value) || double.IsInfinity(value) || text.IndexOf('.') != -1 || text.IndexOf('E') != -1 || text.IndexOf('e') != -1)
			{
				return text;
			}
			return text + ".0";
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x000118B9 File Offset: 0x0000FAB9
		private static string EnsureDecimalPlace(string text)
		{
			if (text.IndexOf('.') != -1)
			{
				return text;
			}
			return text + ".0";
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x000118D3 File Offset: 0x0000FAD3
		public static string ToString(byte value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x000118E2 File Offset: 0x0000FAE2
		[CLSCompliant(false)]
		public static string ToString(sbyte value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x000118F1 File Offset: 0x0000FAF1
		public static string ToString(decimal value)
		{
			return JsonConvert.EnsureDecimalPlace(value.ToString(null, CultureInfo.InvariantCulture));
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00011905 File Offset: 0x0000FB05
		public static string ToString(Guid value)
		{
			return JsonConvert.ToString(value, '"');
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00011910 File Offset: 0x0000FB10
		internal static string ToString(Guid value, char quoteChar)
		{
			string arg = value.ToString("D", CultureInfo.InvariantCulture);
			return quoteChar + arg + quoteChar;
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x00011943 File Offset: 0x0000FB43
		public static string ToString(TimeSpan value)
		{
			return JsonConvert.ToString(value, '"');
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x0001194D File Offset: 0x0000FB4D
		internal static string ToString(TimeSpan value, char quoteChar)
		{
			return JsonConvert.ToString(value.ToString(), quoteChar);
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00011962 File Offset: 0x0000FB62
		public static string ToString(Uri value)
		{
			if (value == null)
			{
				return JsonConvert.Null;
			}
			return JsonConvert.ToString(value, '"');
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0001197B File Offset: 0x0000FB7B
		internal static string ToString(Uri value, char quoteChar)
		{
			return JsonConvert.ToString(value.ToString(), quoteChar);
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00011989 File Offset: 0x0000FB89
		public static string ToString(string value)
		{
			return JsonConvert.ToString(value, '"');
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00011993 File Offset: 0x0000FB93
		public static string ToString(string value, char delimiter)
		{
			if (delimiter != '"' && delimiter != '\'')
			{
				throw new ArgumentException("Delimiter must be a single or double quote.", "delimiter");
			}
			return JavaScriptUtils.ToEscapedJavaScriptString(value, delimiter, true);
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x000119B8 File Offset: 0x0000FBB8
		public static string ToString(object value)
		{
			if (value == null)
			{
				return JsonConvert.Null;
			}
			IConvertible convertible = ConvertUtils.ToConvertible(value);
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
			else
			{
				if (value is DateTimeOffset)
				{
					return JsonConvert.ToString((DateTimeOffset)value);
				}
				if (value is Guid)
				{
					return JsonConvert.ToString((Guid)value);
				}
				if (value is Uri)
				{
					return JsonConvert.ToString((Uri)value);
				}
				if (value is TimeSpan)
				{
					return JsonConvert.ToString((TimeSpan)value);
				}
			}
			throw new ArgumentException("Unsupported type: {0}. Use the JsonSerializer class to get the object's JSON representation.".FormatWith(CultureInfo.InvariantCulture, value.GetType()));
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00011BA4 File Offset: 0x0000FDA4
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

		// Token: 0x060004D5 RID: 1237 RVA: 0x00011C04 File Offset: 0x0000FE04
		internal static bool IsJsonPrimitiveType(Type type)
		{
			if (ReflectionUtils.IsNullableType(type))
			{
				type = Nullable.GetUnderlyingType(type);
			}
			return type == typeof(DateTimeOffset) || type == typeof(byte[]) || type == typeof(Uri) || type == typeof(TimeSpan) || type == typeof(Guid) || JsonConvert.IsJsonPrimitiveTypeCode(ConvertUtils.GetTypeCode(type));
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x00011C90 File Offset: 0x0000FE90
		public static string SerializeObject(object value)
		{
			return JsonConvert.SerializeObject(value, Formatting.None, null);
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00011C9A File Offset: 0x0000FE9A
		public static string SerializeObject(object value, Formatting formatting)
		{
			return JsonConvert.SerializeObject(value, formatting, null);
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x00011CA4 File Offset: 0x0000FEA4
		public static string SerializeObject(object value, params JsonConverter[] converters)
		{
			return JsonConvert.SerializeObject(value, Formatting.None, converters);
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00011CB0 File Offset: 0x0000FEB0
		public static string SerializeObject(object value, Formatting formatting, params JsonConverter[] converters)
		{
			JsonSerializerSettings settings = (converters != null && converters.Length > 0) ? new JsonSerializerSettings
			{
				Converters = converters
			} : null;
			return JsonConvert.SerializeObject(value, formatting, settings);
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00011CE0 File Offset: 0x0000FEE0
		public static string SerializeObject(object value, JsonSerializerSettings settings)
		{
			return JsonConvert.SerializeObject(value, Formatting.None, settings);
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00011CEC File Offset: 0x0000FEEC
		public static string SerializeObject(object value, Formatting formatting, JsonSerializerSettings settings)
		{
			JsonSerializer jsonSerializer = JsonSerializer.Create(settings);
			StringBuilder sb = new StringBuilder(256);
			StringWriter stringWriter = new StringWriter(sb, CultureInfo.InvariantCulture);
			using (JsonTextWriter jsonTextWriter = new JsonTextWriter(stringWriter))
			{
				jsonTextWriter.Formatting = formatting;
				jsonSerializer.Serialize(jsonTextWriter, value);
			}
			return stringWriter.ToString();
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00011D50 File Offset: 0x0000FF50
		public static Task<string> SerializeObjectAsync(object value)
		{
			return JsonConvert.SerializeObjectAsync(value, Formatting.None, null);
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00011D5A File Offset: 0x0000FF5A
		public static Task<string> SerializeObjectAsync(object value, Formatting formatting)
		{
			return JsonConvert.SerializeObjectAsync(value, formatting, null);
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00011D88 File Offset: 0x0000FF88
		public static Task<string> SerializeObjectAsync(object value, Formatting formatting, JsonSerializerSettings settings)
		{
			return Task.Factory.StartNew<string>(() => JsonConvert.SerializeObject(value, formatting, settings));
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00011DC6 File Offset: 0x0000FFC6
		public static object DeserializeObject(string value)
		{
			return JsonConvert.DeserializeObject(value, null, null);
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00011DD0 File Offset: 0x0000FFD0
		public static object DeserializeObject(string value, JsonSerializerSettings settings)
		{
			return JsonConvert.DeserializeObject(value, null, settings);
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00011DDA File Offset: 0x0000FFDA
		public static object DeserializeObject(string value, Type type)
		{
			return JsonConvert.DeserializeObject(value, type, null);
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00011DE4 File Offset: 0x0000FFE4
		public static T DeserializeObject<T>(string value)
		{
			return JsonConvert.DeserializeObject<T>(value, null);
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00011DED File Offset: 0x0000FFED
		public static T DeserializeAnonymousType<T>(string value, T anonymousTypeObject)
		{
			return JsonConvert.DeserializeObject<T>(value);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00011DF5 File Offset: 0x0000FFF5
		public static T DeserializeObject<T>(string value, params JsonConverter[] converters)
		{
			return (T)((object)JsonConvert.DeserializeObject(value, typeof(T), converters));
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00011E0D File Offset: 0x0001000D
		public static T DeserializeObject<T>(string value, JsonSerializerSettings settings)
		{
			return (T)((object)JsonConvert.DeserializeObject(value, typeof(T), settings));
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x00011E28 File Offset: 0x00010028
		public static object DeserializeObject(string value, Type type, params JsonConverter[] converters)
		{
			JsonSerializerSettings settings = (converters != null && converters.Length > 0) ? new JsonSerializerSettings
			{
				Converters = converters
			} : null;
			return JsonConvert.DeserializeObject(value, type, settings);
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00011E58 File Offset: 0x00010058
		public static object DeserializeObject(string value, Type type, JsonSerializerSettings settings)
		{
			ValidationUtils.ArgumentNotNull(value, "value");
			StringReader reader = new StringReader(value);
			JsonSerializer jsonSerializer = JsonSerializer.Create(settings);
			if (!jsonSerializer.IsCheckAdditionalContentSet())
			{
				jsonSerializer.CheckAdditionalContent = true;
			}
			return jsonSerializer.Deserialize(new JsonTextReader(reader), type);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00011E9A File Offset: 0x0001009A
		public static Task<T> DeserializeObjectAsync<T>(string value)
		{
			return JsonConvert.DeserializeObjectAsync<T>(value, null);
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00011EC0 File Offset: 0x000100C0
		public static Task<T> DeserializeObjectAsync<T>(string value, JsonSerializerSettings settings)
		{
			return Task.Factory.StartNew<T>(() => JsonConvert.DeserializeObject<T>(value, settings));
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00011EF7 File Offset: 0x000100F7
		public static Task<object> DeserializeObjectAsync(string value)
		{
			return JsonConvert.DeserializeObjectAsync(value, null, null);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00011F24 File Offset: 0x00010124
		public static Task<object> DeserializeObjectAsync(string value, Type type, JsonSerializerSettings settings)
		{
			return Task.Factory.StartNew<object>(() => JsonConvert.DeserializeObject(value, type, settings));
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00011F62 File Offset: 0x00010162
		public static void PopulateObject(string value, object target)
		{
			JsonConvert.PopulateObject(value, target, null);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00011F6C File Offset: 0x0001016C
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

		// Token: 0x060004EE RID: 1262 RVA: 0x00011FF4 File Offset: 0x000101F4
		public static Task PopulateObjectAsync(string value, object target, JsonSerializerSettings settings)
		{
			return Task.Factory.StartNew(delegate()
			{
				JsonConvert.PopulateObject(value, target, settings);
			});
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00012032 File Offset: 0x00010232
		public static string SerializeXmlNode(XmlNode node)
		{
			return JsonConvert.SerializeXmlNode(node, Formatting.None);
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0001203C File Offset: 0x0001023C
		public static string SerializeXmlNode(XmlNode node, Formatting formatting)
		{
			XmlNodeConverter xmlNodeConverter = new XmlNodeConverter();
			return JsonConvert.SerializeObject(node, formatting, new JsonConverter[]
			{
				xmlNodeConverter
			});
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x00012064 File Offset: 0x00010264
		public static string SerializeXmlNode(XmlNode node, Formatting formatting, bool omitRootObject)
		{
			XmlNodeConverter xmlNodeConverter = new XmlNodeConverter
			{
				OmitRootObject = omitRootObject
			};
			return JsonConvert.SerializeObject(node, formatting, new JsonConverter[]
			{
				xmlNodeConverter
			});
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00012093 File Offset: 0x00010293
		public static XmlDocument DeserializeXmlNode(string value)
		{
			return JsonConvert.DeserializeXmlNode(value, null);
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0001209C File Offset: 0x0001029C
		public static XmlDocument DeserializeXmlNode(string value, string deserializeRootElementName)
		{
			return JsonConvert.DeserializeXmlNode(value, deserializeRootElementName, false);
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x000120A8 File Offset: 0x000102A8
		public static XmlDocument DeserializeXmlNode(string value, string deserializeRootElementName, bool writeArrayAttribute)
		{
			XmlNodeConverter xmlNodeConverter = new XmlNodeConverter();
			xmlNodeConverter.DeserializeRootElementName = deserializeRootElementName;
			xmlNodeConverter.WriteArrayAttribute = writeArrayAttribute;
			return (XmlDocument)JsonConvert.DeserializeObject(value, typeof(XmlDocument), new JsonConverter[]
			{
				xmlNodeConverter
			});
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x000120EA File Offset: 0x000102EA
		public static string SerializeXNode(XObject node)
		{
			return JsonConvert.SerializeXNode(node, Formatting.None);
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x000120F3 File Offset: 0x000102F3
		public static string SerializeXNode(XObject node, Formatting formatting)
		{
			return JsonConvert.SerializeXNode(node, formatting, false);
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00012100 File Offset: 0x00010300
		public static string SerializeXNode(XObject node, Formatting formatting, bool omitRootObject)
		{
			XmlNodeConverter xmlNodeConverter = new XmlNodeConverter
			{
				OmitRootObject = omitRootObject
			};
			return JsonConvert.SerializeObject(node, formatting, new JsonConverter[]
			{
				xmlNodeConverter
			});
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0001212F File Offset: 0x0001032F
		public static XDocument DeserializeXNode(string value)
		{
			return JsonConvert.DeserializeXNode(value, null);
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00012138 File Offset: 0x00010338
		public static XDocument DeserializeXNode(string value, string deserializeRootElementName)
		{
			return JsonConvert.DeserializeXNode(value, deserializeRootElementName, false);
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x00012144 File Offset: 0x00010344
		public static XDocument DeserializeXNode(string value, string deserializeRootElementName, bool writeArrayAttribute)
		{
			XmlNodeConverter xmlNodeConverter = new XmlNodeConverter();
			xmlNodeConverter.DeserializeRootElementName = deserializeRootElementName;
			xmlNodeConverter.WriteArrayAttribute = writeArrayAttribute;
			return (XDocument)JsonConvert.DeserializeObject(value, typeof(XDocument), new JsonConverter[]
			{
				xmlNodeConverter
			});
		}

		// Token: 0x0400017C RID: 380
		public static readonly string True = "true";

		// Token: 0x0400017D RID: 381
		public static readonly string False = "false";

		// Token: 0x0400017E RID: 382
		public static readonly string Null = "null";

		// Token: 0x0400017F RID: 383
		public static readonly string Undefined = "undefined";

		// Token: 0x04000180 RID: 384
		public static readonly string PositiveInfinity = "Infinity";

		// Token: 0x04000181 RID: 385
		public static readonly string NegativeInfinity = "-Infinity";

		// Token: 0x04000182 RID: 386
		public static readonly string NaN = "NaN";

		// Token: 0x04000183 RID: 387
		internal static readonly long InitialJavaScriptDateTicks = 621355968000000000L;
	}
}
