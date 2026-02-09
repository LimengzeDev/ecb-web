using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x02000017 RID: 23
	public abstract class JToken : IJEnumerable<JToken>, IEnumerable<JToken>, IEnumerable, IJsonLineInfo
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000EF RID: 239 RVA: 0x0000586C File Offset: 0x00003A6C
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

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00005888 File Offset: 0x00003A88
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x00005890 File Offset: 0x00003A90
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

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x0000589C File Offset: 0x00003A9C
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

		// Token: 0x060000F3 RID: 243
		internal abstract JToken CloneToken();

		// Token: 0x060000F4 RID: 244
		internal abstract bool DeepEquals(JToken node);

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000F5 RID: 245
		public abstract JTokenType Type { get; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000F6 RID: 246
		public abstract bool HasValues { get; }

		// Token: 0x060000F7 RID: 247 RVA: 0x000058CC File Offset: 0x00003ACC
		public static bool DeepEquals(JToken t1, JToken t2)
		{
			return t1 == t2 || (t1 != null && t2 != null && t1.DeepEquals(t2));
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x000058EC File Offset: 0x00003AEC
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x00005918 File Offset: 0x00003B18
		public JToken Next
		{
			get
			{
				if (this._parent != null && this._next != this._parent.First)
				{
					return this._next;
				}
				return null;
			}
			internal set
			{
				this._next = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000FA RID: 250 RVA: 0x00005924 File Offset: 0x00003B24
		public JToken Previous
		{
			get
			{
				if (this._parent == null)
				{
					return null;
				}
				JToken next = this._parent.Content._next;
				JToken result = null;
				while (next != this)
				{
					result = next;
					next = next.Next;
				}
				return result;
			}
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00005968 File Offset: 0x00003B68
		internal JToken()
		{
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00005970 File Offset: 0x00003B70
		public void AddAfterSelf(object content)
		{
			if (this._parent == null)
			{
				throw new InvalidOperationException("The parent is missing.");
			}
			this._parent.AddInternal(this.Next == null, this, content);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x000059A0 File Offset: 0x00003BA0
		public void AddBeforeSelf(object content)
		{
			if (this._parent == null)
			{
				throw new InvalidOperationException("The parent is missing.");
			}
			JToken jtoken = this.Previous;
			if (jtoken == null)
			{
				jtoken = this._parent.Last;
			}
			this._parent.AddInternal(false, jtoken, content);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x000059F0 File Offset: 0x00003BF0
		public IEnumerable<JToken> Ancestors()
		{
			for (JToken parent = this.Parent; parent != null; parent = parent.Parent)
			{
				yield return parent;
			}
			yield break;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00005A14 File Offset: 0x00003C14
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

		// Token: 0x06000100 RID: 256 RVA: 0x00005A38 File Offset: 0x00003C38
		public IEnumerable<JToken> BeforeSelf()
		{
			for (JToken o = this.Parent.First; o != this; o = o.Next)
			{
				yield return o;
			}
			yield break;
		}

		// Token: 0x1700001C RID: 28
		public virtual JToken this[object key]
		{
			get
			{
				throw new InvalidOperationException("Cannot access child value on {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					base.GetType()
				}));
			}
			set
			{
				throw new InvalidOperationException("Cannot set child value on {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					base.GetType()
				}));
			}
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00005AD4 File Offset: 0x00003CD4
		public virtual T Value<T>(object key)
		{
			JToken token = this[key];
			return token.Convert<JToken, T>();
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00005AF4 File Offset: 0x00003CF4
		public virtual JToken First
		{
			get
			{
				throw new InvalidOperationException("Cannot access child value on {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					base.GetType()
				}));
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00005B30 File Offset: 0x00003D30
		public virtual JToken Last
		{
			get
			{
				throw new InvalidOperationException("Cannot access child value on {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					base.GetType()
				}));
			}
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00005B6C File Offset: 0x00003D6C
		public virtual JEnumerable<JToken> Children()
		{
			throw new InvalidOperationException("Cannot access child value on {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				base.GetType()
			}));
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00005BA8 File Offset: 0x00003DA8
		public JEnumerable<T> Children<T>() where T : JToken
		{
			return new JEnumerable<T>(this.Children().OfType<T>());
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00005BC0 File Offset: 0x00003DC0
		public virtual IEnumerable<T> Values<T>()
		{
			throw new InvalidOperationException("Cannot access child value on {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				base.GetType()
			}));
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00005BFC File Offset: 0x00003DFC
		public void Remove()
		{
			if (this._parent == null)
			{
				throw new InvalidOperationException("The parent is missing.");
			}
			this._parent.RemoveItem(this);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00005C24 File Offset: 0x00003E24
		public void Replace(JToken value)
		{
			if (this._parent == null)
			{
				throw new InvalidOperationException("The parent is missing.");
			}
			this._parent.ReplaceItem(this, value);
		}

		// Token: 0x0600010B RID: 267
		public abstract void WriteTo(JsonWriter writer, params JsonConverter[] converters);

		// Token: 0x0600010C RID: 268 RVA: 0x00005C4C File Offset: 0x00003E4C
		public override string ToString()
		{
			return this.ToString(Formatting.Indented, new JsonConverter[0]);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00005C5C File Offset: 0x00003E5C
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

		// Token: 0x0600010E RID: 270 RVA: 0x00005CB4 File Offset: 0x00003EB4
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

		// Token: 0x0600010F RID: 271 RVA: 0x00005CF8 File Offset: 0x00003EF8
		private static bool IsNullable(JToken o)
		{
			return o.Type == JTokenType.Undefined || o.Type == JTokenType.Null;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00005D14 File Offset: 0x00003F14
		private static bool ValidateFloat(JToken o, bool nullable)
		{
			return o.Type == JTokenType.Float || o.Type == JTokenType.Integer || (nullable && JToken.IsNullable(o));
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00005D40 File Offset: 0x00003F40
		private static bool ValidateInteger(JToken o, bool nullable)
		{
			return o.Type == JTokenType.Integer || (nullable && JToken.IsNullable(o));
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00005D60 File Offset: 0x00003F60
		private static bool ValidateDate(JToken o, bool nullable)
		{
			return o.Type == JTokenType.Date || (nullable && JToken.IsNullable(o));
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00005D80 File Offset: 0x00003F80
		private static bool ValidateBoolean(JToken o, bool nullable)
		{
			return o.Type == JTokenType.Boolean || (nullable && JToken.IsNullable(o));
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00005DA0 File Offset: 0x00003FA0
		private static bool ValidateString(JToken o)
		{
			return o.Type == JTokenType.String || o.Type == JTokenType.Comment || o.Type == JTokenType.Raw || JToken.IsNullable(o);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00005DD0 File Offset: 0x00003FD0
		private static bool ValidateBytes(JToken o)
		{
			return o.Type == JTokenType.Bytes || JToken.IsNullable(o);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00005DE8 File Offset: 0x00003FE8
		private static string GetType(JToken t)
		{
			if (t == null)
			{
				return "{null}";
			}
			return t.Type.ToString();
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00005E08 File Offset: 0x00004008
		public static explicit operator bool(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateBoolean(jvalue, false))
			{
				throw new ArgumentException("Can not convert {0} to Boolean.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					JToken.GetType(jvalue)
				}));
			}
			return (bool)jvalue.Value;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00005E68 File Offset: 0x00004068
		public static explicit operator bool?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateBoolean(jvalue, true))
			{
				throw new ArgumentException("Can not convert {0} to Boolean.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					JToken.GetType(jvalue)
				}));
			}
			return (bool?)jvalue.Value;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00005ED8 File Offset: 0x000040D8
		public static explicit operator long(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateInteger(jvalue, false))
			{
				throw new ArgumentException("Can not convert {0} to Int64.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					JToken.GetType(jvalue)
				}));
			}
			return (long)jvalue.Value;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00005F38 File Offset: 0x00004138
		public static explicit operator DateTime?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateDate(jvalue, true))
			{
				throw new ArgumentException("Can not convert {0} to DateTime.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					JToken.GetType(jvalue)
				}));
			}
			return (DateTime?)jvalue.Value;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00005FA8 File Offset: 0x000041A8
		public static explicit operator decimal?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateFloat(jvalue, true))
			{
				throw new ArgumentException("Can not convert {0} to Decimal.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					JToken.GetType(jvalue)
				}));
			}
			if (jvalue.Value == null)
			{
				return null;
			}
			return new decimal?(Convert.ToDecimal(jvalue.Value, CultureInfo.InvariantCulture));
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00006038 File Offset: 0x00004238
		public static explicit operator double?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateFloat(jvalue, true))
			{
				throw new ArgumentException("Can not convert {0} to Double.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					JToken.GetType(jvalue)
				}));
			}
			return (double?)jvalue.Value;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x000060A8 File Offset: 0x000042A8
		public static explicit operator int(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateInteger(jvalue, false))
			{
				throw new ArgumentException("Can not convert {0} to Int32.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					JToken.GetType(jvalue)
				}));
			}
			return Convert.ToInt32(jvalue.Value, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0000610C File Offset: 0x0000430C
		public static explicit operator int?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateInteger(jvalue, true))
			{
				throw new ArgumentException("Can not convert {0} to Int32.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					JToken.GetType(jvalue)
				}));
			}
			if (jvalue.Value == null)
			{
				return null;
			}
			return new int?(Convert.ToInt32(jvalue.Value, CultureInfo.InvariantCulture));
		}

		// Token: 0x0600011F RID: 287 RVA: 0x0000619C File Offset: 0x0000439C
		public static explicit operator DateTime(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateDate(jvalue, false))
			{
				throw new ArgumentException("Can not convert {0} to DateTime.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					JToken.GetType(jvalue)
				}));
			}
			return (DateTime)jvalue.Value;
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000061FC File Offset: 0x000043FC
		public static explicit operator long?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateInteger(jvalue, true))
			{
				throw new ArgumentException("Can not convert {0} to Int64.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					JToken.GetType(jvalue)
				}));
			}
			return (long?)jvalue.Value;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000626C File Offset: 0x0000446C
		public static explicit operator float?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateFloat(jvalue, true))
			{
				throw new ArgumentException("Can not convert {0} to Single.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					JToken.GetType(jvalue)
				}));
			}
			if (jvalue.Value == null)
			{
				return null;
			}
			return new float?(Convert.ToSingle(jvalue.Value, CultureInfo.InvariantCulture));
		}

		// Token: 0x06000122 RID: 290 RVA: 0x000062FC File Offset: 0x000044FC
		public static explicit operator decimal(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateFloat(jvalue, false))
			{
				throw new ArgumentException("Can not convert {0} to Decimal.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					JToken.GetType(jvalue)
				}));
			}
			return Convert.ToDecimal(jvalue.Value, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00006360 File Offset: 0x00004560
		public static explicit operator uint?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateInteger(jvalue, true))
			{
				throw new ArgumentException("Can not convert {0} to UInt32.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					JToken.GetType(jvalue)
				}));
			}
			return (uint?)jvalue.Value;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000063D0 File Offset: 0x000045D0
		public static explicit operator ulong?(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateInteger(jvalue, true))
			{
				throw new ArgumentException("Can not convert {0} to UInt64.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					JToken.GetType(jvalue)
				}));
			}
			return (ulong?)jvalue.Value;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00006440 File Offset: 0x00004640
		public static explicit operator double(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateFloat(jvalue, false))
			{
				throw new ArgumentException("Can not convert {0} to Double.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					JToken.GetType(jvalue)
				}));
			}
			return (double)jvalue.Value;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x000064A0 File Offset: 0x000046A0
		public static explicit operator float(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateFloat(jvalue, false))
			{
				throw new ArgumentException("Can not convert {0} to Single.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					JToken.GetType(jvalue)
				}));
			}
			return Convert.ToSingle(jvalue.Value, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00006504 File Offset: 0x00004704
		public static explicit operator string(JToken value)
		{
			if (value == null)
			{
				return null;
			}
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateString(jvalue))
			{
				throw new ArgumentException("Can not convert {0} to String.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					JToken.GetType(jvalue)
				}));
			}
			return (string)jvalue.Value;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0000656C File Offset: 0x0000476C
		public static explicit operator uint(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateInteger(jvalue, false))
			{
				throw new ArgumentException("Can not convert {0} to UInt32.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					JToken.GetType(jvalue)
				}));
			}
			return Convert.ToUInt32(jvalue.Value, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x000065D0 File Offset: 0x000047D0
		public static explicit operator ulong(JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateInteger(jvalue, false))
			{
				throw new ArgumentException("Can not convert {0} to UInt64.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					JToken.GetType(jvalue)
				}));
			}
			return Convert.ToUInt64(jvalue.Value, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00006634 File Offset: 0x00004834
		public static explicit operator byte[](JToken value)
		{
			JValue jvalue = JToken.EnsureValue(value);
			if (jvalue == null || !JToken.ValidateBytes(jvalue))
			{
				throw new ArgumentException("Can not convert {0} to byte array.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					JToken.GetType(jvalue)
				}));
			}
			return (byte[])jvalue.Value;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00006694 File Offset: 0x00004894
		public static implicit operator JToken(bool value)
		{
			return new JValue(value);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000669C File Offset: 0x0000489C
		public static implicit operator JToken(bool? value)
		{
			return new JValue(value);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x000066AC File Offset: 0x000048AC
		public static implicit operator JToken(long value)
		{
			return new JValue(value);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x000066B4 File Offset: 0x000048B4
		public static implicit operator JToken(DateTime? value)
		{
			return new JValue(value);
		}

		// Token: 0x0600012F RID: 303 RVA: 0x000066C4 File Offset: 0x000048C4
		public static implicit operator JToken(decimal? value)
		{
			return new JValue(value);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x000066D4 File Offset: 0x000048D4
		public static implicit operator JToken(double? value)
		{
			return new JValue(value);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x000066E4 File Offset: 0x000048E4
		public static implicit operator JToken(ushort value)
		{
			return new JValue((long)((ulong)value));
		}

		// Token: 0x06000132 RID: 306 RVA: 0x000066F0 File Offset: 0x000048F0
		public static implicit operator JToken(int value)
		{
			return new JValue((long)value);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x000066FC File Offset: 0x000048FC
		public static implicit operator JToken(int? value)
		{
			return new JValue(value);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0000670C File Offset: 0x0000490C
		public static implicit operator JToken(DateTime value)
		{
			return new JValue(value);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00006714 File Offset: 0x00004914
		public static implicit operator JToken(long? value)
		{
			return new JValue(value);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00006724 File Offset: 0x00004924
		public static implicit operator JToken(float? value)
		{
			return new JValue(value);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00006734 File Offset: 0x00004934
		public static implicit operator JToken(decimal value)
		{
			return new JValue(value);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00006744 File Offset: 0x00004944
		public static implicit operator JToken(ushort? value)
		{
			return new JValue(value);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00006754 File Offset: 0x00004954
		public static implicit operator JToken(uint? value)
		{
			return new JValue(value);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00006764 File Offset: 0x00004964
		public static implicit operator JToken(ulong? value)
		{
			return new JValue(value);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00006774 File Offset: 0x00004974
		public static implicit operator JToken(double value)
		{
			return new JValue(value);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000677C File Offset: 0x0000497C
		public static implicit operator JToken(float value)
		{
			return new JValue((double)value);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00006788 File Offset: 0x00004988
		public static implicit operator JToken(string value)
		{
			return new JValue(value);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00006790 File Offset: 0x00004990
		public static implicit operator JToken(uint value)
		{
			return new JValue((long)((ulong)value));
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000679C File Offset: 0x0000499C
		public static implicit operator JToken(ulong value)
		{
			return new JValue(value);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x000067A4 File Offset: 0x000049A4
		public static implicit operator JToken(byte[] value)
		{
			return new JValue(value);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000067AC File Offset: 0x000049AC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<JToken>)this).GetEnumerator();
		}

		// Token: 0x06000142 RID: 322 RVA: 0x000067B4 File Offset: 0x000049B4
		IEnumerator<JToken> IEnumerable<JToken>.GetEnumerator()
		{
			return this.Children().GetEnumerator();
		}

		// Token: 0x06000143 RID: 323
		internal abstract int GetDeepHashCode();

		// Token: 0x1700001F RID: 31
		IJEnumerable<JToken> IJEnumerable<JToken>.this[object key]
		{
			get
			{
				return this[key];
			}
		}

		// Token: 0x06000145 RID: 325 RVA: 0x000067E0 File Offset: 0x000049E0
		public JsonReader CreateReader()
		{
			return new JTokenReader(this);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x000067E8 File Offset: 0x000049E8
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

		// Token: 0x06000147 RID: 327 RVA: 0x00006844 File Offset: 0x00004A44
		public static JToken FromObject(object o)
		{
			return JToken.FromObjectInternal(o, new JsonSerializer());
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00006854 File Offset: 0x00004A54
		public static JToken FromObject(object o, JsonSerializer jsonSerializer)
		{
			return JToken.FromObjectInternal(o, jsonSerializer);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00006860 File Offset: 0x00004A60
		public static JToken ReadFrom(JsonReader reader)
		{
			ValidationUtils.ArgumentNotNull(reader, "reader");
			if (reader.TokenType == JsonToken.None && !reader.Read())
			{
				throw new Exception("Error reading JToken from JsonReader.");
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
			throw new Exception("Error reading JToken from JsonReader. Unexpected token: {0}".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				reader.TokenType
			}));
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00006934 File Offset: 0x00004B34
		internal void SetLineInfo(IJsonLineInfo lineInfo)
		{
			if (lineInfo == null || !lineInfo.HasLineInfo())
			{
				return;
			}
			this.SetLineInfo(lineInfo.LineNumber, lineInfo.LinePosition);
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000696C File Offset: 0x00004B6C
		internal void SetLineInfo(int lineNumber, int linePosition)
		{
			this._lineNumber = new int?(lineNumber);
			this._linePosition = new int?(linePosition);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00006988 File Offset: 0x00004B88
		bool IJsonLineInfo.HasLineInfo()
		{
			return this._lineNumber != null && this._linePosition != null;
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600014D RID: 333 RVA: 0x000069A8 File Offset: 0x00004BA8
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

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600014E RID: 334 RVA: 0x000069D8 File Offset: 0x00004BD8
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

		// Token: 0x0600014F RID: 335 RVA: 0x00006A08 File Offset: 0x00004C08
		public JToken SelectToken(string path)
		{
			return this.SelectToken(path, false);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00006A14 File Offset: 0x00004C14
		public JToken SelectToken(string path, bool errorWhenNoMatch)
		{
			JPath jpath = new JPath(path);
			return jpath.Evaluate(this, errorWhenNoMatch);
		}

		// Token: 0x04000042 RID: 66
		private JContainer _parent;

		// Token: 0x04000043 RID: 67
		internal JToken _next;

		// Token: 0x04000044 RID: 68
		private static JTokenEqualityComparer _equalityComparer;

		// Token: 0x04000045 RID: 69
		private int? _lineNumber;

		// Token: 0x04000046 RID: 70
		private int? _linePosition;
	}
}
