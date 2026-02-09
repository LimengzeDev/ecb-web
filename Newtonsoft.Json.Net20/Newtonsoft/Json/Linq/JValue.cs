using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x02000018 RID: 24
	public class JValue : JToken, IEquatable<JValue>
	{
		// Token: 0x06000151 RID: 337 RVA: 0x00006A34 File Offset: 0x00004C34
		internal JValue(object value, JTokenType type)
		{
			this._value = value;
			this._valueType = type;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00006A4C File Offset: 0x00004C4C
		public JValue(JValue other) : this(other.Value, other.Type)
		{
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00006A60 File Offset: 0x00004C60
		public JValue(long value) : this(value, JTokenType.Integer)
		{
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00006A70 File Offset: 0x00004C70
		public JValue(ulong value) : this(value, JTokenType.Integer)
		{
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00006A80 File Offset: 0x00004C80
		public JValue(double value) : this(value, JTokenType.Float)
		{
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00006A90 File Offset: 0x00004C90
		public JValue(DateTime value) : this(value, JTokenType.Date)
		{
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00006AA0 File Offset: 0x00004CA0
		public JValue(bool value) : this(value, JTokenType.Boolean)
		{
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00006AB0 File Offset: 0x00004CB0
		public JValue(string value) : this(value, JTokenType.String)
		{
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00006ABC File Offset: 0x00004CBC
		public JValue(object value) : this(value, JValue.GetValueType(null, value))
		{
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00006AE4 File Offset: 0x00004CE4
		internal override bool DeepEquals(JToken node)
		{
			JValue jvalue = node as JValue;
			return jvalue != null && JValue.ValuesEquals(this, jvalue);
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00006B0C File Offset: 0x00004D0C
		public override bool HasValues
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00006B10 File Offset: 0x00004D10
		private static bool Compare(JTokenType valueType, object objA, object objB)
		{
			if (objA == null && objB == null)
			{
				return true;
			}
			if (objA == null || objB == null)
			{
				return false;
			}
			switch (valueType)
			{
			case JTokenType.Comment:
			case JTokenType.String:
			case JTokenType.Boolean:
			case JTokenType.Raw:
				return objA.Equals(objB);
			case JTokenType.Integer:
				if (objA is ulong || objB is ulong)
				{
					return Convert.ToDecimal(objA, CultureInfo.InvariantCulture).Equals(Convert.ToDecimal(objB, CultureInfo.InvariantCulture));
				}
				return Convert.ToInt64(objA, CultureInfo.InvariantCulture).Equals(Convert.ToInt64(objB, CultureInfo.InvariantCulture));
			case JTokenType.Float:
				return Convert.ToDouble(objA, CultureInfo.InvariantCulture).Equals(Convert.ToDouble(objB, CultureInfo.InvariantCulture));
			case JTokenType.Date:
				return objA.Equals(objB);
			case JTokenType.Bytes:
			{
				byte[] array = objA as byte[];
				byte[] array2 = objB as byte[];
				return array != null && array2 != null && MiscellaneousUtils.ByteArrayCompare(array, array2);
			}
			}
			throw MiscellaneousUtils.CreateArgumentOutOfRangeException("valueType", valueType, "Unexpected value type: {0}".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				valueType
			}));
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00006C58 File Offset: 0x00004E58
		internal override JToken CloneToken()
		{
			return new JValue(this);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00006C60 File Offset: 0x00004E60
		public static JValue CreateComment(string value)
		{
			return new JValue(value, JTokenType.Comment);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00006C6C File Offset: 0x00004E6C
		public static JValue CreateString(string value)
		{
			return new JValue(value, JTokenType.String);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00006C78 File Offset: 0x00004E78
		private static JTokenType GetValueType(JTokenType? current, object value)
		{
			if (value == null)
			{
				return JTokenType.Null;
			}
			if (value == DBNull.Value)
			{
				return JTokenType.Null;
			}
			if (value is string)
			{
				return JValue.GetStringValueType(current);
			}
			if (value is long || value is int || value is short || value is sbyte || value is ulong || value is uint || value is ushort || value is byte)
			{
				return JTokenType.Integer;
			}
			if (value is double || value is float || value is decimal)
			{
				return JTokenType.Float;
			}
			if (value is DateTime)
			{
				return JTokenType.Date;
			}
			if (value is byte[])
			{
				return JTokenType.Bytes;
			}
			if (value is bool)
			{
				return JTokenType.Boolean;
			}
			throw new ArgumentException("Could not determine JSON object type for type {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				value.GetType()
			}));
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00006D84 File Offset: 0x00004F84
		private static JTokenType GetStringValueType(JTokenType? current)
		{
			if (current == null)
			{
				return JTokenType.String;
			}
			JTokenType value = current.Value;
			if (value == JTokenType.Comment || value == JTokenType.String || value == JTokenType.Raw)
			{
				return current.Value;
			}
			return JTokenType.String;
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000162 RID: 354 RVA: 0x00006DCC File Offset: 0x00004FCC
		public override JTokenType Type
		{
			get
			{
				return this._valueType;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000163 RID: 355 RVA: 0x00006DD4 File Offset: 0x00004FD4
		// (set) Token: 0x06000164 RID: 356 RVA: 0x00006DDC File Offset: 0x00004FDC
		public new object Value
		{
			get
			{
				return this._value;
			}
			set
			{
				Type type = (this._value != null) ? this._value.GetType() : null;
				Type type2 = (value != null) ? value.GetType() : null;
				if (type != type2)
				{
					this._valueType = JValue.GetValueType(new JTokenType?(this._valueType), value);
				}
				this._value = value;
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00006E44 File Offset: 0x00005044
		private static void WriteConvertableValue(JsonWriter writer, IList<JsonConverter> converters, Action<object> defaultWrite, object value)
		{
			JsonConverter jsonConverter;
			if (value != null && JsonSerializer.HasMatchingConverter(converters, value.GetType(), out jsonConverter))
			{
				jsonConverter.WriteJson(writer, value, new JsonSerializer());
				return;
			}
			defaultWrite(value);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00006E84 File Offset: 0x00005084
		public override void WriteTo(JsonWriter writer, params JsonConverter[] converters)
		{
			switch (this._valueType)
			{
			case JTokenType.Comment:
				writer.WriteComment(this._value.ToString());
				return;
			case JTokenType.Integer:
				JValue.WriteConvertableValue(writer, converters, delegate(object v)
				{
					writer.WriteValue(Convert.ToInt64(v, CultureInfo.InvariantCulture));
				}, this._value);
				return;
			case JTokenType.Float:
				JValue.WriteConvertableValue(writer, converters, delegate(object v)
				{
					writer.WriteValue(Convert.ToDouble(v, CultureInfo.InvariantCulture));
				}, this._value);
				return;
			case JTokenType.String:
				JValue.WriteConvertableValue(writer, converters, delegate(object v)
				{
					writer.WriteValue((v != null) ? v.ToString() : null);
				}, this._value);
				return;
			case JTokenType.Boolean:
				JValue.WriteConvertableValue(writer, converters, delegate(object v)
				{
					writer.WriteValue(Convert.ToBoolean(v, CultureInfo.InvariantCulture));
				}, this._value);
				return;
			case JTokenType.Null:
				writer.WriteNull();
				return;
			case JTokenType.Undefined:
				writer.WriteUndefined();
				return;
			case JTokenType.Date:
				JValue.WriteConvertableValue(writer, converters, delegate(object v)
				{
					writer.WriteValue(Convert.ToDateTime(v, CultureInfo.InvariantCulture));
				}, this._value);
				return;
			case JTokenType.Raw:
				writer.WriteRawValue((string)this._value);
				return;
			case JTokenType.Bytes:
				JValue.WriteConvertableValue(writer, converters, delegate(object v)
				{
					writer.WriteValue((byte[])v);
				}, this._value);
				return;
			default:
				throw MiscellaneousUtils.CreateArgumentOutOfRangeException("TokenType", this._valueType, "Unexpected token type.");
			}
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00007050 File Offset: 0x00005250
		internal override int GetDeepHashCode()
		{
			int num = (this._value != null) ? this._value.GetHashCode() : 0;
			return this._valueType.GetHashCode() ^ num;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00007090 File Offset: 0x00005290
		private static bool ValuesEquals(JValue v1, JValue v2)
		{
			return v1 == v2 || (v1._valueType == v2._valueType && JValue.Compare(v1._valueType, v1._value, v2._value));
		}

		// Token: 0x06000169 RID: 361 RVA: 0x000070C8 File Offset: 0x000052C8
		public bool Equals(JValue other)
		{
			return other != null && JValue.ValuesEquals(this, other);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x000070DC File Offset: 0x000052DC
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			JValue jvalue = obj as JValue;
			if (jvalue != null)
			{
				return this.Equals(jvalue);
			}
			return base.Equals(obj);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00007114 File Offset: 0x00005314
		public override int GetHashCode()
		{
			if (this._value == null)
			{
				return 0;
			}
			return this._value.GetHashCode();
		}

		// Token: 0x04000047 RID: 71
		private JTokenType _valueType;

		// Token: 0x04000048 RID: 72
		private object _value;
	}
}
