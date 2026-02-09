using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x02000008 RID: 8
	public class BsonWriter : JTokenWriter
	{
		// Token: 0x0600009E RID: 158 RVA: 0x000043AC File Offset: 0x000025AC
		public BsonWriter(Stream stream)
		{
			ValidationUtils.ArgumentNotNull(stream, "stream");
			this._writer = new BinaryWriter(stream);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000043CC File Offset: 0x000025CC
		public override void Flush()
		{
			this._writer.Flush();
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000043DC File Offset: 0x000025DC
		private void WriteToken(JToken t)
		{
			switch (t.Type)
			{
			case JTokenType.Object:
			{
				int value = this.CalculateSize(t);
				this._writer.Write(value);
				foreach (JToken jtoken in ((IEnumerable<JToken>)t))
				{
					JProperty jproperty = (JProperty)jtoken;
					this._writer.Write((sbyte)this.GetTypeNumber(jproperty.Value));
					this.WriteString(jproperty.Name, false);
					this.WriteToken(jproperty.Value);
				}
				this._writer.Write(0);
				return;
			}
			case JTokenType.Array:
			{
				int value2 = this.CalculateSize(t);
				this._writer.Write(value2);
				int num = 0;
				foreach (JToken t2 in ((IEnumerable<JToken>)t))
				{
					this._writer.Write((sbyte)this.GetTypeNumber(t2));
					this.WriteString(num.ToString(CultureInfo.InvariantCulture), false);
					this.WriteToken(t2);
					num++;
				}
				this._writer.Write(0);
				return;
			}
			case JTokenType.Integer:
				this._writer.Write(Convert.ToInt32(((JValue)t).Value, CultureInfo.InvariantCulture));
				return;
			case JTokenType.Float:
				this._writer.Write(Convert.ToDouble(((JValue)t).Value, CultureInfo.InvariantCulture));
				return;
			case JTokenType.String:
				this.WriteString((string)t, true);
				return;
			case JTokenType.Boolean:
				this._writer.Write((bool)t);
				return;
			case JTokenType.Null:
			case JTokenType.Undefined:
				return;
			case JTokenType.Date:
			{
				DateTime dateTime = ((DateTime)t).ToUniversalTime();
				long value3 = JsonConvert.ConvertDateTimeToJavaScriptTicks(dateTime);
				this._writer.Write(value3);
				return;
			}
			case JTokenType.Bytes:
			{
				byte[] array = (byte[])t;
				this._writer.Write(array.Length);
				this._writer.Write(2);
				this._writer.Write(array);
				return;
			}
			}
			throw new ArgumentOutOfRangeException("t", "Unexpected token when writing BSON: {0}".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				t.Type
			}));
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00004654 File Offset: 0x00002854
		private void WriteString(string s, bool includeLength)
		{
			int byteCount = BsonWriter.Encoding.GetByteCount(s);
			if (includeLength)
			{
				this._writer.Write(this.CalculateSizeWithLength(byteCount, false));
			}
			if (this._largeByteBuffer == null)
			{
				this._largeByteBuffer = new byte[256];
				this._maxChars = 256 / BsonWriter.Encoding.GetMaxByteCount(1);
			}
			if (byteCount <= 256)
			{
				BsonWriter.Encoding.GetBytes(s, 0, s.Length, this._largeByteBuffer, 0);
				this._writer.Write(this._largeByteBuffer, 0, byteCount);
			}
			else
			{
				int num = 0;
				int num2;
				for (int i = s.Length; i > 0; i -= num2)
				{
					num2 = ((i > this._maxChars) ? this._maxChars : i);
					int bytes = BsonWriter.Encoding.GetBytes(s, num, num2, this._largeByteBuffer, 0);
					this._writer.Write(this._largeByteBuffer, 0, bytes);
					num += num2;
				}
			}
			this._writer.Write(0);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004764 File Offset: 0x00002964
		private BsonType GetTypeNumber(JToken t)
		{
			switch (t.Type)
			{
			case JTokenType.Object:
				return BsonType.Object;
			case JTokenType.Array:
				return BsonType.Array;
			case JTokenType.Integer:
				return BsonType.Integer;
			case JTokenType.Float:
				return BsonType.Number;
			case JTokenType.String:
				return BsonType.String;
			case JTokenType.Boolean:
				return BsonType.Boolean;
			case JTokenType.Null:
			case JTokenType.Undefined:
				return BsonType.Null;
			case JTokenType.Date:
				return BsonType.Date;
			case JTokenType.Bytes:
				return BsonType.Binary;
			}
			throw new ArgumentOutOfRangeException("t", "Unexpected token when resolving JSON type to BSON type: {0}".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				t.Type
			}));
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000480C File Offset: 0x00002A0C
		private int CalculateSize(string s)
		{
			return BsonWriter.Encoding.GetByteCount(s) + 1;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000481C File Offset: 0x00002A1C
		private int CalculateSizeWithLength(string s, bool includeSize)
		{
			return this.CalculateSizeWithLength(BsonWriter.Encoding.GetByteCount(s), includeSize);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00004830 File Offset: 0x00002A30
		private int CalculateSizeWithLength(int stringByteCount, bool includeSize)
		{
			int num = includeSize ? 5 : 1;
			return num + stringByteCount;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00004854 File Offset: 0x00002A54
		private int CalculateSize(JToken t)
		{
			switch (t.Type)
			{
			case JTokenType.Object:
			{
				int num = 4;
				foreach (JToken jtoken in ((IEnumerable<JToken>)t))
				{
					JProperty t2 = (JProperty)jtoken;
					num += this.CalculateSize(t2);
				}
				num++;
				return num;
			}
			case JTokenType.Array:
			{
				int num2 = 4;
				int num3 = 0;
				foreach (JToken t3 in ((IEnumerable<JToken>)t))
				{
					num2++;
					num2 += this.CalculateSize(num3.ToString(CultureInfo.InvariantCulture));
					num2 += this.CalculateSize(t3);
					num3++;
				}
				num2++;
				return num2;
			}
			case JTokenType.Property:
			{
				JProperty jproperty = (JProperty)t;
				int num4 = 1;
				num4 += this.CalculateSize(jproperty.Name);
				return num4 + this.CalculateSize(jproperty.Value);
			}
			case JTokenType.Integer:
				return 4;
			case JTokenType.Float:
				return 8;
			case JTokenType.String:
			{
				string s = (string)t;
				return this.CalculateSizeWithLength(s, true);
			}
			case JTokenType.Boolean:
				return 1;
			case JTokenType.Null:
			case JTokenType.Undefined:
				return 0;
			case JTokenType.Date:
				return 8;
			case JTokenType.Bytes:
			{
				byte[] array = (byte[])t;
				return 5 + array.Length;
			}
			}
			throw new ArgumentOutOfRangeException("t", "Unexpected token when writing BSON: {0}".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				t.Type
			}));
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00004A14 File Offset: 0x00002C14
		protected override void WriteEnd(JsonToken token)
		{
			base.WriteEnd(token);
			if (base.Top == 0)
			{
				this.WriteToken(base.Token);
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00004A34 File Offset: 0x00002C34
		public override void WriteComment(string text)
		{
			throw new JsonWriterException("Cannot write JSON comment as BSON.");
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00004A40 File Offset: 0x00002C40
		public override void WriteStartConstructor(string name)
		{
			throw new JsonWriterException("Cannot write JSON constructor as BSON.");
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00004A4C File Offset: 0x00002C4C
		public override void WriteRaw(string json)
		{
			throw new JsonWriterException("Cannot write raw JSON as BSON.");
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00004A58 File Offset: 0x00002C58
		public override void WriteRawValue(string json)
		{
			throw new JsonWriterException("Cannot write raw JSON as BSON.");
		}

		// Token: 0x04000036 RID: 54
		private static readonly Encoding Encoding = Encoding.UTF8;

		// Token: 0x04000037 RID: 55
		private readonly BinaryWriter _writer;

		// Token: 0x04000038 RID: 56
		private byte[] _largeByteBuffer;

		// Token: 0x04000039 RID: 57
		private int _maxChars;
	}
}
