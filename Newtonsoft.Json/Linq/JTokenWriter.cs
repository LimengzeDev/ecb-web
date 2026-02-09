using System;
using System.Globalization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x0200007D RID: 125
	public class JTokenWriter : JsonWriter
	{
		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x000158FC File Offset: 0x00013AFC
		public JToken Token
		{
			get
			{
				if (this._token != null)
				{
					return this._token;
				}
				return this._value;
			}
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x00015913 File Offset: 0x00013B13
		public JTokenWriter(JContainer container)
		{
			ValidationUtils.ArgumentNotNull(container, "container");
			this._token = container;
			this._parent = container;
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x00015934 File Offset: 0x00013B34
		public JTokenWriter()
		{
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x0001593C File Offset: 0x00013B3C
		public override void Flush()
		{
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x0001593E File Offset: 0x00013B3E
		public override void Close()
		{
			base.Close();
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00015946 File Offset: 0x00013B46
		public override void WriteStartObject()
		{
			base.WriteStartObject();
			this.AddParent(new JObject());
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00015959 File Offset: 0x00013B59
		private void AddParent(JContainer container)
		{
			if (this._parent == null)
			{
				this._token = container;
			}
			else
			{
				this._parent.AddAndSkipParentCheck(container);
			}
			this._parent = container;
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x0001597F File Offset: 0x00013B7F
		private void RemoveParent()
		{
			this._parent = this._parent.Parent;
			if (this._parent != null && this._parent.Type == JTokenType.Property)
			{
				this._parent = this._parent.Parent;
			}
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x000159B9 File Offset: 0x00013BB9
		public override void WriteStartArray()
		{
			base.WriteStartArray();
			this.AddParent(new JArray());
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x000159CC File Offset: 0x00013BCC
		public override void WriteStartConstructor(string name)
		{
			base.WriteStartConstructor(name);
			this.AddParent(new JConstructor(name));
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x000159E1 File Offset: 0x00013BE1
		protected override void WriteEnd(JsonToken token)
		{
			this.RemoveParent();
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x000159E9 File Offset: 0x00013BE9
		public override void WritePropertyName(string name)
		{
			base.WritePropertyName(name);
			this.AddParent(new JProperty(name));
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x000159FE File Offset: 0x00013BFE
		private void AddValue(object value, JsonToken token)
		{
			this.AddValue(new JValue(value), token);
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x00015A0D File Offset: 0x00013C0D
		internal void AddValue(JValue value, JsonToken token)
		{
			if (this._parent != null)
			{
				this._parent.Add(value);
				if (this._parent.Type == JTokenType.Property)
				{
					this._parent = this._parent.Parent;
					return;
				}
			}
			else
			{
				this._value = value;
			}
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00015A4A File Offset: 0x00013C4A
		public override void WriteNull()
		{
			base.WriteNull();
			this.AddValue(null, JsonToken.Null);
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00015A5B File Offset: 0x00013C5B
		public override void WriteUndefined()
		{
			base.WriteUndefined();
			this.AddValue(null, JsonToken.Undefined);
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00015A6C File Offset: 0x00013C6C
		public override void WriteRaw(string json)
		{
			base.WriteRaw(json);
			this.AddValue(new JRaw(json), JsonToken.Raw);
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00015A82 File Offset: 0x00013C82
		public override void WriteComment(string text)
		{
			base.WriteComment(text);
			this.AddValue(JValue.CreateComment(text), JsonToken.Comment);
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x00015A98 File Offset: 0x00013C98
		public override void WriteValue(string value)
		{
			base.WriteValue(value);
			this.AddValue(value ?? string.Empty, JsonToken.String);
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00015AB3 File Offset: 0x00013CB3
		public override void WriteValue(int value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x00015AC9 File Offset: 0x00013CC9
		[CLSCompliant(false)]
		public override void WriteValue(uint value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00015ADF File Offset: 0x00013CDF
		public override void WriteValue(long value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00015AF5 File Offset: 0x00013CF5
		[CLSCompliant(false)]
		public override void WriteValue(ulong value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x00015B0B File Offset: 0x00013D0B
		public override void WriteValue(float value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Float);
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00015B21 File Offset: 0x00013D21
		public override void WriteValue(double value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Float);
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x00015B37 File Offset: 0x00013D37
		public override void WriteValue(bool value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Boolean);
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x00015B4E File Offset: 0x00013D4E
		public override void WriteValue(short value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x00015B64 File Offset: 0x00013D64
		[CLSCompliant(false)]
		public override void WriteValue(ushort value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x00015B7C File Offset: 0x00013D7C
		public override void WriteValue(char value)
		{
			base.WriteValue(value);
			string value2 = value.ToString(CultureInfo.InvariantCulture);
			this.AddValue(value2, JsonToken.String);
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00015BA8 File Offset: 0x00013DA8
		public override void WriteValue(byte value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x00015BBE File Offset: 0x00013DBE
		[CLSCompliant(false)]
		public override void WriteValue(sbyte value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x00015BD4 File Offset: 0x00013DD4
		public override void WriteValue(decimal value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Float);
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x00015BEA File Offset: 0x00013DEA
		public override void WriteValue(DateTime value)
		{
			base.WriteValue(value);
			value = JsonConvert.EnsureDateTime(value, base.DateTimeZoneHandling);
			this.AddValue(value, JsonToken.Date);
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x00015C0F File Offset: 0x00013E0F
		public override void WriteValue(DateTimeOffset value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Date);
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x00015C26 File Offset: 0x00013E26
		public override void WriteValue(byte[] value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Bytes);
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x00015C38 File Offset: 0x00013E38
		public override void WriteValue(TimeSpan value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.String);
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x00015C4F File Offset: 0x00013E4F
		public override void WriteValue(Guid value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.String);
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00015C66 File Offset: 0x00013E66
		public override void WriteValue(Uri value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.String);
		}

		// Token: 0x040001B0 RID: 432
		private JContainer _token;

		// Token: 0x040001B1 RID: 433
		private JContainer _parent;

		// Token: 0x040001B2 RID: 434
		private JValue _value;
	}
}
