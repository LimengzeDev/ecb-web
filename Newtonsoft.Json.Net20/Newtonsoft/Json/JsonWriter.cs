using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json
{
	// Token: 0x02000006 RID: 6
	public abstract class JsonWriter : IDisposable
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002F68 File Offset: 0x00001168
		protected internal int Top
		{
			get
			{
				return this._top;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002F70 File Offset: 0x00001170
		public WriteState WriteState
		{
			get
			{
				switch (this._currentState)
				{
				case JsonWriter.State.Start:
					return WriteState.Start;
				case JsonWriter.State.Property:
					return WriteState.Property;
				case JsonWriter.State.ObjectStart:
				case JsonWriter.State.Object:
					return WriteState.Object;
				case JsonWriter.State.ArrayStart:
				case JsonWriter.State.Array:
					return WriteState.Array;
				case JsonWriter.State.ConstructorStart:
				case JsonWriter.State.Constructor:
					return WriteState.Constructor;
				case JsonWriter.State.Closed:
					return WriteState.Closed;
				case JsonWriter.State.Error:
					return WriteState.Error;
				}
				throw new JsonWriterException("Invalid state: " + this._currentState);
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002FE8 File Offset: 0x000011E8
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00002FF0 File Offset: 0x000011F0
		public Formatting Formatting
		{
			get
			{
				return this._formatting;
			}
			set
			{
				this._formatting = value;
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002FFC File Offset: 0x000011FC
		public JsonWriter()
		{
			this._stack = new List<JTokenType>(8);
			this._stack.Add(JTokenType.None);
			this._currentState = JsonWriter.State.Start;
			this._formatting = Formatting.None;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x0000302C File Offset: 0x0000122C
		private void Push(JTokenType value)
		{
			this._top++;
			if (this._stack.Count <= this._top)
			{
				this._stack.Add(value);
				return;
			}
			this._stack[this._top] = value;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003080 File Offset: 0x00001280
		private JTokenType Pop()
		{
			JTokenType result = this.Peek();
			this._top--;
			return result;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000030A8 File Offset: 0x000012A8
		private JTokenType Peek()
		{
			return this._stack[this._top];
		}

		// Token: 0x0600003B RID: 59
		public abstract void Flush();

		// Token: 0x0600003C RID: 60 RVA: 0x000030BC File Offset: 0x000012BC
		public virtual void Close()
		{
			this.AutoCompleteAll();
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000030C4 File Offset: 0x000012C4
		public virtual void WriteStartObject()
		{
			this.AutoComplete(JsonToken.StartObject);
			this.Push(JTokenType.Object);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000030D4 File Offset: 0x000012D4
		public void WriteEndObject()
		{
			this.AutoCompleteClose(JsonToken.EndObject);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000030E0 File Offset: 0x000012E0
		public virtual void WriteStartArray()
		{
			this.AutoComplete(JsonToken.StartArray);
			this.Push(JTokenType.Array);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000030F0 File Offset: 0x000012F0
		public void WriteEndArray()
		{
			this.AutoCompleteClose(JsonToken.EndArray);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000030FC File Offset: 0x000012FC
		public virtual void WriteStartConstructor(string name)
		{
			this.AutoComplete(JsonToken.StartConstructor);
			this.Push(JTokenType.Constructor);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x0000310C File Offset: 0x0000130C
		public void WriteEndConstructor()
		{
			this.AutoCompleteClose(JsonToken.EndConstructor);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003118 File Offset: 0x00001318
		public virtual void WritePropertyName(string name)
		{
			this.AutoComplete(JsonToken.PropertyName);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003124 File Offset: 0x00001324
		public void WriteEnd()
		{
			this.WriteEnd(this.Peek());
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003134 File Offset: 0x00001334
		public void WriteToken(JsonReader reader)
		{
			ValidationUtils.ArgumentNotNull(reader, "reader");
			int initialDepth;
			if (reader.TokenType == JsonToken.None)
			{
				initialDepth = -1;
			}
			else if (!this.IsStartToken(reader.TokenType))
			{
				initialDepth = reader.Depth + 1;
			}
			else
			{
				initialDepth = reader.Depth;
			}
			this.WriteToken(reader, initialDepth);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003190 File Offset: 0x00001390
		internal void WriteToken(JsonReader reader, int initialDepth)
		{
			for (;;)
			{
				switch (reader.TokenType)
				{
				case JsonToken.None:
					goto IL_1AD;
				case JsonToken.StartObject:
					this.WriteStartObject();
					goto IL_1AD;
				case JsonToken.StartArray:
					this.WriteStartArray();
					goto IL_1AD;
				case JsonToken.StartConstructor:
				{
					string strA = reader.Value.ToString();
					if (string.Compare(strA, "Date", StringComparison.Ordinal) == 0)
					{
						this.WriteConstructorDate(reader);
						goto IL_1AD;
					}
					this.WriteStartConstructor(reader.Value.ToString());
					goto IL_1AD;
				}
				case JsonToken.PropertyName:
					this.WritePropertyName(reader.Value.ToString());
					goto IL_1AD;
				case JsonToken.Comment:
					this.WriteComment(reader.Value.ToString());
					goto IL_1AD;
				case JsonToken.Raw:
					this.WriteRawValue((string)reader.Value);
					goto IL_1AD;
				case JsonToken.Integer:
					this.WriteValue((long)reader.Value);
					goto IL_1AD;
				case JsonToken.Float:
					this.WriteValue((double)reader.Value);
					goto IL_1AD;
				case JsonToken.String:
					this.WriteValue(reader.Value.ToString());
					goto IL_1AD;
				case JsonToken.Boolean:
					this.WriteValue((bool)reader.Value);
					goto IL_1AD;
				case JsonToken.Null:
					this.WriteNull();
					goto IL_1AD;
				case JsonToken.Undefined:
					this.WriteUndefined();
					goto IL_1AD;
				case JsonToken.EndObject:
					this.WriteEndObject();
					goto IL_1AD;
				case JsonToken.EndArray:
					this.WriteEndArray();
					goto IL_1AD;
				case JsonToken.EndConstructor:
					this.WriteEndConstructor();
					goto IL_1AD;
				case JsonToken.Date:
					this.WriteValue((DateTime)reader.Value);
					goto IL_1AD;
				}
				break;
				IL_1AD:
				if (initialDepth - 1 >= reader.Depth - (this.IsEndToken(reader.TokenType) ? 1 : 0) || !reader.Read())
				{
					return;
				}
			}
			throw MiscellaneousUtils.CreateArgumentOutOfRangeException("TokenType", reader.TokenType, "Unexpected token type.");
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003380 File Offset: 0x00001580
		private void WriteConstructorDate(JsonReader reader)
		{
			if (!reader.Read())
			{
				throw new Exception("Unexpected end while reading date constructor.");
			}
			if (reader.TokenType != JsonToken.Integer)
			{
				throw new Exception("Unexpected token while reading date constructor. Expected Integer, got " + reader.TokenType);
			}
			long javaScriptTicks = (long)reader.Value;
			DateTime value = JsonConvert.ConvertJavaScriptTicksToDateTime(javaScriptTicks);
			if (!reader.Read())
			{
				throw new Exception("Unexpected end while reading date constructor.");
			}
			if (reader.TokenType != JsonToken.EndConstructor)
			{
				throw new Exception("Unexpected token while reading date constructor. Expected EndConstructor, got " + reader.TokenType);
			}
			this.WriteValue(value);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003428 File Offset: 0x00001628
		private bool IsEndToken(JsonToken token)
		{
			switch (token)
			{
			case JsonToken.EndObject:
			case JsonToken.EndArray:
			case JsonToken.EndConstructor:
				return true;
			default:
				return false;
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003458 File Offset: 0x00001658
		private bool IsStartToken(JsonToken token)
		{
			switch (token)
			{
			case JsonToken.StartObject:
			case JsonToken.StartArray:
			case JsonToken.StartConstructor:
				return true;
			default:
				return false;
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003488 File Offset: 0x00001688
		private void WriteEnd(JTokenType type)
		{
			switch (type)
			{
			case JTokenType.Object:
				this.WriteEndObject();
				return;
			case JTokenType.Array:
				this.WriteEndArray();
				return;
			case JTokenType.Constructor:
				this.WriteEndConstructor();
				return;
			default:
				throw new JsonWriterException("Unexpected type when writing end: " + type);
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000034E0 File Offset: 0x000016E0
		private void AutoCompleteAll()
		{
			while (this._top > 0)
			{
				this.WriteEnd();
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000034F8 File Offset: 0x000016F8
		private JTokenType GetTypeForCloseToken(JsonToken token)
		{
			switch (token)
			{
			case JsonToken.EndObject:
				return JTokenType.Object;
			case JsonToken.EndArray:
				return JTokenType.Array;
			case JsonToken.EndConstructor:
				return JTokenType.Constructor;
			default:
				throw new JsonWriterException("No type for token: " + token);
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003540 File Offset: 0x00001740
		private JsonToken GetCloseTokenForType(JTokenType type)
		{
			switch (type)
			{
			case JTokenType.Object:
				return JsonToken.EndObject;
			case JTokenType.Array:
				return JsonToken.EndArray;
			case JTokenType.Constructor:
				return JsonToken.EndConstructor;
			default:
				throw new JsonWriterException("No close token for type: " + type);
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x0000358C File Offset: 0x0000178C
		private void AutoCompleteClose(JsonToken tokenBeingClosed)
		{
			int num = 0;
			for (int i = 0; i < this._top; i++)
			{
				int index = this._top - i;
				if (this._stack[index] == this.GetTypeForCloseToken(tokenBeingClosed))
				{
					num = i + 1;
					break;
				}
			}
			if (num == 0)
			{
				throw new JsonWriterException("No token to close.");
			}
			for (int j = 0; j < num; j++)
			{
				JsonToken closeTokenForType = this.GetCloseTokenForType(this.Pop());
				if (this._currentState != JsonWriter.State.ObjectStart && this._currentState != JsonWriter.State.ArrayStart)
				{
					this.WriteIndent();
				}
				this.WriteEnd(closeTokenForType);
			}
			JTokenType jtokenType = this.Peek();
			switch (jtokenType)
			{
			case JTokenType.None:
				this._currentState = JsonWriter.State.Start;
				return;
			case JTokenType.Object:
				this._currentState = JsonWriter.State.Object;
				return;
			case JTokenType.Array:
				this._currentState = JsonWriter.State.Array;
				return;
			case JTokenType.Constructor:
				this._currentState = JsonWriter.State.Array;
				return;
			default:
				throw new JsonWriterException("Unknown JsonType: " + jtokenType);
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003690 File Offset: 0x00001890
		protected virtual void WriteEnd(JsonToken token)
		{
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003694 File Offset: 0x00001894
		protected virtual void WriteIndent()
		{
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003698 File Offset: 0x00001898
		protected virtual void WriteValueDelimiter()
		{
		}

		// Token: 0x06000052 RID: 82 RVA: 0x0000369C File Offset: 0x0000189C
		protected virtual void WriteIndentSpace()
		{
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000036A0 File Offset: 0x000018A0
		private void AutoComplete(JsonToken tokenBeingWritten)
		{
			int num;
			switch (tokenBeingWritten)
			{
			case JsonToken.Integer:
			case JsonToken.Float:
			case JsonToken.String:
			case JsonToken.Boolean:
			case JsonToken.Null:
			case JsonToken.Undefined:
			case JsonToken.Date:
			case JsonToken.Bytes:
				num = 7;
				break;
			default:
				num = (int)tokenBeingWritten;
				break;
			}
			JsonWriter.State state = JsonWriter.stateArray[num][(int)this._currentState];
			if (state == JsonWriter.State.Error)
			{
				throw new JsonWriterException("Token {0} in state {1} would result in an invalid JavaScript object.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					tokenBeingWritten.ToString(),
					this._currentState.ToString()
				}));
			}
			if ((this._currentState == JsonWriter.State.Object || this._currentState == JsonWriter.State.Array || this._currentState == JsonWriter.State.Constructor) && tokenBeingWritten != JsonToken.Comment)
			{
				this.WriteValueDelimiter();
			}
			else if (this._currentState == JsonWriter.State.Property && this._formatting == Formatting.Indented)
			{
				this.WriteIndentSpace();
			}
			WriteState writeState = this.WriteState;
			if ((tokenBeingWritten == JsonToken.PropertyName && writeState != WriteState.Start) || writeState == WriteState.Array || writeState == WriteState.Constructor)
			{
				this.WriteIndent();
			}
			this._currentState = state;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000037DC File Offset: 0x000019DC
		public virtual void WriteNull()
		{
			this.AutoComplete(JsonToken.Null);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000037E8 File Offset: 0x000019E8
		public virtual void WriteUndefined()
		{
			this.AutoComplete(JsonToken.Undefined);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000037F4 File Offset: 0x000019F4
		public virtual void WriteRaw(string json)
		{
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000037F8 File Offset: 0x000019F8
		public virtual void WriteRawValue(string json)
		{
			this.AutoComplete(JsonToken.Undefined);
			this.WriteRaw(json);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x0000380C File Offset: 0x00001A0C
		public virtual void WriteValue(string value)
		{
			this.AutoComplete(JsonToken.String);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003818 File Offset: 0x00001A18
		public virtual void WriteValue(int value)
		{
			this.AutoComplete(JsonToken.Integer);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003824 File Offset: 0x00001A24
		public virtual void WriteValue(uint value)
		{
			this.AutoComplete(JsonToken.Integer);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003830 File Offset: 0x00001A30
		public virtual void WriteValue(long value)
		{
			this.AutoComplete(JsonToken.Integer);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x0000383C File Offset: 0x00001A3C
		public virtual void WriteValue(ulong value)
		{
			this.AutoComplete(JsonToken.Integer);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003848 File Offset: 0x00001A48
		public virtual void WriteValue(float value)
		{
			this.AutoComplete(JsonToken.Float);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003854 File Offset: 0x00001A54
		public virtual void WriteValue(double value)
		{
			this.AutoComplete(JsonToken.Float);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003860 File Offset: 0x00001A60
		public virtual void WriteValue(bool value)
		{
			this.AutoComplete(JsonToken.Boolean);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000386C File Offset: 0x00001A6C
		public virtual void WriteValue(short value)
		{
			this.AutoComplete(JsonToken.Integer);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003878 File Offset: 0x00001A78
		public virtual void WriteValue(ushort value)
		{
			this.AutoComplete(JsonToken.Integer);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003884 File Offset: 0x00001A84
		public virtual void WriteValue(char value)
		{
			this.AutoComplete(JsonToken.String);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003890 File Offset: 0x00001A90
		public virtual void WriteValue(byte value)
		{
			this.AutoComplete(JsonToken.Integer);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x0000389C File Offset: 0x00001A9C
		public virtual void WriteValue(sbyte value)
		{
			this.AutoComplete(JsonToken.Integer);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000038A8 File Offset: 0x00001AA8
		public virtual void WriteValue(decimal value)
		{
			this.AutoComplete(JsonToken.Float);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000038B4 File Offset: 0x00001AB4
		public virtual void WriteValue(DateTime value)
		{
			this.AutoComplete(JsonToken.Date);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000038C0 File Offset: 0x00001AC0
		public virtual void WriteValue(int? value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000038E4 File Offset: 0x00001AE4
		public virtual void WriteValue(uint? value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003908 File Offset: 0x00001B08
		public virtual void WriteValue(long? value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000392C File Offset: 0x00001B2C
		public virtual void WriteValue(ulong? value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003950 File Offset: 0x00001B50
		public virtual void WriteValue(float? value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003974 File Offset: 0x00001B74
		public virtual void WriteValue(double? value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003998 File Offset: 0x00001B98
		public virtual void WriteValue(bool? value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000039BC File Offset: 0x00001BBC
		public virtual void WriteValue(short? value)
		{
			short? num = value;
			int? num2 = (num != null) ? new int?((int)num.GetValueOrDefault()) : null;
			if (num2 == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003A18 File Offset: 0x00001C18
		public virtual void WriteValue(ushort? value)
		{
			ushort? num = value;
			int? num2 = (num != null) ? new int?((int)num.GetValueOrDefault()) : null;
			if (num2 == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003A74 File Offset: 0x00001C74
		public virtual void WriteValue(char? value)
		{
			char? c = value;
			int? num = (c != null) ? new int?((int)c.GetValueOrDefault()) : null;
			if (num == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00003AD0 File Offset: 0x00001CD0
		public virtual void WriteValue(byte? value)
		{
			byte? b = value;
			int? num = (b != null) ? new int?((int)b.GetValueOrDefault()) : null;
			if (num == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00003B2C File Offset: 0x00001D2C
		public virtual void WriteValue(sbyte? value)
		{
			sbyte? b = value;
			int? num = (b != null) ? new int?((int)b.GetValueOrDefault()) : null;
			if (num == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00003B88 File Offset: 0x00001D88
		public virtual void WriteValue(decimal? value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003BAC File Offset: 0x00001DAC
		public virtual void WriteValue(DateTime? value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00003BD0 File Offset: 0x00001DD0
		public virtual void WriteValue(byte[] value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.AutoComplete(JsonToken.Bytes);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00003BE8 File Offset: 0x00001DE8
		public virtual void WriteValue(object value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			if (value is IConvertible)
			{
				IConvertible convertible = value as IConvertible;
				switch (convertible.GetTypeCode())
				{
				case TypeCode.DBNull:
					this.WriteNull();
					return;
				case TypeCode.Boolean:
					this.WriteValue(convertible.ToBoolean(CultureInfo.InvariantCulture));
					return;
				case TypeCode.Char:
					this.WriteValue(convertible.ToChar(CultureInfo.InvariantCulture));
					return;
				case TypeCode.SByte:
					this.WriteValue(convertible.ToSByte(CultureInfo.InvariantCulture));
					return;
				case TypeCode.Byte:
					this.WriteValue(convertible.ToByte(CultureInfo.InvariantCulture));
					return;
				case TypeCode.Int16:
					this.WriteValue(convertible.ToInt16(CultureInfo.InvariantCulture));
					return;
				case TypeCode.UInt16:
					this.WriteValue(convertible.ToUInt16(CultureInfo.InvariantCulture));
					return;
				case TypeCode.Int32:
					this.WriteValue(convertible.ToInt32(CultureInfo.InvariantCulture));
					return;
				case TypeCode.UInt32:
					this.WriteValue(convertible.ToUInt32(CultureInfo.InvariantCulture));
					return;
				case TypeCode.Int64:
					this.WriteValue(convertible.ToInt64(CultureInfo.InvariantCulture));
					return;
				case TypeCode.UInt64:
					this.WriteValue(convertible.ToUInt64(CultureInfo.InvariantCulture));
					return;
				case TypeCode.Single:
					this.WriteValue(convertible.ToSingle(CultureInfo.InvariantCulture));
					return;
				case TypeCode.Double:
					this.WriteValue(convertible.ToDouble(CultureInfo.InvariantCulture));
					return;
				case TypeCode.Decimal:
					this.WriteValue(convertible.ToDecimal(CultureInfo.InvariantCulture));
					return;
				case TypeCode.DateTime:
					this.WriteValue(convertible.ToDateTime(CultureInfo.InvariantCulture));
					return;
				case TypeCode.String:
					this.WriteValue(convertible.ToString(CultureInfo.InvariantCulture));
					return;
				}
			}
			else if (value is byte[])
			{
				this.WriteValue((byte[])value);
				return;
			}
			throw new ArgumentException("Unsupported type: {0}. Use the JsonSerializer class to get the object's JSON representation.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				value.GetType()
			}));
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003DC8 File Offset: 0x00001FC8
		public virtual void WriteComment(string text)
		{
			this.AutoComplete(JsonToken.Comment);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003DD4 File Offset: 0x00001FD4
		public virtual void WriteWhitespace(string ws)
		{
			if (ws != null && !StringUtils.IsWhiteSpace(ws))
			{
				throw new JsonWriterException("Only white space characters should be used.");
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003DF4 File Offset: 0x00001FF4
		void IDisposable.Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003E00 File Offset: 0x00002000
		private void Dispose(bool disposing)
		{
			if (this.WriteState != WriteState.Closed)
			{
				this.Close();
			}
		}

		// Token: 0x0400002E RID: 46
		private static readonly JsonWriter.State[][] stateArray = new JsonWriter.State[][]
		{
			new JsonWriter.State[]
			{
				JsonWriter.State.Error,
				JsonWriter.State.Error,
				JsonWriter.State.Error,
				JsonWriter.State.Error,
				JsonWriter.State.Error,
				JsonWriter.State.Error,
				JsonWriter.State.Error,
				JsonWriter.State.Error,
				JsonWriter.State.Error,
				JsonWriter.State.Error
			},
			new JsonWriter.State[]
			{
				JsonWriter.State.ObjectStart,
				JsonWriter.State.ObjectStart,
				JsonWriter.State.Error,
				JsonWriter.State.Error,
				JsonWriter.State.ObjectStart,
				JsonWriter.State.ObjectStart,
				JsonWriter.State.ObjectStart,
				JsonWriter.State.ObjectStart,
				JsonWriter.State.Error,
				JsonWriter.State.Error
			},
			new JsonWriter.State[]
			{
				JsonWriter.State.ArrayStart,
				JsonWriter.State.ArrayStart,
				JsonWriter.State.Error,
				JsonWriter.State.Error,
				JsonWriter.State.ArrayStart,
				JsonWriter.State.ArrayStart,
				JsonWriter.State.ArrayStart,
				JsonWriter.State.ArrayStart,
				JsonWriter.State.Error,
				JsonWriter.State.Error
			},
			new JsonWriter.State[]
			{
				JsonWriter.State.ConstructorStart,
				JsonWriter.State.ConstructorStart,
				JsonWriter.State.Error,
				JsonWriter.State.Error,
				JsonWriter.State.ConstructorStart,
				JsonWriter.State.ConstructorStart,
				JsonWriter.State.ConstructorStart,
				JsonWriter.State.ConstructorStart,
				JsonWriter.State.Error,
				JsonWriter.State.Error
			},
			new JsonWriter.State[]
			{
				JsonWriter.State.Property,
				JsonWriter.State.Error,
				JsonWriter.State.Property,
				JsonWriter.State.Property,
				JsonWriter.State.Error,
				JsonWriter.State.Error,
				JsonWriter.State.Error,
				JsonWriter.State.Error,
				JsonWriter.State.Error,
				JsonWriter.State.Error
			},
			new JsonWriter.State[]
			{
				JsonWriter.State.Start,
				JsonWriter.State.Property,
				JsonWriter.State.ObjectStart,
				JsonWriter.State.Object,
				JsonWriter.State.ArrayStart,
				JsonWriter.State.Array,
				JsonWriter.State.Constructor,
				JsonWriter.State.Constructor,
				JsonWriter.State.Error,
				JsonWriter.State.Error
			},
			new JsonWriter.State[]
			{
				JsonWriter.State.Start,
				JsonWriter.State.Property,
				JsonWriter.State.ObjectStart,
				JsonWriter.State.Object,
				JsonWriter.State.ArrayStart,
				JsonWriter.State.Array,
				JsonWriter.State.Constructor,
				JsonWriter.State.Constructor,
				JsonWriter.State.Error,
				JsonWriter.State.Error
			},
			new JsonWriter.State[]
			{
				JsonWriter.State.Start,
				JsonWriter.State.Object,
				JsonWriter.State.Error,
				JsonWriter.State.Error,
				JsonWriter.State.Array,
				JsonWriter.State.Array,
				JsonWriter.State.Constructor,
				JsonWriter.State.Constructor,
				JsonWriter.State.Error,
				JsonWriter.State.Error
			}
		};

		// Token: 0x0400002F RID: 47
		private int _top;

		// Token: 0x04000030 RID: 48
		private readonly List<JTokenType> _stack;

		// Token: 0x04000031 RID: 49
		private JsonWriter.State _currentState;

		// Token: 0x04000032 RID: 50
		private Formatting _formatting;

		// Token: 0x020000A4 RID: 164
		private enum State
		{
			// Token: 0x0400022F RID: 559
			Start,
			// Token: 0x04000230 RID: 560
			Property,
			// Token: 0x04000231 RID: 561
			ObjectStart,
			// Token: 0x04000232 RID: 562
			Object,
			// Token: 0x04000233 RID: 563
			ArrayStart,
			// Token: 0x04000234 RID: 564
			Array,
			// Token: 0x04000235 RID: 565
			ConstructorStart,
			// Token: 0x04000236 RID: 566
			Constructor,
			// Token: 0x04000237 RID: 567
			Bytes,
			// Token: 0x04000238 RID: 568
			Closed,
			// Token: 0x04000239 RID: 569
			Error
		}
	}
}
