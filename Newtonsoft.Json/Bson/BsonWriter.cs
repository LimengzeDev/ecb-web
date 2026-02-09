using System;
using System.Globalization;
using System.IO;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x02000013 RID: 19
	public class BsonWriter : JsonWriter
	{
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x0000576D File Offset: 0x0000396D
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x0000577A File Offset: 0x0000397A
		public DateTimeKind DateTimeKindHandling
		{
			get
			{
				return this._writer.DateTimeKindHandling;
			}
			set
			{
				this._writer.DateTimeKindHandling = value;
			}
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00005788 File Offset: 0x00003988
		public BsonWriter(Stream stream)
		{
			ValidationUtils.ArgumentNotNull(stream, "stream");
			this._writer = new BsonBinaryWriter(new BinaryWriter(stream));
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x000057AC File Offset: 0x000039AC
		public BsonWriter(BinaryWriter writer)
		{
			ValidationUtils.ArgumentNotNull(writer, "writer");
			this._writer = new BsonBinaryWriter(writer);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x000057CB File Offset: 0x000039CB
		public override void Flush()
		{
			this._writer.Flush();
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x000057D8 File Offset: 0x000039D8
		protected override void WriteEnd(JsonToken token)
		{
			base.WriteEnd(token);
			this.RemoveParent();
			if (base.Top == 0)
			{
				this._writer.WriteToken(this._root);
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00005800 File Offset: 0x00003A00
		public override void WriteComment(string text)
		{
			throw JsonWriterException.Create(this, "Cannot write JSON comment as BSON.", null);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000580E File Offset: 0x00003A0E
		public override void WriteStartConstructor(string name)
		{
			throw JsonWriterException.Create(this, "Cannot write JSON constructor as BSON.", null);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000581C File Offset: 0x00003A1C
		public override void WriteRaw(string json)
		{
			throw JsonWriterException.Create(this, "Cannot write raw JSON as BSON.", null);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000582A File Offset: 0x00003A2A
		public override void WriteRawValue(string json)
		{
			throw JsonWriterException.Create(this, "Cannot write raw JSON as BSON.", null);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00005838 File Offset: 0x00003A38
		public override void WriteStartArray()
		{
			base.WriteStartArray();
			this.AddParent(new BsonArray());
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000584B File Offset: 0x00003A4B
		public override void WriteStartObject()
		{
			base.WriteStartObject();
			this.AddParent(new BsonObject());
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000585E File Offset: 0x00003A5E
		public override void WritePropertyName(string name)
		{
			base.WritePropertyName(name);
			this._propertyName = name;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000586E File Offset: 0x00003A6E
		public override void Close()
		{
			base.Close();
			if (base.CloseOutput && this._writer != null)
			{
				this._writer.Close();
			}
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00005891 File Offset: 0x00003A91
		private void AddParent(BsonToken container)
		{
			this.AddToken(container);
			this._parent = container;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x000058A1 File Offset: 0x00003AA1
		private void RemoveParent()
		{
			this._parent = this._parent.Parent;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000058B4 File Offset: 0x00003AB4
		private void AddValue(object value, BsonType type)
		{
			this.AddToken(new BsonValue(value, type));
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000058C4 File Offset: 0x00003AC4
		internal void AddToken(BsonToken token)
		{
			if (this._parent != null)
			{
				if (this._parent is BsonObject)
				{
					((BsonObject)this._parent).Add(this._propertyName, token);
					this._propertyName = null;
					return;
				}
				((BsonArray)this._parent).Add(token);
				return;
			}
			else
			{
				if (token.Type != BsonType.Object && token.Type != BsonType.Array)
				{
					throw JsonWriterException.Create(this, "Error writing {0} value. BSON must start with an Object or Array.".FormatWith(CultureInfo.InvariantCulture, token.Type), null);
				}
				this._parent = token;
				this._root = token;
				return;
			}
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00005959 File Offset: 0x00003B59
		public override void WriteNull()
		{
			base.WriteNull();
			this.AddValue(null, BsonType.Null);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000596A File Offset: 0x00003B6A
		public override void WriteUndefined()
		{
			base.WriteUndefined();
			this.AddValue(null, BsonType.Undefined);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000597A File Offset: 0x00003B7A
		public override void WriteValue(string value)
		{
			base.WriteValue(value);
			if (value == null)
			{
				this.AddValue(null, BsonType.Null);
				return;
			}
			this.AddToken(new BsonString(value, true));
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000599D File Offset: 0x00003B9D
		public override void WriteValue(int value)
		{
			base.WriteValue(value);
			this.AddValue(value, BsonType.Integer);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x000059B4 File Offset: 0x00003BB4
		[CLSCompliant(false)]
		public override void WriteValue(uint value)
		{
			if (value > 2147483647U)
			{
				throw JsonWriterException.Create(this, "Value is too large to fit in a signed 32 bit integer. BSON does not support unsigned values.", null);
			}
			base.WriteValue(value);
			this.AddValue(value, BsonType.Integer);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x000059E0 File Offset: 0x00003BE0
		public override void WriteValue(long value)
		{
			base.WriteValue(value);
			this.AddValue(value, BsonType.Long);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x000059F7 File Offset: 0x00003BF7
		[CLSCompliant(false)]
		public override void WriteValue(ulong value)
		{
			if (value > 9223372036854775807UL)
			{
				throw JsonWriterException.Create(this, "Value is too large to fit in a signed 64 bit integer. BSON does not support unsigned values.", null);
			}
			base.WriteValue(value);
			this.AddValue(value, BsonType.Long);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00005A27 File Offset: 0x00003C27
		public override void WriteValue(float value)
		{
			base.WriteValue(value);
			this.AddValue(value, BsonType.Number);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00005A3D File Offset: 0x00003C3D
		public override void WriteValue(double value)
		{
			base.WriteValue(value);
			this.AddValue(value, BsonType.Number);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00005A53 File Offset: 0x00003C53
		public override void WriteValue(bool value)
		{
			base.WriteValue(value);
			this.AddValue(value, BsonType.Boolean);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00005A69 File Offset: 0x00003C69
		public override void WriteValue(short value)
		{
			base.WriteValue(value);
			this.AddValue(value, BsonType.Integer);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00005A80 File Offset: 0x00003C80
		[CLSCompliant(false)]
		public override void WriteValue(ushort value)
		{
			base.WriteValue(value);
			this.AddValue(value, BsonType.Integer);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00005A98 File Offset: 0x00003C98
		public override void WriteValue(char value)
		{
			base.WriteValue(value);
			string value2 = value.ToString(CultureInfo.InvariantCulture);
			this.AddToken(new BsonString(value2, true));
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00005AC8 File Offset: 0x00003CC8
		public override void WriteValue(byte value)
		{
			base.WriteValue(value);
			this.AddValue(value, BsonType.Integer);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00005ADF File Offset: 0x00003CDF
		[CLSCompliant(false)]
		public override void WriteValue(sbyte value)
		{
			base.WriteValue(value);
			this.AddValue(value, BsonType.Integer);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00005AF6 File Offset: 0x00003CF6
		public override void WriteValue(decimal value)
		{
			base.WriteValue(value);
			this.AddValue(value, BsonType.Number);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00005B0C File Offset: 0x00003D0C
		public override void WriteValue(DateTime value)
		{
			base.WriteValue(value);
			value = JsonConvert.EnsureDateTime(value, base.DateTimeZoneHandling);
			this.AddValue(value, BsonType.Date);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00005B31 File Offset: 0x00003D31
		public override void WriteValue(DateTimeOffset value)
		{
			base.WriteValue(value);
			this.AddValue(value, BsonType.Date);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00005B48 File Offset: 0x00003D48
		public override void WriteValue(byte[] value)
		{
			base.WriteValue(value);
			this.AddValue(value, BsonType.Binary);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00005B59 File Offset: 0x00003D59
		public override void WriteValue(Guid value)
		{
			base.WriteValue(value);
			this.AddToken(new BsonString(value.ToString(), true));
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00005B7B File Offset: 0x00003D7B
		public override void WriteValue(TimeSpan value)
		{
			base.WriteValue(value);
			this.AddToken(new BsonString(value.ToString(), true));
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00005B9D File Offset: 0x00003D9D
		public override void WriteValue(Uri value)
		{
			base.WriteValue(value);
			this.AddToken(new BsonString(value.ToString(), true));
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00005BB8 File Offset: 0x00003DB8
		public void WriteObjectId(byte[] value)
		{
			ValidationUtils.ArgumentNotNull(value, "value");
			if (value.Length != 12)
			{
				throw JsonWriterException.Create(this, "An object id must be 12 bytes", null);
			}
			base.UpdateScopeWithFinishedValue();
			base.AutoComplete(JsonToken.Undefined);
			this.AddValue(value, BsonType.Oid);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00005BEF File Offset: 0x00003DEF
		public void WriteRegex(string pattern, string options)
		{
			ValidationUtils.ArgumentNotNull(pattern, "pattern");
			base.UpdateScopeWithFinishedValue();
			base.AutoComplete(JsonToken.Undefined);
			this.AddToken(new BsonRegex(pattern, options));
		}

		// Token: 0x04000079 RID: 121
		private readonly BsonBinaryWriter _writer;

		// Token: 0x0400007A RID: 122
		private BsonToken _root;

		// Token: 0x0400007B RID: 123
		private BsonToken _parent;

		// Token: 0x0400007C RID: 124
		private string _propertyName;
	}
}
