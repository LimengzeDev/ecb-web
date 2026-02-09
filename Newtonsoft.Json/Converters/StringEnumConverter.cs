using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000022 RID: 34
	public class StringEnumConverter : JsonConverter
	{
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00006B2E File Offset: 0x00004D2E
		// (set) Token: 0x06000161 RID: 353 RVA: 0x00006B36 File Offset: 0x00004D36
		public bool CamelCaseText { get; set; }

		// Token: 0x06000162 RID: 354 RVA: 0x00006B4C File Offset: 0x00004D4C
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			if (value == null)
			{
				writer.WriteNull();
				return;
			}
			Enum @enum = (Enum)value;
			string text = @enum.ToString("G");
			if (char.IsNumber(text[0]) || text[0] == '-')
			{
				writer.WriteValue(value);
				return;
			}
			BidirectionalDictionary<string, string> enumNameMap = this.GetEnumNameMap(@enum.GetType());
			string text2;
			enumNameMap.TryGetByFirst(text, out text2);
			text2 = (text2 ?? text);
			if (this.CamelCaseText)
			{
				string[] value2 = (from item in text2.Split(new char[]
				{
					','
				})
				select StringUtils.ToCamelCase(item.Trim())).ToArray<string>();
				text2 = string.Join(", ", value2);
			}
			writer.WriteValue(text2);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00006C10 File Offset: 0x00004E10
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			Type type = ReflectionUtils.IsNullableType(objectType) ? Nullable.GetUnderlyingType(objectType) : objectType;
			if (reader.TokenType == JsonToken.Null)
			{
				if (!ReflectionUtils.IsNullableType(objectType))
				{
					throw JsonSerializationException.Create(reader, "Cannot convert null value to {0}.".FormatWith(CultureInfo.InvariantCulture, objectType));
				}
				return null;
			}
			else
			{
				if (reader.TokenType == JsonToken.String)
				{
					BidirectionalDictionary<string, string> enumNameMap = this.GetEnumNameMap(type);
					string text;
					enumNameMap.TryGetBySecond(reader.Value.ToString(), out text);
					text = (text ?? reader.Value.ToString());
					return Enum.Parse(type, text, true);
				}
				if (reader.TokenType == JsonToken.Integer)
				{
					return ConvertUtils.ConvertOrCast(reader.Value, CultureInfo.InvariantCulture, type);
				}
				throw JsonSerializationException.Create(reader, "Unexpected token when parsing enum. Expected String or Integer, got {0}.".FormatWith(CultureInfo.InvariantCulture, reader.TokenType));
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00006CE0 File Offset: 0x00004EE0
		private BidirectionalDictionary<string, string> GetEnumNameMap(Type t)
		{
			BidirectionalDictionary<string, string> bidirectionalDictionary;
			if (!this._enumMemberNamesPerType.TryGetValue(t, out bidirectionalDictionary))
			{
				lock (this._enumMemberNamesPerType)
				{
					if (this._enumMemberNamesPerType.TryGetValue(t, out bidirectionalDictionary))
					{
						return bidirectionalDictionary;
					}
					bidirectionalDictionary = new BidirectionalDictionary<string, string>(StringComparer.OrdinalIgnoreCase, StringComparer.OrdinalIgnoreCase);
					foreach (FieldInfo fieldInfo in t.GetFields())
					{
						string name = fieldInfo.Name;
						string text = (from EnumMemberAttribute a in fieldInfo.GetCustomAttributes(typeof(EnumMemberAttribute), true)
						select a.Value).SingleOrDefault<string>() ?? fieldInfo.Name;
						string text2;
						if (bidirectionalDictionary.TryGetBySecond(text, out text2))
						{
							throw new InvalidOperationException("Enum name '{0}' already exists on enum '{1}'.".FormatWith(CultureInfo.InvariantCulture, text, t.Name));
						}
						bidirectionalDictionary.Set(name, text);
					}
					this._enumMemberNamesPerType[t] = bidirectionalDictionary;
				}
				return bidirectionalDictionary;
			}
			return bidirectionalDictionary;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00006E10 File Offset: 0x00005010
		public override bool CanConvert(Type objectType)
		{
			Type type = ReflectionUtils.IsNullableType(objectType) ? Nullable.GetUnderlyingType(objectType) : objectType;
			return type.IsEnum();
		}

		// Token: 0x04000082 RID: 130
		private readonly Dictionary<Type, BidirectionalDictionary<string, string>> _enumMemberNamesPerType = new Dictionary<Type, BidirectionalDictionary<string, string>>();
	}
}
