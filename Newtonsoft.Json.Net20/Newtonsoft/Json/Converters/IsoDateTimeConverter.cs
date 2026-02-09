using System;
using System.Globalization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000028 RID: 40
	public class IsoDateTimeConverter : DateTimeConverterBase
	{
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060001DB RID: 475 RVA: 0x0000869C File Offset: 0x0000689C
		// (set) Token: 0x060001DC RID: 476 RVA: 0x000086A4 File Offset: 0x000068A4
		public DateTimeStyles DateTimeStyles
		{
			get
			{
				return this._dateTimeStyles;
			}
			set
			{
				this._dateTimeStyles = value;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060001DD RID: 477 RVA: 0x000086B0 File Offset: 0x000068B0
		// (set) Token: 0x060001DE RID: 478 RVA: 0x000086C4 File Offset: 0x000068C4
		public string DateTimeFormat
		{
			get
			{
				return this._dateTimeFormat ?? string.Empty;
			}
			set
			{
				this._dateTimeFormat = StringUtils.NullEmptyString(value);
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001DF RID: 479 RVA: 0x000086D4 File Offset: 0x000068D4
		// (set) Token: 0x060001E0 RID: 480 RVA: 0x000086E8 File Offset: 0x000068E8
		public CultureInfo Culture
		{
			get
			{
				return this._culture ?? CultureInfo.CurrentCulture;
			}
			set
			{
				this._culture = value;
			}
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x000086F4 File Offset: 0x000068F4
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			if (value is DateTime)
			{
				DateTime dateTime = (DateTime)value;
				if ((this._dateTimeStyles & DateTimeStyles.AdjustToUniversal) == DateTimeStyles.AdjustToUniversal || (this._dateTimeStyles & DateTimeStyles.AssumeUniversal) == DateTimeStyles.AssumeUniversal)
				{
					dateTime = dateTime.ToUniversalTime();
				}
				string value2 = dateTime.ToString(this._dateTimeFormat ?? "yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFFK", this.Culture);
				writer.WriteValue(value2);
				return;
			}
			throw new Exception("Unexpected value when converting date. Expected DateTime or DateTimeOffset, got {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				ReflectionUtils.GetObjectType(value)
			}));
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00008798 File Offset: 0x00006998
		public override object ReadJson(JsonReader reader, Type objectType, JsonSerializer serializer)
		{
			bool flag = ReflectionUtils.IsNullableType(objectType);
			if (flag)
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
				if (reader.TokenType != JsonToken.String)
				{
					throw new Exception("Unexpected token parsing date. Expected String, got {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						reader.TokenType
					}));
				}
				string text = reader.Value.ToString();
				if (string.IsNullOrEmpty(text) && flag)
				{
					return null;
				}
				if (!string.IsNullOrEmpty(this._dateTimeFormat))
				{
					return DateTime.ParseExact(text, this._dateTimeFormat, this.Culture, this._dateTimeStyles);
				}
				return DateTime.Parse(text, this.Culture, this._dateTimeStyles);
			}
		}

		// Token: 0x04000085 RID: 133
		private const string DefaultDateTimeFormat = "yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFFK";

		// Token: 0x04000086 RID: 134
		private DateTimeStyles _dateTimeStyles = DateTimeStyles.RoundtripKind;

		// Token: 0x04000087 RID: 135
		private string _dateTimeFormat;

		// Token: 0x04000088 RID: 136
		private CultureInfo _culture;
	}
}
