using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x0200003A RID: 58
	public abstract class JToken : IJEnumerable<JToken>, IEnumerable<JToken>, IEnumerable, IJsonLineInfo, ICloneable, IDynamicMetaObjectProvider
	{
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001ED RID: 493 RVA: 0x00008054 File Offset: 0x00006254
		public static JTokenEqualityComparer EqualityComparer
		{
			get
			{
				if (JToken._equalityComparer == null)
				{
					JToken._equalityComparer = new JTokenEqualityComparer();
				}
				return JToken._equalityComparer;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001EE RID: 494 RVA: 0x0000806C File Offset: 0x0000626C
		// (set) Token: 0x060001EF RID: 495 RVA: 0x00008074 File Offset: 0x00006274
		public JContainer Parent
		{
			[DebuggerStepThrough]
			get
			{
				return this._parent;
			}
			internal set
			{
				this._parent = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x00008080 File Offset: 0x00006280
		public JToken Root
		{
			get
			{
				JContainer parent = this.Parent;
				if (parent == null)
				{
					return this;
				}
				while (parent.Parent != null)
				{
					parent = parent.Parent;
				}
				return parent;
			}
		}

		// Token: 0x060001F1 RID: 497
		internal abstract JToken CloneToken();

		// Token: 0x060001F2 RID: 498
		internal abstract bool DeepEquals(JToken node);

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001F3 RID: 499
		public abstract JTokenType Type { get; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001F4 RID: 500
		public abstract bool HasValues { get; }

		// Token: 0x060001F5 RID: 501 RVA: 0x000080A9 File Offset: 0x000062A9
		public static bool DeepEquals(JToken t1, JToken t2)
		{
			return t1 == t2 || (t1 != null && t2 != null && t1.DeepEquals(t2));
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x000080C0 File Offset: 0x000062C0
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x000080C8 File Offset: 0x000062C8
		public JToken Next
		{
			get
			{
				return this._next;
			}
			internal set
			{
				this._next = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x000080D1 File Offset: 0x000062D1
		// (set) Token: 0x060001F9 RID: 505 RVA: 0x000080D9 File Offset: 0x000062D9
		public JToken Previous
		{
			get
			{
				return this._previous;
			}
			internal set
			{
				this._previous = value;
			}
		}

		// Token: 0x060001FA RID: 506 RVA: 0x000080E2 File Offset: 0x000062E2
		internal JToken()
		{
		}

		// Token: 0x060001FB RID: 507 RVA: 0x000080EC File Offset: 0x000062EC
		public void AddAfterSelf(object content)
		{
			if (this._parent == null)
			{
				throw new InvalidOperationException("The parent is missing.");
			}
			int num = this._parent.IndexOfItem(this);
			this._parent.AddInternal(num + 1, content, false);
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000812C File Offset: 0x0000632C
		public void AddBeforeSelf(object content)
		{
			if (this._parent == null)
			{
				throw new InvalidOperationException("The parent is missing.");
			}
			int index = this._parent.IndexOfItem(this);
			this._parent.AddInternal(index, content, false);
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00008264 File Offset: 0x00006464
		public IEnumerable<JToken> Ancestors()
		{
			for (JToken parent = this.Parent; parent != null; parent = parent.Parent)
			{
				yield return parent;
			}
			yield break;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00008390 File Offset: 0x00006590
		public IEnumerable<JToken> AfterSelf()
		{
			if (this.Parent != null)
			{
				for (JToken o = this.Next; o != null; o = o.Next)
				{
					yield return o;
				}
			}
			yield break;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x000084B8 File Offset: 0x000066B8
		public IEnumerable<JToken> BeforeSelf()
		{
			for (JToken o = this.Parent.First; o != this; o = o.Next)
			{
				yield return o;
			}
			yield break;
		}

		// Token: 0x1700005C RID: 92
		public virtual JToken this[object key]
		{
			get
			{
				throw new InvalidOperationException("Cannot access child value on {0}.".FormatWith(CultureInfo.InvariantCulture, base.GetType()));
			}
			set
			{
				throw new InvalidOperationException("Cannot set child value on {0}.".FormatWith(CultureInfo.InvariantCulture, base.GetType()));
			}
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00008510 File Offset: 0x00006710
		public virtual T Value<T>(object key)
		{
			JToken token = this[key];
			return token.Convert<JToken, T>();
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000203 RID: 515 RVA: 0x0000852B File Offset: 0x0000672B
		public virtual JToken First
		{
			get
			{
				throw new InvalidOperationException("Cannot access child value on {0}.".FormatWith(CultureInfo.InvariantCulture, base.GetType()));
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000204 RID: 516 RVA: 0x00008547 File Offset: 0x00006747
		public virtual JToken Last
		{
			get
			{
				throw new InvalidOperationException("Cannot access child value on {0}.".FormatWith(CultureInfo.InvariantCulture, base.GetType()));
			}
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00008563 File Offset: 0x00006763
		public virtual JEnumerable<JToken> Children()
		{
			return JEnumerable<JToken>.Empty;
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000856A File Offset: 0x0000676A
		public JEnumerable<T> Children<T>() where T : JToken
		{
			return new JEnumerable<T>(this.Children().OfType<T>());
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00008581 File Offset: 0x00006781
		public virtual IEnumerable<T> Values<T>()
		{
			throw new InvalidOperationException("Cannot access child value on {0}.".FormatWith(CultureInfo.InvariantCulture, base.GetType()));
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000859D File Offset: 0x0000679D
		public void Remove()
		{
			if (this._parent == null)
			{
				throw new InvalidOperationException("The parent is missing.");
			}
			this._parent.RemoveItem(this);
		}

		// Token: 0x06000209 RID: 521 RVA: 0x000085BF File Offset: 0x000067BF
		public void Replace(JToken value)
		{
			if (this._parent == null)
			{
				throw new InvalidOperationException("The parent is missing.");
			}
			this._parent.ReplaceItem(this, value);
		}

		// Token: 0x0600020A RID: 522
		public abstract void WriteTo(JsonWriter writer, params JsonConverter[] converters);

		// Token: 0x0600020B RID: 523 RVA: 0x000085E1 File Offset: 0x000067E1
		public override string ToString()
		{
			return this.ToString(Formatting.Indented, new JsonConverter[0]);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x000085F0 File Offset: 0x000067F0
		public string ToString(Formatting formatting, params JsonConverter[] converters)
		{
			string result;
			using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
			{
				this.WriteTo(new JsonTextWriter(stringWriter)
				{
					Formatting = formatting
				}, converters);
				result = stringWriter.ToString();
			}
			return result;
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00008644 File Offset: 0x00006844
		private static JValue EnsureValue(JToken value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value is JProperty)
			{
				value = ((JProperty)value).Value;
			}
			return value as JValue;
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000867C File Offset: 0x0000687C
		private static string GetType(JToken token)
		{
			ValidationUtils.ArgumentNotNull(token, "token");
			if (token is JProperty)
			{
				token = ((JProperty)token).Value;
			}
			return token.Type.ToString();
		}

		// Token: 0x0600020F RID: 527 RVA: 0x000086AE File Offset: 0x000068AE
		private static bool ValidateToken(JToken o, JTokenType[] validTypes, bool nullable)
		{
			return Array.IndexOf<JTokenType>(validTypes, o.Type) != -1 || (nullable && (o.Type == JTokenType.Null || o.Type == JTokenType.Undefined));
		}

		// Token: 0x06000210 RID: 528 RVA: 0x000086DC File Offset: 0x000068DC
		public static explicit operator bool(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.BooleanTypes, false))
			{
				throw new ArgumentException("Can not convert {0} to Boolean.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			return Convert.ToBoolean(jvalue.Value, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000872C File Offset: 0x0000692C
		public static explicit operator DateTimeOffset(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.DateTimeTypes, false))
			{
				throw new ArgumentException("Can not convert {0} to DateTimeOffset.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			if (jvalue.Value is DateTimeOffset)
			{
				return (DateTimeOffset)jvalue.Value;
			}
			if (jvalue.Value is string)
			{
				return DateTimeOffset.Parse((string)jvalue.Value);
			}
			return new DateTimeOffset(Convert.ToDateTime(jvalue.Value, CultureInfo.InvariantCulture));
		}

		// Token: 0x06000212 RID: 530 RVA: 0x000087B8 File Offset: 0x000069B8
		public static explicit operator bool?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.BooleanTypes, true))
			{
				throw new ArgumentException("Can not convert {0} to Boolean.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			if (jvalue.Value == null)
			{
				return null;
			}
			return new bool?(Convert.ToBoolean(jvalue.Value, CultureInfo.InvariantCulture));
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000882C File Offset: 0x00006A2C
		public static explicit operator long(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.NumberTypes, false))
			{
				throw new ArgumentException("Can not convert {0} to Int64.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			return Convert.ToInt64(jvalue.Value, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000887C File Offset: 0x00006A7C
		public static explicit operator DateTime?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.DateTimeTypes, true))
			{
				throw new ArgumentException("Can not convert {0} to DateTime.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			if (jvalue.Value == null)
			{
				return null;
			}
			return new DateTime?(Convert.ToDateTime(jvalue.Value, CultureInfo.InvariantCulture));
		}

		// Token: 0x06000215 RID: 533 RVA: 0x000088F0 File Offset: 0x00006AF0
		public static explicit operator DateTimeOffset?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.DateTimeTypes, true))
			{
				throw new ArgumentException("Can not convert {0} to DateTimeOffset.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			if (jvalue.Value == null)
			{
				return null;
			}
			if (jvalue.Value is DateTimeOffset)
			{
				return (DateTimeOffset?)jvalue.Value;
			}
			if (jvalue.Value is string)
			{
				return new DateTimeOffset?(DateTimeOffset.Parse((string)jvalue.Value));
			}
			return new DateTimeOffset?(new DateTimeOffset(Convert.ToDateTime(jvalue.Value, CultureInfo.InvariantCulture)));
		}

		// Token: 0x06000216 RID: 534 RVA: 0x000089A8 File Offset: 0x00006BA8
		public static explicit operator decimal?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.NumberTypes, true))
			{
				throw new ArgumentException("Can not convert {0} to Decimal.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			if (jvalue.Value == null)
			{
				return null;
			}
			return new decimal?(Convert.ToDecimal(jvalue.Value, CultureInfo.InvariantCulture));
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00008A1C File Offset: 0x00006C1C
		public static explicit operator double?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.NumberTypes, true))
			{
				throw new ArgumentException("Can not convert {0} to Double.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			if (jvalue.Value == null)
			{
				return null;
			}
			return new double?(Convert.ToDouble(jvalue.Value, CultureInfo.InvariantCulture));
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00008A90 File Offset: 0x00006C90
		public static explicit operator char?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.CharTypes, true))
			{
				throw new ArgumentException("Can not convert {0} to Char.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			if (jvalue.Value == null)
			{
				return null;
			}
			return new char?(Convert.ToChar(jvalue.Value, CultureInfo.InvariantCulture));
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00008B04 File Offset: 0x00006D04
		public static explicit operator int(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.NumberTypes, false))
			{
				throw new ArgumentException("Can not convert {0} to Int32.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			return Convert.ToInt32(jvalue.Value, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00008B54 File Offset: 0x00006D54
		public static explicit operator short(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.NumberTypes, false))
			{
				throw new ArgumentException("Can not convert {0} to Int16.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			return Convert.ToInt16(jvalue.Value, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00008BA4 File Offset: 0x00006DA4
		[CLSCompliant(false)]
		public static explicit operator ushort(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.NumberTypes, false))
			{
				throw new ArgumentException("Can not convert {0} to UInt16.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			return Convert.ToUInt16(jvalue.Value, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00008BF4 File Offset: 0x00006DF4
		[CLSCompliant(false)]
		public static explicit operator char(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.CharTypes, false))
			{
				throw new ArgumentException("Can not convert {0} to Char.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			return Convert.ToChar(jvalue.Value, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00008C44 File Offset: 0x00006E44
		public static explicit operator byte(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.NumberTypes, false))
			{
				throw new ArgumentException("Can not convert {0} to Byte.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			return Convert.ToByte(jvalue.Value, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00008C94 File Offset: 0x00006E94
		public static explicit operator int?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.NumberTypes, true))
			{
				throw new ArgumentException("Can not convert {0} to Int32.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			if (jvalue.Value == null)
			{
				return null;
			}
			return new int?(Convert.ToInt32(jvalue.Value, CultureInfo.InvariantCulture));
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00008D08 File Offset: 0x00006F08
		public static explicit operator short?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.NumberTypes, true))
			{
				throw new ArgumentException("Can not convert {0} to Int16.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			if (jvalue.Value == null)
			{
				return null;
			}
			return new short?(Convert.ToInt16(jvalue.Value, CultureInfo.InvariantCulture));
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00008D7C File Offset: 0x00006F7C
		[CLSCompliant(false)]
		public static explicit operator ushort?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.NumberTypes, true))
			{
				throw new ArgumentException("Can not convert {0} to UInt16.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			if (jvalue.Value == null)
			{
				return null;
			}
			return new ushort?(Convert.ToUInt16(jvalue.Value, CultureInfo.InvariantCulture));
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00008DF0 File Offset: 0x00006FF0
		public static explicit operator byte?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.NumberTypes, true))
			{
				throw new ArgumentException("Can not convert {0} to Byte.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			if (jvalue.Value == null)
			{
				return null;
			}
			return new byte?(Convert.ToByte(jvalue.Value, CultureInfo.InvariantCulture));
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00008E64 File Offset: 0x00007064
		public static explicit operator DateTime(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.DateTimeTypes, false))
			{
				throw new ArgumentException("Can not convert {0} to DateTime.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			return Convert.ToDateTime(jvalue.Value, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00008EB4 File Offset: 0x000070B4
		public static explicit operator long?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.NumberTypes, true))
			{
				throw new ArgumentException("Can not convert {0} to Int64.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			if (jvalue.Value == null)
			{
				return null;
			}
			return new long?(Convert.ToInt64(jvalue.Value, CultureInfo.InvariantCulture));
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00008F28 File Offset: 0x00007128
		public static explicit operator float?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.NumberTypes, true))
			{
				throw new ArgumentException("Can not convert {0} to Single.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			if (jvalue.Value == null)
			{
				return null;
			}
			return new float?(Convert.ToSingle(jvalue.Value, CultureInfo.InvariantCulture));
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00008F9C File Offset: 0x0000719C
		public static explicit operator decimal(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.NumberTypes, false))
			{
				throw new ArgumentException("Can not convert {0} to Decimal.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			return Convert.ToDecimal(jvalue.Value, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00008FEC File Offset: 0x000071EC
		[CLSCompliant(false)]
		public static explicit operator uint?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.NumberTypes, true))
			{
				throw new ArgumentException("Can not convert {0} to UInt32.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			if (jvalue.Value == null)
			{
				return null;
			}
			return new uint?(Convert.ToUInt32(jvalue.Value, CultureInfo.InvariantCulture));
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00009060 File Offset: 0x00007260
		[CLSCompliant(false)]
		public static explicit operator ulong?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.NumberTypes, true))
			{
				throw new ArgumentException("Can not convert {0} to UInt64.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			if (jvalue.Value == null)
			{
				return null;
			}
			return new ulong?(Convert.ToUInt64(jvalue.Value, CultureInfo.InvariantCulture));
		}

		// Token: 0x06000228 RID: 552 RVA: 0x000090D4 File Offset: 0x000072D4
		public static explicit operator double(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.NumberTypes, false))
			{
				throw new ArgumentException("Can not convert {0} to Double.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			return Convert.ToDouble(jvalue.Value, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00009124 File Offset: 0x00007324
		public static explicit operator float(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.NumberTypes, false))
			{
				throw new ArgumentException("Can not convert {0} to Single.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			return Convert.ToSingle(jvalue.Value, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00009174 File Offset: 0x00007374
		public static explicit operator string(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.StringTypes, true))
			{
				throw new ArgumentException("Can not convert {0} to String.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			if (jvalue.Value == null)
			{
				return null;
			}
			if (jvalue.Value is byte[])
			{
				return Convert.ToBase64String((byte[])jvalue.Value);
			}
			return Convert.ToString(jvalue.Value, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600022B RID: 555 RVA: 0x000091F4 File Offset: 0x000073F4
		[CLSCompliant(false)]
		public static explicit operator uint(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.NumberTypes, false))
			{
				throw new ArgumentException("Can not convert {0} to UInt32.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			return Convert.ToUInt32(jvalue.Value, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00009244 File Offset: 0x00007444
		[CLSCompliant(false)]
		public static explicit operator ulong(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.NumberTypes, false))
			{
				throw new ArgumentException("Can not convert {0} to UInt64.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			return Convert.ToUInt64(jvalue.Value, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00009294 File Offset: 0x00007494
		public static explicit operator byte[](JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.BytesTypes, false))
			{
				throw new ArgumentException("Can not convert {0} to byte array.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			if (jvalue.Value is string)
			{
				return Convert.FromBase64String(Convert.ToString(jvalue.Value, CultureInfo.InvariantCulture));
			}
			return (byte[])jvalue.Value;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x00009308 File Offset: 0x00007508
		public static explicit operator Guid(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.GuidTypes, false))
			{
				throw new ArgumentException("Can not convert {0} to Guid.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			if (!(jvalue.Value is Guid))
			{
				return new Guid(Convert.ToString(jvalue.Value, CultureInfo.InvariantCulture));
			}
			return (Guid)jvalue.Value;
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00009378 File Offset: 0x00007578
		public static explicit operator Guid?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.GuidTypes, true))
			{
				throw new ArgumentException("Can not convert {0} to Guid.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			if (jvalue.Value == null)
			{
				return null;
			}
			return new Guid?((jvalue.Value is Guid) ? ((Guid)jvalue.Value) : new Guid(Convert.ToString(jvalue.Value, CultureInfo.InvariantCulture)));
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000940C File Offset: 0x0000760C
		public static explicit operator TimeSpan(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.TimeSpanTypes, false))
			{
				throw new ArgumentException("Can not convert {0} to TimeSpan.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			if (!(jvalue.Value is TimeSpan))
			{
				return ConvertUtils.ParseTimeSpan(Convert.ToString(jvalue.Value, CultureInfo.InvariantCulture));
			}
			return (TimeSpan)jvalue.Value;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000947C File Offset: 0x0000767C
		public static explicit operator TimeSpan?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.TimeSpanTypes, true))
			{
				throw new ArgumentException("Can not convert {0} to TimeSpan.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			if (jvalue.Value == null)
			{
				return null;
			}
			return new TimeSpan?((jvalue.Value is TimeSpan) ? ((TimeSpan)jvalue.Value) : ConvertUtils.ParseTimeSpan(Convert.ToString(jvalue.Value, CultureInfo.InvariantCulture)));
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00009510 File Offset: 0x00007710
		public static explicit operator Uri(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateToken(jvalue, JToken.UriTypes, true))
			{
				throw new ArgumentException("Can not convert {0} to Uri.".FormatWith(CultureInfo.InvariantCulture, JToken.GetType(value)));
			}
			if (jvalue.Value == null)
			{
				return null;
			}
			if (!(jvalue.Value is Uri))
			{
				return new Uri(Convert.ToString(jvalue.Value, CultureInfo.InvariantCulture));
			}
			return (Uri)jvalue.Value;
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000958D File Offset: 0x0000778D
		public static implicit operator JToken(bool value)
		{
			return new JValue(value);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00009595 File Offset: 0x00007795
		public static implicit operator JToken(DateTimeOffset value)
		{
			return new JValue(value);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x000095A2 File Offset: 0x000077A2
		public static implicit operator JToken(bool? value)
		{
			return new JValue(value);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x000095AF File Offset: 0x000077AF
		public static implicit operator JToken(long value)
		{
			return new JValue(value);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x000095B7 File Offset: 0x000077B7
		public static implicit operator JToken(DateTime? value)
		{
			return new JValue(value);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x000095C4 File Offset: 0x000077C4
		public static implicit operator JToken(DateTimeOffset? value)
		{
			return new JValue(value);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x000095D1 File Offset: 0x000077D1
		public static implicit operator JToken(decimal? value)
		{
			return new JValue(value);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x000095DE File Offset: 0x000077DE
		public static implicit operator JToken(double? value)
		{
			return new JValue(value);
		}

		// Token: 0x0600023B RID: 571 RVA: 0x000095EB File Offset: 0x000077EB
		[CLSCompliant(false)]
		public static implicit operator JToken(short value)
		{
			return new JValue((long)value);
		}

		// Token: 0x0600023C RID: 572 RVA: 0x000095F4 File Offset: 0x000077F4
		[CLSCompliant(false)]
		public static implicit operator JToken(ushort value)
		{
			return new JValue((long)((ulong)value));
		}

		// Token: 0x0600023D RID: 573 RVA: 0x000095FD File Offset: 0x000077FD
		public static implicit operator JToken(int value)
		{
			return new JValue((long)value);
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00009606 File Offset: 0x00007806
		public static implicit operator JToken(int? value)
		{
			return new JValue(value);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00009613 File Offset: 0x00007813
		public static implicit operator JToken(DateTime value)
		{
			return new JValue(value);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000961B File Offset: 0x0000781B
		public static implicit operator JToken(long? value)
		{
			return new JValue(value);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00009628 File Offset: 0x00007828
		public static implicit operator JToken(float? value)
		{
			return new JValue(value);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00009635 File Offset: 0x00007835
		public static implicit operator JToken(decimal value)
		{
			return new JValue(value);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00009642 File Offset: 0x00007842
		[CLSCompliant(false)]
		public static implicit operator JToken(short? value)
		{
			return new JValue(value);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000964F File Offset: 0x0000784F
		[CLSCompliant(false)]
		public static implicit operator JToken(ushort? value)
		{
			return new JValue(value);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000965C File Offset: 0x0000785C
		[CLSCompliant(false)]
		public static implicit operator JToken(uint? value)
		{
			return new JValue(value);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00009669 File Offset: 0x00007869
		[CLSCompliant(false)]
		public static implicit operator JToken(ulong? value)
		{
			return new JValue(value);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00009676 File Offset: 0x00007876
		public static implicit operator JToken(double value)
		{
			return new JValue(value);
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000967E File Offset: 0x0000787E
		public static implicit operator JToken(float value)
		{
			return new JValue(value);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00009686 File Offset: 0x00007886
		public static implicit operator JToken(string value)
		{
			return new JValue(value);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000968E File Offset: 0x0000788E
		[CLSCompliant(false)]
		public static implicit operator JToken(uint value)
		{
			return new JValue((long)((ulong)value));
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00009697 File Offset: 0x00007897
		[CLSCompliant(false)]
		public static implicit operator JToken(ulong value)
		{
			return new JValue(value);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000969F File Offset: 0x0000789F
		public static implicit operator JToken(byte[] value)
		{
			return new JValue(value);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x000096A7 File Offset: 0x000078A7
		public static implicit operator JToken(Uri value)
		{
			return new JValue(value);
		}

		// Token: 0x0600024E RID: 590 RVA: 0x000096AF File Offset: 0x000078AF
		public static implicit operator JToken(TimeSpan value)
		{
			return new JValue(value);
		}

		// Token: 0x0600024F RID: 591 RVA: 0x000096B7 File Offset: 0x000078B7
		public static implicit operator JToken(TimeSpan? value)
		{
			return new JValue(value);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x000096C4 File Offset: 0x000078C4
		public static implicit operator JToken(Guid value)
		{
			return new JValue(value);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x000096CC File Offset: 0x000078CC
		public static implicit operator JToken(Guid? value)
		{
			return new JValue(value);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x000096D9 File Offset: 0x000078D9
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<JToken>)this).GetEnumerator();
		}

		// Token: 0x06000253 RID: 595 RVA: 0x000096E4 File Offset: 0x000078E4
		IEnumerator<JToken> IEnumerable<JToken>.GetEnumerator()
		{
			return this.Children().GetEnumerator();
		}

		// Token: 0x06000254 RID: 596
		internal abstract int GetDeepHashCode();

		// Token: 0x1700005F RID: 95
		IJEnumerable<JToken> IJEnumerable<JToken>.this[object key]
		{
			get
			{
				return this[key];
			}
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00009708 File Offset: 0x00007908
		public JsonReader CreateReader()
		{
			return new JTokenReader(this);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00009710 File Offset: 0x00007910
		internal static JToken FromObjectInternal(object o, JsonSerializer jsonSerializer)
		{
			ValidationUtils.ArgumentNotNull(o, "o");
			ValidationUtils.ArgumentNotNull(jsonSerializer, "jsonSerializer");
			JToken token;
			using (JTokenWriter jtokenWriter = new JTokenWriter())
			{
				jsonSerializer.Serialize(jtokenWriter, o);
				token = jtokenWriter.Token;
			}
			return token;
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00009768 File Offset: 0x00007968
		public static JToken FromObject(object o)
		{
			return JToken.FromObjectInternal(o, new JsonSerializer());
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00009775 File Offset: 0x00007975
		public static JToken FromObject(object o, JsonSerializer jsonSerializer)
		{
			return JToken.FromObjectInternal(o, jsonSerializer);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000977E File Offset: 0x0000797E
		public T ToObject<T>()
		{
			return (T)((object)this.ToObject(typeof(T)));
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00009795 File Offset: 0x00007995
		public object ToObject(Type objectType)
		{
			return this.ToObject(objectType, false);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x000097A0 File Offset: 0x000079A0
		private object ToObject(Type objectType, bool isNullable)
		{
			switch (ConvertUtils.GetTypeCode(objectType))
			{
			case TypeCode.Object:
				if (!isNullable && ReflectionUtils.IsNullableType(objectType))
				{
					return this.ToObject(Nullable.GetUnderlyingType(objectType), true);
				}
				break;
			case TypeCode.Boolean:
				if (isNullable)
				{
					return (bool?)this;
				}
				return (bool)this;
			case TypeCode.Char:
				if (isNullable)
				{
					return (char?)this;
				}
				return (char)this;
			case TypeCode.SByte:
				if (isNullable)
				{
					short? num = (short?)this;
					return (num != null) ? new sbyte?((sbyte)num.GetValueOrDefault()) : null;
				}
				return (sbyte)((short)this);
			case TypeCode.Byte:
				if (isNullable)
				{
					return (byte?)this;
				}
				return (byte)this;
			case TypeCode.Int16:
				if (isNullable)
				{
					return (short?)this;
				}
				return (short)this;
			case TypeCode.UInt16:
				if (isNullable)
				{
					return (ushort?)this;
				}
				return (ushort)this;
			case TypeCode.Int32:
				if (isNullable)
				{
					return (int?)this;
				}
				return (int)this;
			case TypeCode.UInt32:
				if (isNullable)
				{
					return (uint?)this;
				}
				return (uint)this;
			case TypeCode.Int64:
				if (isNullable)
				{
					return (long?)this;
				}
				return (long)this;
			case TypeCode.UInt64:
				if (isNullable)
				{
					return (ulong?)this;
				}
				return (ulong)this;
			case TypeCode.Single:
				if (isNullable)
				{
					return (float?)this;
				}
				return (float)this;
			case TypeCode.Double:
				if (isNullable)
				{
					return (double?)this;
				}
				return (double)this;
			case TypeCode.Decimal:
				if (isNullable)
				{
					return (decimal?)this;
				}
				return (decimal)this;
			case TypeCode.DateTime:
				if (isNullable)
				{
					return (DateTime?)this;
				}
				return (DateTime)this;
			case TypeCode.String:
				return (string)this;
			}
			if (objectType == typeof(DateTimeOffset))
			{
				if (isNullable)
				{
					return (DateTimeOffset?)this;
				}
				return (DateTimeOffset)this;
			}
			else if (objectType == typeof(Guid))
			{
				if (isNullable)
				{
					return (Guid?)this;
				}
				return (Guid)this;
			}
			else
			{
				if (objectType == typeof(Uri))
				{
					return (Uri)this;
				}
				if (!(objectType == typeof(TimeSpan)))
				{
					return this.ToObject(objectType, new JsonSerializer());
				}
				if (isNullable)
				{
					return (TimeSpan?)this;
				}
				return (TimeSpan)this;
			}
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00009A7C File Offset: 0x00007C7C
		public T ToObject<T>(JsonSerializer jsonSerializer)
		{
			return (T)((object)this.ToObject(typeof(T), jsonSerializer));
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00009A94 File Offset: 0x00007C94
		public object ToObject(Type objectType, JsonSerializer jsonSerializer)
		{
			ValidationUtils.ArgumentNotNull(jsonSerializer, "jsonSerializer");
			object result;
			using (JTokenReader jtokenReader = new JTokenReader(this))
			{
				result = jsonSerializer.Deserialize(jtokenReader, objectType);
			}
			return result;
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00009ADC File Offset: 0x00007CDC
		public static JToken ReadFrom(JsonReader reader)
		{
			ValidationUtils.ArgumentNotNull(reader, "reader");
			if (reader.TokenType == JsonToken.None && !reader.Read())
			{
				throw JsonReaderException.Create(reader, "Error reading JToken from JsonReader.");
			}
			if (reader.TokenType == JsonToken.StartObject)
			{
				return JObject.Load(reader);
			}
			if (reader.TokenType == JsonToken.StartArray)
			{
				return JArray.Load(reader);
			}
			if (reader.TokenType == JsonToken.PropertyName)
			{
				return JProperty.Load(reader);
			}
			if (reader.TokenType == JsonToken.StartConstructor)
			{
				return JConstructor.Load(reader);
			}
			if (!JsonReader.IsStartToken(reader.TokenType))
			{
				return new JValue(reader.Value);
			}
			throw JsonReaderException.Create(reader, "Error reading JToken from JsonReader. Unexpected token: {0}".FormatWith(CultureInfo.InvariantCulture, reader.TokenType));
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00009B8C File Offset: 0x00007D8C
		public static JToken Parse(string json)
		{
			JsonReader jsonReader = new JsonTextReader(new StringReader(json));
			JToken result = JToken.Load(jsonReader);
			if (jsonReader.Read() && jsonReader.TokenType != JsonToken.Comment)
			{
				throw JsonReaderException.Create(jsonReader, "Additional text found in JSON string after parsing content.");
			}
			return result;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00009BCA File Offset: 0x00007DCA
		public static JToken Load(JsonReader reader)
		{
			return JToken.ReadFrom(reader);
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00009BD2 File Offset: 0x00007DD2
		internal void SetLineInfo(IJsonLineInfo lineInfo)
		{
			if (lineInfo == null || !lineInfo.HasLineInfo())
			{
				return;
			}
			this.SetLineInfo(lineInfo.LineNumber, lineInfo.LinePosition);
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00009BF2 File Offset: 0x00007DF2
		internal void SetLineInfo(int lineNumber, int linePosition)
		{
			this._lineNumber = new int?(lineNumber);
			this._linePosition = new int?(linePosition);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00009C0C File Offset: 0x00007E0C
		bool IJsonLineInfo.HasLineInfo()
		{
			return this._lineNumber != null && this._linePosition != null;
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000265 RID: 613 RVA: 0x00009C28 File Offset: 0x00007E28
		int IJsonLineInfo.LineNumber
		{
			get
			{
				int? lineNumber = this._lineNumber;
				if (lineNumber == null)
				{
					return 0;
				}
				return lineNumber.GetValueOrDefault();
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000266 RID: 614 RVA: 0x00009C50 File Offset: 0x00007E50
		int IJsonLineInfo.LinePosition
		{
			get
			{
				int? linePosition = this._linePosition;
				if (linePosition == null)
				{
					return 0;
				}
				return linePosition.GetValueOrDefault();
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00009C76 File Offset: 0x00007E76
		public JToken SelectToken(string path)
		{
			return this.SelectToken(path, false);
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00009C80 File Offset: 0x00007E80
		public JToken SelectToken(string path, bool errorWhenNoMatch)
		{
			JPath jpath = new JPath(path);
			return jpath.Evaluate(this, errorWhenNoMatch);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00009C9C File Offset: 0x00007E9C
		protected virtual DynamicMetaObject GetMetaObject(Expression parameter)
		{
			return new DynamicProxyMetaObject<JToken>(parameter, this, new DynamicProxy<JToken>(), true);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00009CAB File Offset: 0x00007EAB
		DynamicMetaObject IDynamicMetaObjectProvider.GetMetaObject(Expression parameter)
		{
			return this.GetMetaObject(parameter);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00009CB4 File Offset: 0x00007EB4
		object ICloneable.Clone()
		{
			return this.DeepClone();
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00009CBC File Offset: 0x00007EBC
		public JToken DeepClone()
		{
			return this.CloneToken();
		}

		// Token: 0x040000CC RID: 204
		private JContainer _parent;

		// Token: 0x040000CD RID: 205
		private JToken _previous;

		// Token: 0x040000CE RID: 206
		private JToken _next;

		// Token: 0x040000CF RID: 207
		private static JTokenEqualityComparer _equalityComparer;

		// Token: 0x040000D0 RID: 208
		private int? _lineNumber;

		// Token: 0x040000D1 RID: 209
		private int? _linePosition;

		// Token: 0x040000D2 RID: 210
		private static readonly JTokenType[] BooleanTypes = new JTokenType[]
		{
			JTokenType.Integer,
			JTokenType.Float,
			JTokenType.String,
			JTokenType.Comment,
			JTokenType.Raw,
			JTokenType.Boolean
		};

		// Token: 0x040000D3 RID: 211
		private static readonly JTokenType[] NumberTypes = new JTokenType[]
		{
			JTokenType.Integer,
			JTokenType.Float,
			JTokenType.String,
			JTokenType.Comment,
			JTokenType.Raw,
			JTokenType.Boolean
		};

		// Token: 0x040000D4 RID: 212
		private static readonly JTokenType[] StringTypes = new JTokenType[]
		{
			JTokenType.Date,
			JTokenType.Integer,
			JTokenType.Float,
			JTokenType.String,
			JTokenType.Comment,
			JTokenType.Raw,
			JTokenType.Boolean,
			JTokenType.Bytes,
			JTokenType.Guid,
			JTokenType.TimeSpan,
			JTokenType.Uri
		};

		// Token: 0x040000D5 RID: 213
		private static readonly JTokenType[] GuidTypes = new JTokenType[]
		{
			JTokenType.String,
			JTokenType.Comment,
			JTokenType.Raw,
			JTokenType.Guid
		};

		// Token: 0x040000D6 RID: 214
		private static readonly JTokenType[] TimeSpanTypes = new JTokenType[]
		{
			JTokenType.String,
			JTokenType.Comment,
			JTokenType.Raw,
			JTokenType.TimeSpan
		};

		// Token: 0x040000D7 RID: 215
		private static readonly JTokenType[] UriTypes = new JTokenType[]
		{
			JTokenType.String,
			JTokenType.Comment,
			JTokenType.Raw,
			JTokenType.Uri
		};

		// Token: 0x040000D8 RID: 216
		private static readonly JTokenType[] CharTypes = new JTokenType[]
		{
			JTokenType.Integer,
			JTokenType.Float,
			JTokenType.String,
			JTokenType.Comment,
			JTokenType.Raw
		};

		// Token: 0x040000D9 RID: 217
		private static readonly JTokenType[] DateTimeTypes = new JTokenType[]
		{
			JTokenType.Date,
			JTokenType.String,
			JTokenType.Comment,
			JTokenType.Raw
		};

		// Token: 0x040000DA RID: 218
		private static readonly JTokenType[] BytesTypes = new JTokenType[]
		{
			JTokenType.Bytes,
			JTokenType.String,
			JTokenType.Comment,
			JTokenType.Raw
		};
	}
}
