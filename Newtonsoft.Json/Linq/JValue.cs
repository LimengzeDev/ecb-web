using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.Linq.Expressions;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x0200003B RID: 59
	public class JValue : JToken, IEquatable<JValue>, IFormattable, IComparable, IComparable<JValue>
	{
		// Token: 0x0600026E RID: 622 RVA: 0x00009E3E File Offset: 0x0000803E
		internal JValue(object value, JTokenType type)
		{
			this._value = value;
			this._valueType = type;
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00009E54 File Offset: 0x00008054
		public JValue(JValue other) : this(other.Value, other.Type)
		{
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00009E68 File Offset: 0x00008068
		public JValue(long value) : this(value, JTokenType.Integer)
		{
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00009E77 File Offset: 0x00008077
		public JValue(char value) : this(value, JTokenType.String)
		{
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00009E86 File Offset: 0x00008086
		[CLSCompliant(false)]
		public JValue(ulong value) : this(value, JTokenType.Integer)
		{
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00009E95 File Offset: 0x00008095
		public JValue(double value) : this(value, JTokenType.Float)
		{
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00009EA4 File Offset: 0x000080A4
		public JValue(float value) : this(value, JTokenType.Float)
		{
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00009EB3 File Offset: 0x000080B3
		public JValue(DateTime value) : this(value, JTokenType.Date)
		{
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00009EC3 File Offset: 0x000080C3
		public JValue(bool value) : this(value, JTokenType.Boolean)
		{
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00009ED3 File Offset: 0x000080D3
		public JValue(string value) : this(value, JTokenType.String)
		{
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00009EDD File Offset: 0x000080DD
		public JValue(Guid value) : this(value, JTokenType.Guid)
		{
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00009EED File Offset: 0x000080ED
		public JValue(Uri value) : this(value, (value != null) ? JTokenType.Uri : JTokenType.Null)
		{
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00009F05 File Offset: 0x00008105
		public JValue(TimeSpan value) : this(value, JTokenType.TimeSpan)
		{
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00009F18 File Offset: 0x00008118
		public JValue(object value) : this(value, JValue.GetValueType(null, value))
		{
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00009F3C File Offset: 0x0000813C
		internal override bool DeepEquals(JToken node)
		{
			JValue jvalue = node as JValue;
			return jvalue != null && (jvalue == this || JValue.ValuesEquals(this, jvalue));
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600027D RID: 637 RVA: 0x00009F62 File Offset: 0x00008162
		public override bool HasValues
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00009F68 File Offset: 0x00008168
		private static int Compare(JTokenType valueType, object objA, object objB)
		{
			if (objA == null && objB == null)
			{
				return 0;
			}
			if (objA != null && objB == null)
			{
				return 1;
			}
			if (objA == null && objB != null)
			{
				return -1;
			}
			switch (valueType)
			{
			case JTokenType.Comment:
			case JTokenType.String:
			case JTokenType.Raw:
			{
				string strA = Convert.ToString(objA, CultureInfo.InvariantCulture);
				string strB = Convert.ToString(objB, CultureInfo.InvariantCulture);
				return string.CompareOrdinal(strA, strB);
			}
			case JTokenType.Integer:
				if (objA is ulong || objB is ulong || objA is decimal || objB is decimal)
				{
					return Convert.ToDecimal(objA, CultureInfo.InvariantCulture).CompareTo(Convert.ToDecimal(objB, CultureInfo.InvariantCulture));
				}
				if (objA is float || objB is float || objA is double || objB is double)
				{
					return JValue.CompareFloat(objA, objB);
				}
				return Convert.ToInt64(objA, CultureInfo.InvariantCulture).CompareTo(Convert.ToInt64(objB, CultureInfo.InvariantCulture));
			case JTokenType.Float:
				return JValue.CompareFloat(objA, objB);
			case JTokenType.Boolean:
			{
				bool flag = Convert.ToBoolean(objA, CultureInfo.InvariantCulture);
				bool value = Convert.ToBoolean(objB, CultureInfo.InvariantCulture);
				return flag.CompareTo(value);
			}
			case JTokenType.Date:
			{
				if (objA is DateTime)
				{
					DateTime dateTime = (DateTime)objA;
					DateTime value2;
					if (objB is DateTimeOffset)
					{
						value2 = ((DateTimeOffset)objB).DateTime;
					}
					else
					{
						value2 = Convert.ToDateTime(objB, CultureInfo.InvariantCulture);
					}
					return dateTime.CompareTo(value2);
				}
				DateTimeOffset dateTimeOffset = (DateTimeOffset)objA;
				DateTimeOffset other;
				if (objB is DateTimeOffset)
				{
					other = (DateTimeOffset)objB;
				}
				else
				{
					other = new DateTimeOffset(Convert.ToDateTime(objB, CultureInfo.InvariantCulture));
				}
				return dateTimeOffset.CompareTo(other);
			}
			case JTokenType.Bytes:
			{
				if (!(objB is byte[]))
				{
					throw new ArgumentException("Object must be of type byte[].");
				}
				byte[] array = objA as byte[];
				byte[] array2 = objB as byte[];
				if (array == null)
				{
					return -1;
				}
				if (array2 == null)
				{
					return 1;
				}
				return MiscellaneousUtils.ByteArrayCompare(array, array2);
			}
			case JTokenType.Guid:
			{
				if (!(objB is Guid))
				{
					throw new ArgumentException("Object must be of type Guid.");
				}
				Guid guid = (Guid)objA;
				Guid value3 = (Guid)objB;
				return guid.CompareTo(value3);
			}
			case JTokenType.Uri:
			{
				if (!(objB is Uri))
				{
					throw new ArgumentException("Object must be of type Uri.");
				}
				Uri uri = (Uri)objA;
				Uri uri2 = (Uri)objB;
				return Comparer<string>.Default.Compare(uri.ToString(), uri2.ToString());
			}
			case JTokenType.TimeSpan:
			{
				if (!(objB is TimeSpan))
				{
					throw new ArgumentException("Object must be of type TimeSpan.");
				}
				TimeSpan timeSpan = (TimeSpan)objA;
				TimeSpan value4 = (TimeSpan)objB;
				return timeSpan.CompareTo(value4);
			}
			}
			throw MiscellaneousUtils.CreateArgumentOutOfRangeException("valueType", valueType, "Unexpected value type: {0}".FormatWith(CultureInfo.InvariantCulture, valueType));
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000A210 File Offset: 0x00008410
		private static int CompareFloat(object objA, object objB)
		{
			double d = Convert.ToDouble(objA, CultureInfo.InvariantCulture);
			double num = Convert.ToDouble(objB, CultureInfo.InvariantCulture);
			if (MathUtils.ApproxEquals(d, num))
			{
				return 0;
			}
			return d.CompareTo(num);
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000A248 File Offset: 0x00008448
		private static bool Operation(ExpressionType operation, object objA, object objB, out object result)
		{
			if ((objA is string || objB is string) && (operation == ExpressionType.Add || operation == ExpressionType.AddAssign))
			{
				result = ((objA != null) ? objA.ToString() : null) + ((objB != null) ? objB.ToString() : null);
				return true;
			}
			if (objA is ulong || objB is ulong || objA is decimal || objB is decimal)
			{
				if (objA == null || objB == null)
				{
					result = null;
					return true;
				}
				decimal d = Convert.ToDecimal(objA, CultureInfo.InvariantCulture);
				decimal d2 = Convert.ToDecimal(objB, CultureInfo.InvariantCulture);
				if (operation > ExpressionType.Multiply)
				{
					if (operation <= ExpressionType.DivideAssign)
					{
						if (operation != ExpressionType.Subtract)
						{
							switch (operation)
							{
							case ExpressionType.AddAssign:
								goto IL_D6;
							case ExpressionType.AndAssign:
								goto IL_301;
							case ExpressionType.DivideAssign:
								goto IL_106;
							default:
								goto IL_301;
							}
						}
					}
					else
					{
						if (operation == ExpressionType.MultiplyAssign)
						{
							goto IL_F6;
						}
						if (operation != ExpressionType.SubtractAssign)
						{
							goto IL_301;
						}
					}
					result = d - d2;
					return true;
				}
				if (operation != ExpressionType.Add)
				{
					if (operation == ExpressionType.Divide)
					{
						goto IL_106;
					}
					if (operation != ExpressionType.Multiply)
					{
						goto IL_301;
					}
					goto IL_F6;
				}
				IL_D6:
				result = d + d2;
				return true;
				IL_F6:
				result = d * d2;
				return true;
				IL_106:
				result = d / d2;
				return true;
			}
			else if (objA is float || objB is float || objA is double || objB is double)
			{
				if (objA == null || objB == null)
				{
					result = null;
					return true;
				}
				double num = Convert.ToDouble(objA, CultureInfo.InvariantCulture);
				double num2 = Convert.ToDouble(objB, CultureInfo.InvariantCulture);
				if (operation > ExpressionType.Multiply)
				{
					if (operation <= ExpressionType.DivideAssign)
					{
						if (operation != ExpressionType.Subtract)
						{
							switch (operation)
							{
							case ExpressionType.AddAssign:
								goto IL_1B3;
							case ExpressionType.AndAssign:
								goto IL_301;
							case ExpressionType.DivideAssign:
								goto IL_1D7;
							default:
								goto IL_301;
							}
						}
					}
					else
					{
						if (operation == ExpressionType.MultiplyAssign)
						{
							goto IL_1CB;
						}
						if (operation != ExpressionType.SubtractAssign)
						{
							goto IL_301;
						}
					}
					result = num - num2;
					return true;
				}
				if (operation != ExpressionType.Add)
				{
					if (operation == ExpressionType.Divide)
					{
						goto IL_1D7;
					}
					if (operation != ExpressionType.Multiply)
					{
						goto IL_301;
					}
					goto IL_1CB;
				}
				IL_1B3:
				result = num + num2;
				return true;
				IL_1CB:
				result = num * num2;
				return true;
				IL_1D7:
				result = num / num2;
				return true;
			}
			else if (objA is int || objA is uint || objA is long || objA is short || objA is ushort || objA is sbyte || objA is byte || objB is int || objB is uint || objB is long || objB is short || objB is ushort || objB is sbyte || objB is byte)
			{
				if (objA == null || objB == null)
				{
					result = null;
					return true;
				}
				long num3 = Convert.ToInt64(objA, CultureInfo.InvariantCulture);
				long num4 = Convert.ToInt64(objB, CultureInfo.InvariantCulture);
				if (operation > ExpressionType.Multiply)
				{
					if (operation <= ExpressionType.DivideAssign)
					{
						if (operation != ExpressionType.Subtract)
						{
							switch (operation)
							{
							case ExpressionType.AddAssign:
								goto IL_2C9;
							case ExpressionType.AndAssign:
								goto IL_301;
							case ExpressionType.DivideAssign:
								goto IL_2F3;
							default:
								goto IL_301;
							}
						}
					}
					else
					{
						if (operation == ExpressionType.MultiplyAssign)
						{
							goto IL_2E5;
						}
						if (operation != ExpressionType.SubtractAssign)
						{
							goto IL_301;
						}
					}
					result = num3 - num4;
					return true;
				}
				if (operation != ExpressionType.Add)
				{
					if (operation == ExpressionType.Divide)
					{
						goto IL_2F3;
					}
					if (operation != ExpressionType.Multiply)
					{
						goto IL_301;
					}
					goto IL_2E5;
				}
				IL_2C9:
				result = num3 + num4;
				return true;
				IL_2E5:
				result = num3 * num4;
				return true;
				IL_2F3:
				result = num3 / num4;
				return true;
			}
			IL_301:
			result = null;
			return false;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000A55A File Offset: 0x0000875A
		internal override JToken CloneToken()
		{
			return new JValue(this);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000A562 File Offset: 0x00008762
		public static JValue CreateComment(string value)
		{
			return new JValue(value, JTokenType.Comment);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000A56B File Offset: 0x0000876B
		public static JValue CreateString(string value)
		{
			return new JValue(value, JTokenType.String);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000A574 File Offset: 0x00008774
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
			if (value is Enum)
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
			if (value is DateTimeOffset)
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
			if (value is Guid)
			{
				return JTokenType.Guid;
			}
			if (value is Uri)
			{
				return JTokenType.Uri;
			}
			if (value is TimeSpan)
			{
				return JTokenType.TimeSpan;
			}
			throw new ArgumentException("Could not determine JSON object type for type {0}.".FormatWith(CultureInfo.InvariantCulture, value.GetType()));
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000A670 File Offset: 0x00008870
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

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000286 RID: 646 RVA: 0x0000A6A6 File Offset: 0x000088A6
		public override JTokenType Type
		{
			get
			{
				return this._valueType;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000287 RID: 647 RVA: 0x0000A6AE File Offset: 0x000088AE
		// (set) Token: 0x06000288 RID: 648 RVA: 0x0000A6B8 File Offset: 0x000088B8
		public new object Value
		{
			get
			{
				return this._value;
			}
			set
			{
				Type left = (this._value != null) ? this._value.GetType() : null;
				Type right = (value != null) ? value.GetType() : null;
				if (left != right)
				{
					this._valueType = JValue.GetValueType(new JTokenType?(this._valueType), value);
				}
				this._value = value;
			}
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000A710 File Offset: 0x00008910
		public override void WriteTo(JsonWriter writer, params JsonConverter[] converters)
		{
			if (converters != null && converters.Length > 0 && this._value != null)
			{
				JsonConverter matchingConverter = JsonSerializer.GetMatchingConverter(converters, this._value.GetType());
				if (matchingConverter != null)
				{
					matchingConverter.WriteJson(writer, this._value, new JsonSerializer());
					return;
				}
			}
			switch (this._valueType)
			{
			case JTokenType.Comment:
				writer.WriteComment((this._value != null) ? this._value.ToString() : null);
				return;
			case JTokenType.Integer:
				writer.WriteValue(Convert.ToInt64(this._value, CultureInfo.InvariantCulture));
				return;
			case JTokenType.Float:
				if (this._value is decimal)
				{
					writer.WriteValue((decimal)this._value);
					return;
				}
				if (this._value is double)
				{
					writer.WriteValue((double)this._value);
					return;
				}
				if (this._value is float)
				{
					writer.WriteValue((float)this._value);
					return;
				}
				writer.WriteValue(Convert.ToDouble(this._value, CultureInfo.InvariantCulture));
				return;
			case JTokenType.String:
				writer.WriteValue((this._value != null) ? this._value.ToString() : null);
				return;
			case JTokenType.Boolean:
				writer.WriteValue(Convert.ToBoolean(this._value, CultureInfo.InvariantCulture));
				return;
			case JTokenType.Null:
				writer.WriteNull();
				return;
			case JTokenType.Undefined:
				writer.WriteUndefined();
				return;
			case JTokenType.Date:
				if (this._value is DateTimeOffset)
				{
					writer.WriteValue((DateTimeOffset)this._value);
					return;
				}
				writer.WriteValue(Convert.ToDateTime(this._value, CultureInfo.InvariantCulture));
				return;
			case JTokenType.Raw:
				writer.WriteRawValue((this._value != null) ? this._value.ToString() : null);
				return;
			case JTokenType.Bytes:
				writer.WriteValue((byte[])this._value);
				return;
			case JTokenType.Guid:
			case JTokenType.Uri:
			case JTokenType.TimeSpan:
				writer.WriteValue((this._value != null) ? this._value.ToString() : null);
				return;
			default:
				throw MiscellaneousUtils.CreateArgumentOutOfRangeException("TokenType", this._valueType, "Unexpected token type.");
			}
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000A924 File Offset: 0x00008B24
		internal override int GetDeepHashCode()
		{
			int num = (this._value != null) ? this._value.GetHashCode() : 0;
			return this._valueType.GetHashCode() ^ num;
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000A95A File Offset: 0x00008B5A
		private static bool ValuesEquals(JValue v1, JValue v2)
		{
			return v1 == v2 || (v1._valueType == v2._valueType && JValue.Compare(v1._valueType, v1._value, v2._value) == 0);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000A98C File Offset: 0x00008B8C
		public bool Equals(JValue other)
		{
			return other != null && JValue.ValuesEquals(this, other);
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000A99C File Offset: 0x00008B9C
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

		// Token: 0x0600028E RID: 654 RVA: 0x0000A9C7 File Offset: 0x00008BC7
		public override int GetHashCode()
		{
			if (this._value == null)
			{
				return 0;
			}
			return this._value.GetHashCode();
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000A9DE File Offset: 0x00008BDE
		public override string ToString()
		{
			if (this._value == null)
			{
				return string.Empty;
			}
			return this._value.ToString();
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000A9F9 File Offset: 0x00008BF9
		public string ToString(string format)
		{
			return this.ToString(format, CultureInfo.CurrentCulture);
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000AA07 File Offset: 0x00008C07
		public string ToString(IFormatProvider formatProvider)
		{
			return this.ToString(null, formatProvider);
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000AA14 File Offset: 0x00008C14
		public string ToString(string format, IFormatProvider formatProvider)
		{
			if (this._value == null)
			{
				return string.Empty;
			}
			IFormattable formattable = this._value as IFormattable;
			if (formattable != null)
			{
				return formattable.ToString(format, formatProvider);
			}
			return this._value.ToString();
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000AA52 File Offset: 0x00008C52
		protected override DynamicMetaObject GetMetaObject(Expression parameter)
		{
			return new DynamicProxyMetaObject<JValue>(parameter, this, new JValue.JValueDynamicProxy(), true);
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000AA64 File Offset: 0x00008C64
		int IComparable.CompareTo(object obj)
		{
			if (obj == null)
			{
				return 1;
			}
			object objB = (obj is JValue) ? ((JValue)obj).Value : obj;
			return JValue.Compare(this._valueType, this._value, objB);
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000AA9F File Offset: 0x00008C9F
		public int CompareTo(JValue obj)
		{
			if (obj == null)
			{
				return 1;
			}
			return JValue.Compare(this._valueType, this._value, obj._value);
		}

		// Token: 0x040000DB RID: 219
		private JTokenType _valueType;

		// Token: 0x040000DC RID: 220
		private object _value;

		// Token: 0x0200003C RID: 60
		private class JValueDynamicProxy : DynamicProxy<JValue>
		{
			// Token: 0x06000296 RID: 662 RVA: 0x0000AAC0 File Offset: 0x00008CC0
			public override bool TryConvert(JValue instance, ConvertBinder binder, out object result)
			{
				if (binder.Type == typeof(JValue))
				{
					result = instance;
					return true;
				}
				if (instance.Value == null)
				{
					result = null;
					return ReflectionUtils.IsNullable(binder.Type);
				}
				result = ConvertUtils.Convert(instance.Value, CultureInfo.InvariantCulture, binder.Type);
				return true;
			}

			// Token: 0x06000297 RID: 663 RVA: 0x0000AB1C File Offset: 0x00008D1C
			public override bool TryBinaryOperation(JValue instance, BinaryOperationBinder binder, object arg, out object result)
			{
				object objB = (arg is JValue) ? ((JValue)arg).Value : arg;
				ExpressionType operation = binder.Operation;
				if (operation <= ExpressionType.NotEqual)
				{
					if (operation <= ExpressionType.LessThanOrEqual)
					{
						if (operation != ExpressionType.Add)
						{
							switch (operation)
							{
							case ExpressionType.Divide:
								break;
							case ExpressionType.Equal:
								result = (JValue.Compare(instance.Type, instance.Value, objB) == 0);
								return true;
							case ExpressionType.ExclusiveOr:
							case ExpressionType.Invoke:
							case ExpressionType.Lambda:
							case ExpressionType.LeftShift:
								goto IL_199;
							case ExpressionType.GreaterThan:
								result = (JValue.Compare(instance.Type, instance.Value, objB) > 0);
								return true;
							case ExpressionType.GreaterThanOrEqual:
								result = (JValue.Compare(instance.Type, instance.Value, objB) >= 0);
								return true;
							case ExpressionType.LessThan:
								result = (JValue.Compare(instance.Type, instance.Value, objB) < 0);
								return true;
							case ExpressionType.LessThanOrEqual:
								result = (JValue.Compare(instance.Type, instance.Value, objB) <= 0);
								return true;
							default:
								goto IL_199;
							}
						}
					}
					else if (operation != ExpressionType.Multiply)
					{
						if (operation != ExpressionType.NotEqual)
						{
							goto IL_199;
						}
						result = (JValue.Compare(instance.Type, instance.Value, objB) != 0);
						return true;
					}
				}
				else if (operation <= ExpressionType.DivideAssign)
				{
					if (operation != ExpressionType.Subtract)
					{
						switch (operation)
						{
						case ExpressionType.AddAssign:
						case ExpressionType.DivideAssign:
							break;
						case ExpressionType.AndAssign:
							goto IL_199;
						default:
							goto IL_199;
						}
					}
				}
				else if (operation != ExpressionType.MultiplyAssign && operation != ExpressionType.SubtractAssign)
				{
					goto IL_199;
				}
				if (JValue.Operation(binder.Operation, instance.Value, objB, out result))
				{
					result = new JValue(result);
					return true;
				}
				IL_199:
				result = null;
				return false;
			}
		}
	}
}
