using System;
using System.IO;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json
{
	// Token: 0x02000030 RID: 48
	public class JsonTextWriter : JsonWriter
	{
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000230 RID: 560 RVA: 0x0000B230 File Offset: 0x00009430
		private Base64Encoder Base64Encoder
		{
			get
			{
				if (this._base64Encoder == null)
				{
					this._base64Encoder = new Base64Encoder(this._writer);
				}
				return this._base64Encoder;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000231 RID: 561 RVA: 0x0000B254 File Offset: 0x00009454
		// (set) Token: 0x06000232 RID: 562 RVA: 0x0000B25C File Offset: 0x0000945C
		public int Indentation
		{
			get
			{
				return this._indentation;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException("Indentation value must be greater than 0.");
				}
				this._indentation = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000233 RID: 563 RVA: 0x0000B278 File Offset: 0x00009478
		// (set) Token: 0x06000234 RID: 564 RVA: 0x0000B280 File Offset: 0x00009480
		public char QuoteChar
		{
			get
			{
				return this._quoteChar;
			}
			set
			{
				if (value != '"' && value != '\'')
				{
					throw new ArgumentException("Invalid JavaScript string quote character. Valid quote characters are ' and \".");
				}
				this._quoteChar = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000235 RID: 565 RVA: 0x0000B2A4 File Offset: 0x000094A4
		// (set) Token: 0x06000236 RID: 566 RVA: 0x0000B2AC File Offset: 0x000094AC
		public char IndentChar
		{
			get
			{
				return this._indentChar;
			}
			set
			{
				this._indentChar = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000237 RID: 567 RVA: 0x0000B2B8 File Offset: 0x000094B8
		// (set) Token: 0x06000238 RID: 568 RVA: 0x0000B2C0 File Offset: 0x000094C0
		public bool QuoteName
		{
			get
			{
				return this._quoteName;
			}
			set
			{
				this._quoteName = value;
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000B2CC File Offset: 0x000094CC
		public JsonTextWriter(TextWriter textWriter)
		{
			if (textWriter == null)
			{
				throw new ArgumentNullException("textWriter");
			}
			this._writer = textWriter;
			this._quoteChar = '"';
			this._quoteName = true;
			this._indentChar = ' ';
			this._indentation = 2;
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000B30C File Offset: 0x0000950C
		public override void Flush()
		{
			this._writer.Flush();
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000B31C File Offset: 0x0000951C
		public override void Close()
		{
			base.Close();
			this._writer.Close();
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000B330 File Offset: 0x00009530
		public override void WriteStartObject()
		{
			base.WriteStartObject();
			this._writer.Write("{");
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000B348 File Offset: 0x00009548
		public override void WriteStartArray()
		{
			base.WriteStartArray();
			this._writer.Write("[");
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000B360 File Offset: 0x00009560
		public override void WriteStartConstructor(string name)
		{
			base.WriteStartConstructor(name);
			this._writer.Write("new ");
			this._writer.Write(name);
			this._writer.Write("(");
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000B3A4 File Offset: 0x000095A4
		protected override void WriteEnd(JsonToken token)
		{
			switch (token)
			{
			case JsonToken.EndObject:
				this._writer.Write("}");
				return;
			case JsonToken.EndArray:
				this._writer.Write("]");
				return;
			case JsonToken.EndConstructor:
				this._writer.Write(")");
				return;
			default:
				throw new JsonWriterException("Invalid JsonToken: " + token);
			}
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000B41C File Offset: 0x0000961C
		public override void WritePropertyName(string name)
		{
			base.WritePropertyName(name);
			if (this._quoteName)
			{
				this._writer.Write(this._quoteChar);
			}
			this._writer.Write(name);
			if (this._quoteName)
			{
				this._writer.Write(this._quoteChar);
			}
			this._writer.Write(':');
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000B488 File Offset: 0x00009688
		protected override void WriteIndent()
		{
			if (base.Formatting == Formatting.Indented)
			{
				this._writer.Write(Environment.NewLine);
				int num = base.Top * this._indentation;
				for (int i = 0; i < num; i++)
				{
					this._writer.Write(this._indentChar);
				}
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000B4E4 File Offset: 0x000096E4
		protected override void WriteValueDelimiter()
		{
			this._writer.Write(',');
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000B4F4 File Offset: 0x000096F4
		protected override void WriteIndentSpace()
		{
			this._writer.Write(' ');
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000B504 File Offset: 0x00009704
		private void WriteValueInternal(string value, JsonToken token)
		{
			this._writer.Write(value);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000B514 File Offset: 0x00009714
		public override void WriteNull()
		{
			base.WriteNull();
			this.WriteValueInternal(JsonConvert.Null, JsonToken.Null);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000B52C File Offset: 0x0000972C
		public override void WriteUndefined()
		{
			base.WriteUndefined();
			this.WriteValueInternal(JsonConvert.Undefined, JsonToken.Undefined);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000B544 File Offset: 0x00009744
		public override void WriteRaw(string json)
		{
			base.WriteRaw(json);
			this._writer.Write(json);
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000B55C File Offset: 0x0000975C
		public override void WriteValue(string value)
		{
			base.WriteValue(value);
			if (value == null)
			{
				this.WriteValueInternal(JsonConvert.Null, JsonToken.Null);
				return;
			}
			JavaScriptUtils.WriteEscapedJavaScriptString(this._writer, value, this._quoteChar, true);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000B58C File Offset: 0x0000978C
		public override void WriteValue(int value)
		{
			base.WriteValue(value);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000B5A4 File Offset: 0x000097A4
		public override void WriteValue(uint value)
		{
			base.WriteValue(value);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000B5BC File Offset: 0x000097BC
		public override void WriteValue(long value)
		{
			base.WriteValue(value);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000B5D4 File Offset: 0x000097D4
		public override void WriteValue(ulong value)
		{
			base.WriteValue(value);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000B5EC File Offset: 0x000097EC
		public override void WriteValue(float value)
		{
			base.WriteValue(value);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Float);
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000B604 File Offset: 0x00009804
		public override void WriteValue(double value)
		{
			base.WriteValue(value);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Float);
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000B61C File Offset: 0x0000981C
		public override void WriteValue(bool value)
		{
			base.WriteValue(value);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Boolean);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000B634 File Offset: 0x00009834
		public override void WriteValue(short value)
		{
			base.WriteValue(value);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000B64C File Offset: 0x0000984C
		public override void WriteValue(ushort value)
		{
			base.WriteValue(value);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000B664 File Offset: 0x00009864
		public override void WriteValue(char value)
		{
			base.WriteValue(value);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000B67C File Offset: 0x0000987C
		public override void WriteValue(byte value)
		{
			base.WriteValue(value);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000B694 File Offset: 0x00009894
		public override void WriteValue(sbyte value)
		{
			base.WriteValue(value);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000B6AC File Offset: 0x000098AC
		public override void WriteValue(decimal value)
		{
			base.WriteValue(value);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Float);
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000B6C4 File Offset: 0x000098C4
		public override void WriteValue(DateTime value)
		{
			base.WriteValue(value);
			JsonConvert.WriteDateTimeString(this._writer, value);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000B6DC File Offset: 0x000098DC
		public override void WriteValue(byte[] value)
		{
			base.WriteValue(value);
			if (value != null)
			{
				this._writer.Write(this._quoteChar);
				this.Base64Encoder.Encode(value, 0, value.Length);
				this.Base64Encoder.Flush();
				this._writer.Write(this._quoteChar);
			}
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000B738 File Offset: 0x00009938
		public override void WriteComment(string text)
		{
			base.WriteComment(text);
			this._writer.Write("/*");
			this._writer.Write(text);
			this._writer.Write("*/");
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000B77C File Offset: 0x0000997C
		public override void WriteWhitespace(string ws)
		{
			base.WriteWhitespace(ws);
			this._writer.Write(ws);
		}

		// Token: 0x040000A8 RID: 168
		private readonly TextWriter _writer;

		// Token: 0x040000A9 RID: 169
		private Base64Encoder _base64Encoder;

		// Token: 0x040000AA RID: 170
		private char _indentChar;

		// Token: 0x040000AB RID: 171
		private int _indentation;

		// Token: 0x040000AC RID: 172
		private char _quoteChar;

		// Token: 0x040000AD RID: 173
		private bool _quoteName;
	}
}
