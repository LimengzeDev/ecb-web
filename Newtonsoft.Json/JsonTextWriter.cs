using System;
using System.IO;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json
{
	// Token: 0x0200006D RID: 109
	public class JsonTextWriter : JsonWriter
	{
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x00010C8B File Offset: 0x0000EE8B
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

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x00010CAC File Offset: 0x0000EEAC
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x00010CB4 File Offset: 0x0000EEB4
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

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x00010CCC File Offset: 0x0000EECC
		// (set) Token: 0x06000466 RID: 1126 RVA: 0x00010CD4 File Offset: 0x0000EED4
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

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x00010CF2 File Offset: 0x0000EEF2
		// (set) Token: 0x06000468 RID: 1128 RVA: 0x00010CFA File Offset: 0x0000EEFA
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

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x00010D03 File Offset: 0x0000EF03
		// (set) Token: 0x0600046A RID: 1130 RVA: 0x00010D0B File Offset: 0x0000EF0B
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

		// Token: 0x0600046B RID: 1131 RVA: 0x00010D14 File Offset: 0x0000EF14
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

		// Token: 0x0600046C RID: 1132 RVA: 0x00010D4F File Offset: 0x0000EF4F
		public override void Flush()
		{
			this._writer.Flush();
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00010D5C File Offset: 0x0000EF5C
		public override void Close()
		{
			base.Close();
			if (base.CloseOutput && this._writer != null)
			{
				this._writer.Close();
			}
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00010D7F File Offset: 0x0000EF7F
		public override void WriteStartObject()
		{
			base.InternalWriteStart(JsonToken.StartObject, JsonContainerType.Object);
			this._writer.Write("{");
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00010D99 File Offset: 0x0000EF99
		public override void WriteStartArray()
		{
			base.InternalWriteStart(JsonToken.StartArray, JsonContainerType.Array);
			this._writer.Write("[");
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00010DB3 File Offset: 0x0000EFB3
		public override void WriteStartConstructor(string name)
		{
			base.InternalWriteStart(JsonToken.StartConstructor, JsonContainerType.Constructor);
			this._writer.Write("new ");
			this._writer.Write(name);
			this._writer.Write("(");
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00010DEC File Offset: 0x0000EFEC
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
				throw JsonWriterException.Create(this, "Invalid JsonToken: " + token, null);
			}
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00010E5C File Offset: 0x0000F05C
		public override void WritePropertyName(string name)
		{
			base.InternalWritePropertyName(name);
			JavaScriptUtils.WriteEscapedJavaScriptString(this._writer, name, this._quoteChar, this._quoteName, this.GetCharEscapeFlags(), base.StringEscapeHandling);
			this._writer.Write(':');
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00010E96 File Offset: 0x0000F096
		private bool[] GetCharEscapeFlags()
		{
			if (base.StringEscapeHandling == StringEscapeHandling.EscapeHtml)
			{
				return JavaScriptUtils.HtmlCharEscapeFlags;
			}
			if (this._quoteChar == '"')
			{
				return JavaScriptUtils.DoubleQuoteCharEscapeFlags;
			}
			return JavaScriptUtils.SingleQuoteCharEscapeFlags;
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00010EBC File Offset: 0x0000F0BC
		protected override void WriteIndent()
		{
			this._writer.Write(Environment.NewLine);
			int num;
			for (int i = base.Top * this._indentation; i > 0; i -= num)
			{
				num = Math.Min(i, 10);
				this._writer.Write(new string(this._indentChar, num));
			}
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00010F11 File Offset: 0x0000F111
		protected override void WriteValueDelimiter()
		{
			this._writer.Write(',');
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00010F20 File Offset: 0x0000F120
		protected override void WriteIndentSpace()
		{
			this._writer.Write(' ');
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00010F2F File Offset: 0x0000F12F
		private void WriteValueInternal(string value, JsonToken token)
		{
			this._writer.Write(value);
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00010F3D File Offset: 0x0000F13D
		public override void WriteNull()
		{
			base.InternalWriteNull();
			this.WriteValueInternal(JsonConvert.Null, JsonToken.Null);
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00010F52 File Offset: 0x0000F152
		public override void WriteUndefined()
		{
			base.InternalWriteUndefined();
			this.WriteValueInternal(JsonConvert.Undefined, JsonToken.Undefined);
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00010F67 File Offset: 0x0000F167
		public override void WriteRaw(string json)
		{
			base.InternalWriteRaw();
			this._writer.Write(json);
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00010F7B File Offset: 0x0000F17B
		public override void WriteValue(string value)
		{
			base.InternalWriteValue(JsonToken.String);
			if (value == null)
			{
				this.WriteValueInternal(JsonConvert.Null, JsonToken.Null);
				return;
			}
			JavaScriptUtils.WriteEscapedJavaScriptString(this._writer, value, this._quoteChar, true, this.GetCharEscapeFlags(), base.StringEscapeHandling);
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00010FB5 File Offset: 0x0000F1B5
		public override void WriteValue(int value)
		{
			base.InternalWriteValue(JsonToken.Integer);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00010FCB File Offset: 0x0000F1CB
		[CLSCompliant(false)]
		public override void WriteValue(uint value)
		{
			base.InternalWriteValue(JsonToken.Integer);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00010FE1 File Offset: 0x0000F1E1
		public override void WriteValue(long value)
		{
			base.InternalWriteValue(JsonToken.Integer);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00010FF7 File Offset: 0x0000F1F7
		[CLSCompliant(false)]
		public override void WriteValue(ulong value)
		{
			base.InternalWriteValue(JsonToken.Integer);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0001100D File Offset: 0x0000F20D
		public override void WriteValue(float value)
		{
			base.InternalWriteValue(JsonToken.Float);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Float);
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00011023 File Offset: 0x0000F223
		public override void WriteValue(double value)
		{
			base.InternalWriteValue(JsonToken.Float);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Float);
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00011039 File Offset: 0x0000F239
		public override void WriteValue(bool value)
		{
			base.InternalWriteValue(JsonToken.Boolean);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Boolean);
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00011051 File Offset: 0x0000F251
		public override void WriteValue(short value)
		{
			base.InternalWriteValue(JsonToken.Integer);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00011067 File Offset: 0x0000F267
		[CLSCompliant(false)]
		public override void WriteValue(ushort value)
		{
			base.InternalWriteValue(JsonToken.Integer);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0001107D File Offset: 0x0000F27D
		public override void WriteValue(char value)
		{
			base.InternalWriteValue(JsonToken.String);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.String);
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00011095 File Offset: 0x0000F295
		public override void WriteValue(byte value)
		{
			base.InternalWriteValue(JsonToken.Integer);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x000110AB File Offset: 0x0000F2AB
		[CLSCompliant(false)]
		public override void WriteValue(sbyte value)
		{
			base.InternalWriteValue(JsonToken.Integer);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Integer);
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x000110C1 File Offset: 0x0000F2C1
		public override void WriteValue(decimal value)
		{
			base.InternalWriteValue(JsonToken.Float);
			this.WriteValueInternal(JsonConvert.ToString(value), JsonToken.Float);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x000110D7 File Offset: 0x0000F2D7
		public override void WriteValue(DateTime value)
		{
			base.InternalWriteValue(JsonToken.Date);
			value = JsonConvert.EnsureDateTime(value, base.DateTimeZoneHandling);
			JsonConvert.WriteDateTimeString(this._writer, value, base.DateFormatHandling, this._quoteChar);
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00011108 File Offset: 0x0000F308
		public override void WriteValue(byte[] value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			base.InternalWriteValue(JsonToken.Bytes);
			this._writer.Write(this._quoteChar);
			this.Base64Encoder.Encode(value, 0, value.Length);
			this.Base64Encoder.Flush();
			this._writer.Write(this._quoteChar);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00011164 File Offset: 0x0000F364
		public override void WriteValue(DateTimeOffset value)
		{
			base.InternalWriteValue(JsonToken.Date);
			this.WriteValueInternal(JsonConvert.ToString(value, base.DateFormatHandling, this._quoteChar), JsonToken.Date);
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00011188 File Offset: 0x0000F388
		public override void WriteValue(Guid value)
		{
			base.InternalWriteValue(JsonToken.String);
			this.WriteValueInternal(JsonConvert.ToString(value, this._quoteChar), JsonToken.String);
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x000111A6 File Offset: 0x0000F3A6
		public override void WriteValue(TimeSpan value)
		{
			base.InternalWriteValue(JsonToken.String);
			this.WriteValueInternal(JsonConvert.ToString(value, this._quoteChar), JsonToken.String);
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x000111C4 File Offset: 0x0000F3C4
		public override void WriteValue(Uri value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			base.InternalWriteValue(JsonToken.String);
			this.WriteValueInternal(JsonConvert.ToString(value, this._quoteChar), JsonToken.String);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x000111F2 File Offset: 0x0000F3F2
		public override void WriteComment(string text)
		{
			base.InternalWriteComment();
			this._writer.Write("/*");
			this._writer.Write(text);
			this._writer.Write("*/");
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00011226 File Offset: 0x0000F426
		public override void WriteWhitespace(string ws)
		{
			base.InternalWriteWhitespace(ws);
			this._writer.Write(ws);
		}

		// Token: 0x04000172 RID: 370
		private readonly TextWriter _writer;

		// Token: 0x04000173 RID: 371
		private Base64Encoder _base64Encoder;

		// Token: 0x04000174 RID: 372
		private char _indentChar;

		// Token: 0x04000175 RID: 373
		private int _indentation;

		// Token: 0x04000176 RID: 374
		private char _quoteChar;

		// Token: 0x04000177 RID: 375
		private bool _quoteName;
	}
}
