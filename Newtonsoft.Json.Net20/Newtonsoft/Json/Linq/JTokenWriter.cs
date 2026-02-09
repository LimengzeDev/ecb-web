using System;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x02000007 RID: 7
	public class JTokenWriter : JsonWriter
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600007C RID: 124 RVA: 0x0000404C File Offset: 0x0000224C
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

		// Token: 0x0600007D RID: 125 RVA: 0x00004068 File Offset: 0x00002268
		public JTokenWriter(JContainer container)
		{
			ValidationUtils.ArgumentNotNull(container, "container");
			this._token = container;
			this._parent = container;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000408C File Offset: 0x0000228C
		public JTokenWriter()
		{
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00004094 File Offset: 0x00002294
		public override void Flush()
		{
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00004098 File Offset: 0x00002298
		public override void Close()
		{
			base.Close();
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000040A0 File Offset: 0x000022A0
		public override void WriteStartObject()
		{
			base.WriteStartObject();
			this.AddParent(new JObject());
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000040B4 File Offset: 0x000022B4
		private void AddParent(JContainer container)
		{
			if (this._parent == null)
			{
				this._token = container;
			}
			else
			{
				this._parent.Add(container);
			}
			this._parent = container;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000040E0 File Offset: 0x000022E0
		private void RemoveParent()
		{
			this._parent = this._parent.Parent;
			if (this._parent != null && this._parent.Type == JTokenType.Property)
			{
				this._parent = this._parent.Parent;
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00004120 File Offset: 0x00002320
		public override void WriteStartArray()
		{
			base.WriteStartArray();
			this.AddParent(new JArray());
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00004134 File Offset: 0x00002334
		public override void WriteStartConstructor(string name)
		{
			base.WriteStartConstructor(name);
			this.AddParent(new JConstructor(name));
		}

		// Token: 0x06000086 RID: 134 RVA: 0x0000414C File Offset: 0x0000234C
		protected override void WriteEnd(JsonToken token)
		{
			this.RemoveParent();
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00004154 File Offset: 0x00002354
		public override void WritePropertyName(string name)
		{
			base.WritePropertyName(name);
			this.AddParent(new JProperty(name));
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000416C File Offset: 0x0000236C
		private void AddValue(object value, JsonToken token)
		{
			this.AddValue(new JValue(value), token);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000417C File Offset: 0x0000237C
		private void AddValue(JValue value, JsonToken token)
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

		// Token: 0x0600008A RID: 138 RVA: 0x000041D0 File Offset: 0x000023D0
		public override void WriteNull()
		{
			base.WriteNull();
			this.AddValue(null, JsonToken.Null);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000041E4 File Offset: 0x000023E4
		public override void WriteUndefined()
		{
			base.WriteUndefined();
			this.AddValue(null, JsonToken.Undefined);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000041F8 File Offset: 0x000023F8
		public override void WriteRaw(string json)
		{
			base.WriteRaw(json);
			this.AddValue(new JRaw(json), JsonToken.Raw);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00004210 File Offset: 0x00002410
		public override void WriteComment(string text)
		{
			base.WriteComment(text);
			this.AddValue(JValue.CreateComment(text), JsonToken.Comment);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00004228 File Offset: 0x00002428
		public override void WriteValue(string value)
		{
			base.WriteValue(value);
			this.AddValue(value ?? string.Empty, JsonToken.String);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00004248 File Offset: 0x00002448
		public override void WriteValue(int value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00004260 File Offset: 0x00002460
		public override void WriteValue(uint value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00004278 File Offset: 0x00002478
		public override void WriteValue(long value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00004290 File Offset: 0x00002490
		public override void WriteValue(ulong value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x000042A8 File Offset: 0x000024A8
		public override void WriteValue(float value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Float);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000042C0 File Offset: 0x000024C0
		public override void WriteValue(double value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Float);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000042D8 File Offset: 0x000024D8
		public override void WriteValue(bool value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Boolean);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000042F0 File Offset: 0x000024F0
		public override void WriteValue(short value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00004308 File Offset: 0x00002508
		public override void WriteValue(ushort value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00004320 File Offset: 0x00002520
		public override void WriteValue(char value)
		{
			base.WriteValue(value);
			this.AddValue(value.ToString(), JsonToken.String);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00004338 File Offset: 0x00002538
		public override void WriteValue(byte value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00004350 File Offset: 0x00002550
		public override void WriteValue(sbyte value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00004368 File Offset: 0x00002568
		public override void WriteValue(decimal value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Float);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004380 File Offset: 0x00002580
		public override void WriteValue(DateTime value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Date);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004398 File Offset: 0x00002598
		public override void WriteValue(byte[] value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Bytes);
		}

		// Token: 0x04000033 RID: 51
		private JContainer _token;

		// Token: 0x04000034 RID: 52
		private JContainer _parent;

		// Token: 0x04000035 RID: 53
		private JValue _value;
	}
}
