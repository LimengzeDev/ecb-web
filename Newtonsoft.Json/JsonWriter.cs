using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json
{
	// Token: 0x02000011 RID: 17
	public abstract class JsonWriter : IDisposable
	{
		// Token: 0x0600008D RID: 141 RVA: 0x00004460 File Offset: 0x00002660
		internal static JsonWriter.State[][] BuildStateArray()
		{
			List<JsonWriter.State[]> list = JsonWriter.StateArrayTempate.ToList<JsonWriter.State[]>();
			JsonWriter.State[] item = JsonWriter.StateArrayTempate[0];
			JsonWriter.State[] item2 = JsonWriter.StateArrayTempate[7];
			foreach (object obj in EnumUtils.GetValues(typeof(JsonToken)))
			{
				JsonToken jsonToken = (JsonToken)obj;
				if (list.Count <= (int)jsonToken)
				{
					switch (jsonToken)
					{
					case JsonToken.Integer:
					case JsonToken.Float:
					case JsonToken.String:
					case JsonToken.Boolean:
					case JsonToken.Null:
					case JsonToken.Undefined:
					case JsonToken.Date:
					case JsonToken.Bytes:
						list.Add(item2);
						continue;
					}
					list.Add(item);
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00004530 File Offset: 0x00002730
		static JsonWriter()
		{
			JsonWriter.StateArray = JsonWriter.BuildStateArray();
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600008F RID: 143 RVA: 0x0000474E File Offset: 0x0000294E
		// (set) Token: 0x06000090 RID: 144 RVA: 0x00004756 File Offset: 0x00002956
		public bool CloseOutput { get; set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00004760 File Offset: 0x00002960
		protected internal int Top
		{
			get
			{
				int num = this._stack.Count;
				if (this.Peek() != JsonContainerType.None)
				{
					num++;
				}
				return num;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00004788 File Offset: 0x00002988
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
				default:
					throw JsonWriterException.Create(this, "Invalid state: " + this._currentState, null);
				}
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000093 RID: 147 RVA: 0x000047F6 File Offset: 0x000029F6
		internal string ContainerPath
		{
			get
			{
				if (this._currentPosition.Type == JsonContainerType.None)
				{
					return string.Empty;
				}
				return JsonPosition.BuildPath(this._stack);
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00004818 File Offset: 0x00002A18
		public string Path
		{
			get
			{
				if (this._currentPosition.Type == JsonContainerType.None)
				{
					return string.Empty;
				}
				bool flag = this._currentState != JsonWriter.State.ArrayStart && this._currentState != JsonWriter.State.ConstructorStart && this._currentState != JsonWriter.State.ObjectStart;
				IEnumerable<JsonPosition> positions = (!flag) ? this._stack : this._stack.Concat(new JsonPosition[]
				{
					this._currentPosition
				});
				return JsonPosition.BuildPath(positions);
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00004891 File Offset: 0x00002A91
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00004899 File Offset: 0x00002A99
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

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000097 RID: 151 RVA: 0x000048A2 File Offset: 0x00002AA2
		// (set) Token: 0x06000098 RID: 152 RVA: 0x000048AA File Offset: 0x00002AAA
		public DateFormatHandling DateFormatHandling
		{
			get
			{
				return this._dateFormatHandling;
			}
			set
			{
				this._dateFormatHandling = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000099 RID: 153 RVA: 0x000048B3 File Offset: 0x00002AB3
		// (set) Token: 0x0600009A RID: 154 RVA: 0x000048BB File Offset: 0x00002ABB
		public DateTimeZoneHandling DateTimeZoneHandling
		{
			get
			{
				return this._dateTimeZoneHandling;
			}
			set
			{
				this._dateTimeZoneHandling = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600009B RID: 155 RVA: 0x000048C4 File Offset: 0x00002AC4
		// (set) Token: 0x0600009C RID: 156 RVA: 0x000048CC File Offset: 0x00002ACC
		public StringEscapeHandling StringEscapeHandling
		{
			get
			{
				return this._stringEscapeHandling;
			}
			set
			{
				this._stringEscapeHandling = value;
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000048D5 File Offset: 0x00002AD5
		protected JsonWriter()
		{
			this._stack = new List<JsonPosition>(4);
			this._currentState = JsonWriter.State.Start;
			this._formatting = Formatting.None;
			this._dateTimeZoneHandling = DateTimeZoneHandling.RoundtripKind;
			this.CloseOutput = true;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004905 File Offset: 0x00002B05
		internal void UpdateScopeWithFinishedValue()
		{
			if (this._currentPosition.HasIndex)
			{
				this._currentPosition.Position = this._currentPosition.Position + 1;
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004927 File Offset: 0x00002B27
		private void Push(JsonContainerType value)
		{
			if (this._currentPosition.Type != JsonContainerType.None)
			{
				this._stack.Add(this._currentPosition);
			}
			this._currentPosition = new JsonPosition(value);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004954 File Offset: 0x00002B54
		private JsonContainerType Pop()
		{
			JsonPosition currentPosition = this._currentPosition;
			if (this._stack.Count > 0)
			{
				this._currentPosition = this._stack[this._stack.Count - 1];
				this._stack.RemoveAt(this._stack.Count - 1);
			}
			else
			{
				this._currentPosition = default(JsonPosition);
			}
			return currentPosition.Type;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000049C1 File Offset: 0x00002BC1
		private JsonContainerType Peek()
		{
			return this._currentPosition.Type;
		}

		// Token: 0x060000A2 RID: 162
		public abstract void Flush();

		// Token: 0x060000A3 RID: 163 RVA: 0x000049CE File Offset: 0x00002BCE
		public virtual void Close()
		{
			this.AutoCompleteAll();
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000049D6 File Offset: 0x00002BD6
		public virtual void WriteStartObject()
		{
			this.InternalWriteStart(JsonToken.StartObject, JsonContainerType.Object);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000049E0 File Offset: 0x00002BE0
		internal void InternalWriteStart(JsonToken token, JsonContainerType container)
		{
			this.UpdateScopeWithFinishedValue();
			this.AutoComplete(token);
			this.Push(container);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000049F6 File Offset: 0x00002BF6
		public virtual void WriteEndObject()
		{
			this.InternalWriteEnd(JsonContainerType.Object);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000049FF File Offset: 0x00002BFF
		public virtual void WriteStartArray()
		{
			this.InternalWriteStart(JsonToken.StartArray, JsonContainerType.Array);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00004A09 File Offset: 0x00002C09
		public virtual void WriteEndArray()
		{
			this.InternalWriteEnd(JsonContainerType.Array);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00004A12 File Offset: 0x00002C12
		public virtual void WriteStartConstructor(string name)
		{
			this.InternalWriteStart(JsonToken.StartConstructor, JsonContainerType.Constructor);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00004A1C File Offset: 0x00002C1C
		public virtual void WriteEndConstructor()
		{
			this.InternalWriteEnd(JsonContainerType.Constructor);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00004A25 File Offset: 0x00002C25
		internal void InternalWriteEnd(JsonContainerType container)
		{
			this.AutoCompleteClose(container);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00004A2E File Offset: 0x00002C2E
		public virtual void WritePropertyName(string name)
		{
			this.InternalWritePropertyName(name);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00004A37 File Offset: 0x00002C37
		internal void InternalWritePropertyName(string name)
		{
			this._currentPosition.PropertyName = name;
			this.AutoComplete(JsonToken.PropertyName);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00004A4C File Offset: 0x00002C4C
		public virtual void WriteEnd()
		{
			this.WriteEnd(this.Peek());
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00004A5C File Offset: 0x00002C5C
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

		// Token: 0x060000B0 RID: 176 RVA: 0x00004AA8 File Offset: 0x00002CA8
		internal void WriteToken(JsonReader reader, int initialDepth)
		{
			for (;;)
			{
				switch (reader.TokenType)
				{
				case JsonToken.None:
					goto IL_252;
				case JsonToken.StartObject:
					this.WriteStartObject();
					goto IL_252;
				case JsonToken.StartArray:
					this.WriteStartArray();
					goto IL_252;
				case JsonToken.StartConstructor:
				{
					string a = reader.Value.ToString();
					if (string.Equals(a, "Date", StringComparison.Ordinal))
					{
						this.WriteConstructorDate(reader);
						goto IL_252;
					}
					this.WriteStartConstructor(reader.Value.ToString());
					goto IL_252;
				}
				case JsonToken.PropertyName:
					this.WritePropertyName(reader.Value.ToString());
					goto IL_252;
				case JsonToken.Comment:
					this.WriteComment((reader.Value != null) ? reader.Value.ToString() : null);
					goto IL_252;
				case JsonToken.Raw:
					this.WriteRawValue((reader.Value != null) ? reader.Value.ToString() : null);
					goto IL_252;
				case JsonToken.Integer:
					this.WriteValue(Convert.ToInt64(reader.Value, CultureInfo.InvariantCulture));
					goto IL_252;
				case JsonToken.Float:
				{
					object value = reader.Value;
					if (value is decimal)
					{
						this.WriteValue((decimal)value);
						goto IL_252;
					}
					if (value is double)
					{
						this.WriteValue((double)value);
						goto IL_252;
					}
					if (value is float)
					{
						this.WriteValue((float)value);
						goto IL_252;
					}
					this.WriteValue(Convert.ToDouble(value, CultureInfo.InvariantCulture));
					goto IL_252;
				}
				case JsonToken.String:
					this.WriteValue(reader.Value.ToString());
					goto IL_252;
				case JsonToken.Boolean:
					this.WriteValue(Convert.ToBoolean(reader.Value, CultureInfo.InvariantCulture));
					goto IL_252;
				case JsonToken.Null:
					this.WriteNull();
					goto IL_252;
				case JsonToken.Undefined:
					this.WriteUndefined();
					goto IL_252;
				case JsonToken.EndObject:
					this.WriteEndObject();
					goto IL_252;
				case JsonToken.EndArray:
					this.WriteEndArray();
					goto IL_252;
				case JsonToken.EndConstructor:
					this.WriteEndConstructor();
					goto IL_252;
				case JsonToken.Date:
					if (reader.Value is DateTimeOffset)
					{
						this.WriteValue((DateTimeOffset)reader.Value);
						goto IL_252;
					}
					this.WriteValue(Convert.ToDateTime(reader.Value, CultureInfo.InvariantCulture));
					goto IL_252;
				case JsonToken.Bytes:
					this.WriteValue((byte[])reader.Value);
					goto IL_252;
				}
				break;
				IL_252:
				if (initialDepth - 1 >= reader.Depth - (this.IsEndToken(reader.TokenType) ? 1 : 0) || !reader.Read())
				{
					return;
				}
			}
			throw MiscellaneousUtils.CreateArgumentOutOfRangeException("TokenType", reader.TokenType, "Unexpected token type.");
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00004D30 File Offset: 0x00002F30
		private void WriteConstructorDate(JsonReader reader)
		{
			if (!reader.Read())
			{
				throw JsonWriterException.Create(this, "Unexpected end when reading date constructor.", null);
			}
			if (reader.TokenType != JsonToken.Integer)
			{
				throw JsonWriterException.Create(this, "Unexpected token when reading date constructor. Expected Integer, got " + reader.TokenType, null);
			}
			long javaScriptTicks = (long)reader.Value;
			DateTime value = JsonConvert.ConvertJavaScriptTicksToDateTime(javaScriptTicks);
			if (!reader.Read())
			{
				throw JsonWriterException.Create(this, "Unexpected end when reading date constructor.", null);
			}
			if (reader.TokenType != JsonToken.EndConstructor)
			{
				throw JsonWriterException.Create(this, "Unexpected token when reading date constructor. Expected EndConstructor, got " + reader.TokenType, null);
			}
			this.WriteValue(value);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00004DD0 File Offset: 0x00002FD0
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

		// Token: 0x060000B3 RID: 179 RVA: 0x00004DFC File Offset: 0x00002FFC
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

		// Token: 0x060000B4 RID: 180 RVA: 0x00004E24 File Offset: 0x00003024
		private void WriteEnd(JsonContainerType type)
		{
			switch (type)
			{
			case JsonContainerType.Object:
				this.WriteEndObject();
				return;
			case JsonContainerType.Array:
				this.WriteEndArray();
				return;
			case JsonContainerType.Constructor:
				this.WriteEndConstructor();
				return;
			default:
				throw JsonWriterException.Create(this, "Unexpected type when writing end: " + type, null);
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00004E75 File Offset: 0x00003075
		private void AutoCompleteAll()
		{
			while (this.Top > 0)
			{
				this.WriteEnd();
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00004E88 File Offset: 0x00003088
		private JsonToken GetCloseTokenForType(JsonContainerType type)
		{
			switch (type)
			{
			case JsonContainerType.Object:
				return JsonToken.EndObject;
			case JsonContainerType.Array:
				return JsonToken.EndArray;
			case JsonContainerType.Constructor:
				return JsonToken.EndConstructor;
			default:
				throw JsonWriterException.Create(this, "No close token for type: " + type, null);
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00004ED0 File Offset: 0x000030D0
		private void AutoCompleteClose(JsonContainerType type)
		{
			int num = 0;
			if (this._currentPosition.Type == type)
			{
				num = 1;
			}
			else
			{
				int num2 = this.Top - 2;
				for (int i = num2; i >= 0; i--)
				{
					int index = num2 - i;
					if (this._stack[index].Type == type)
					{
						num = i + 2;
						break;
					}
				}
			}
			if (num == 0)
			{
				throw JsonWriterException.Create(this, "No token to close.", null);
			}
			for (int j = 0; j < num; j++)
			{
				JsonToken closeTokenForType = this.GetCloseTokenForType(this.Pop());
				if (this._currentState == JsonWriter.State.Property)
				{
					this.WriteNull();
				}
				if (this._formatting == Formatting.Indented && this._currentState != JsonWriter.State.ObjectStart && this._currentState != JsonWriter.State.ArrayStart)
				{
					this.WriteIndent();
				}
				this.WriteEnd(closeTokenForType);
				JsonContainerType jsonContainerType = this.Peek();
				switch (jsonContainerType)
				{
				case JsonContainerType.None:
					this._currentState = JsonWriter.State.Start;
					break;
				case JsonContainerType.Object:
					this._currentState = JsonWriter.State.Object;
					break;
				case JsonContainerType.Array:
					this._currentState = JsonWriter.State.Array;
					break;
				case JsonContainerType.Constructor:
					this._currentState = JsonWriter.State.Array;
					break;
				default:
					throw JsonWriterException.Create(this, "Unknown JsonType: " + jsonContainerType, null);
				}
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00004FF2 File Offset: 0x000031F2
		protected virtual void WriteEnd(JsonToken token)
		{
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00004FF4 File Offset: 0x000031F4
		protected virtual void WriteIndent()
		{
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00004FF6 File Offset: 0x000031F6
		protected virtual void WriteValueDelimiter()
		{
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00004FF8 File Offset: 0x000031F8
		protected virtual void WriteIndentSpace()
		{
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00004FFC File Offset: 0x000031FC
		internal void AutoComplete(JsonToken tokenBeingWritten)
		{
			JsonWriter.State state = JsonWriter.StateArray[(int)tokenBeingWritten][(int)this._currentState];
			if (state == JsonWriter.State.Error)
			{
				throw JsonWriterException.Create(this, "Token {0} in state {1} would result in an invalid JSON object.".FormatWith(CultureInfo.InvariantCulture, tokenBeingWritten.ToString(), this._currentState.ToString()), null);
			}
			if ((this._currentState == JsonWriter.State.Object || this._currentState == JsonWriter.State.Array || this._currentState == JsonWriter.State.Constructor) && tokenBeingWritten != JsonToken.Comment)
			{
				this.WriteValueDelimiter();
			}
			if (this._formatting == Formatting.Indented)
			{
				if (this._currentState == JsonWriter.State.Property)
				{
					this.WriteIndentSpace();
				}
				if (this._currentState == JsonWriter.State.Array || this._currentState == JsonWriter.State.ArrayStart || this._currentState == JsonWriter.State.Constructor || this._currentState == JsonWriter.State.ConstructorStart || (tokenBeingWritten == JsonToken.PropertyName && this._currentState != JsonWriter.State.Start))
				{
					this.WriteIndent();
				}
			}
			this._currentState = state;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x000050C9 File Offset: 0x000032C9
		public virtual void WriteNull()
		{
			this.InternalWriteNull();
		}

		// Token: 0x060000BE RID: 190 RVA: 0x000050D1 File Offset: 0x000032D1
		internal void InternalWriteNull()
		{
			this.UpdateScopeWithFinishedValue();
			this.AutoComplete(JsonToken.Null);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x000050E1 File Offset: 0x000032E1
		public virtual void WriteUndefined()
		{
			this.InternalWriteUndefined();
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x000050E9 File Offset: 0x000032E9
		internal void InternalWriteUndefined()
		{
			this.UpdateScopeWithFinishedValue();
			this.AutoComplete(JsonToken.Undefined);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000050F9 File Offset: 0x000032F9
		public virtual void WriteRaw(string json)
		{
			this.InternalWriteRaw();
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00005101 File Offset: 0x00003301
		internal void InternalWriteRaw()
		{
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00005103 File Offset: 0x00003303
		public virtual void WriteRawValue(string json)
		{
			this.UpdateScopeWithFinishedValue();
			this.AutoComplete(JsonToken.Undefined);
			this.WriteRaw(json);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000511A File Offset: 0x0000331A
		public virtual void WriteValue(string value)
		{
			this.InternalWriteValue(JsonToken.String);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00005124 File Offset: 0x00003324
		internal void InternalWriteValue(JsonToken token)
		{
			this.UpdateScopeWithFinishedValue();
			this.AutoComplete(token);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00005133 File Offset: 0x00003333
		public virtual void WriteValue(int value)
		{
			this.InternalWriteValue(JsonToken.Integer);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000513C File Offset: 0x0000333C
		[CLSCompliant(false)]
		public virtual void WriteValue(uint value)
		{
			this.InternalWriteValue(JsonToken.Integer);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00005145 File Offset: 0x00003345
		public virtual void WriteValue(long value)
		{
			this.InternalWriteValue(JsonToken.Integer);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000514E File Offset: 0x0000334E
		[CLSCompliant(false)]
		public virtual void WriteValue(ulong value)
		{
			this.InternalWriteValue(JsonToken.Integer);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00005157 File Offset: 0x00003357
		public virtual void WriteValue(float value)
		{
			this.InternalWriteValue(JsonToken.Float);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00005160 File Offset: 0x00003360
		public virtual void WriteValue(double value)
		{
			this.InternalWriteValue(JsonToken.Float);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00005169 File Offset: 0x00003369
		public virtual void WriteValue(bool value)
		{
			this.InternalWriteValue(JsonToken.Boolean);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00005173 File Offset: 0x00003373
		public virtual void WriteValue(short value)
		{
			this.InternalWriteValue(JsonToken.Integer);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000517C File Offset: 0x0000337C
		[CLSCompliant(false)]
		public virtual void WriteValue(ushort value)
		{
			this.InternalWriteValue(JsonToken.Integer);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00005185 File Offset: 0x00003385
		public virtual void WriteValue(char value)
		{
			this.InternalWriteValue(JsonToken.String);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000518F File Offset: 0x0000338F
		public virtual void WriteValue(byte value)
		{
			this.InternalWriteValue(JsonToken.Integer);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00005198 File Offset: 0x00003398
		[CLSCompliant(false)]
		public virtual void WriteValue(sbyte value)
		{
			this.InternalWriteValue(JsonToken.Integer);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x000051A1 File Offset: 0x000033A1
		public virtual void WriteValue(decimal value)
		{
			this.InternalWriteValue(JsonToken.Float);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x000051AA File Offset: 0x000033AA
		public virtual void WriteValue(DateTime value)
		{
			this.InternalWriteValue(JsonToken.Date);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x000051B4 File Offset: 0x000033B4
		public virtual void WriteValue(DateTimeOffset value)
		{
			this.InternalWriteValue(JsonToken.Date);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x000051BE File Offset: 0x000033BE
		public virtual void WriteValue(Guid value)
		{
			this.InternalWriteValue(JsonToken.String);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x000051C8 File Offset: 0x000033C8
		public virtual void WriteValue(TimeSpan value)
		{
			this.InternalWriteValue(JsonToken.String);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x000051D2 File Offset: 0x000033D2
		public virtual void WriteValue(int? value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000051F1 File Offset: 0x000033F1
		[CLSCompliant(false)]
		public virtual void WriteValue(uint? value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00005210 File Offset: 0x00003410
		public virtual void WriteValue(long? value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000522F File Offset: 0x0000342F
		[CLSCompliant(false)]
		public virtual void WriteValue(ulong? value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000524E File Offset: 0x0000344E
		public virtual void WriteValue(float? value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000526D File Offset: 0x0000346D
		public virtual void WriteValue(double? value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000528C File Offset: 0x0000348C
		public virtual void WriteValue(bool? value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000052AC File Offset: 0x000034AC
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

		// Token: 0x060000DF RID: 223 RVA: 0x000052FC File Offset: 0x000034FC
		[CLSCompliant(false)]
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

		// Token: 0x060000E0 RID: 224 RVA: 0x0000534C File Offset: 0x0000354C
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

		// Token: 0x060000E1 RID: 225 RVA: 0x0000539C File Offset: 0x0000359C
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

		// Token: 0x060000E2 RID: 226 RVA: 0x000053EC File Offset: 0x000035EC
		[CLSCompliant(false)]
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

		// Token: 0x060000E3 RID: 227 RVA: 0x00005439 File Offset: 0x00003639
		public virtual void WriteValue(decimal? value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00005458 File Offset: 0x00003658
		public virtual void WriteValue(DateTime? value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00005477 File Offset: 0x00003677
		public virtual void WriteValue(DateTimeOffset? value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00005496 File Offset: 0x00003696
		public virtual void WriteValue(Guid? value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x000054B5 File Offset: 0x000036B5
		public virtual void WriteValue(TimeSpan? value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.WriteValue(value.Value);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000054D4 File Offset: 0x000036D4
		public virtual void WriteValue(byte[] value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.InternalWriteValue(JsonToken.Bytes);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000054E8 File Offset: 0x000036E8
		public virtual void WriteValue(Uri value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			this.InternalWriteValue(JsonToken.String);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00005504 File Offset: 0x00003704
		public virtual void WriteValue(object value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			if (ConvertUtils.IsConvertible(value))
			{
				IConvertible convertible = ConvertUtils.ToConvertible(value);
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
			else
			{
				if (value is DateTimeOffset)
				{
					this.WriteValue((DateTimeOffset)value);
					return;
				}
				if (value is byte[])
				{
					this.WriteValue((byte[])value);
					return;
				}
				if (value is Guid)
				{
					this.WriteValue((Guid)value);
					return;
				}
				if (value is Uri)
				{
					this.WriteValue((Uri)value);
					return;
				}
				if (value is TimeSpan)
				{
					this.WriteValue((TimeSpan)value);
					return;
				}
			}
			throw JsonWriterException.Create(this, "Unsupported type: {0}. Use the JsonSerializer class to get the object's JSON representation.".FormatWith(CultureInfo.InvariantCulture, value.GetType()), null);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000571F File Offset: 0x0000391F
		public virtual void WriteComment(string text)
		{
			this.InternalWriteComment();
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00005727 File Offset: 0x00003927
		internal void InternalWriteComment()
		{
			this.AutoComplete(JsonToken.Comment);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00005730 File Offset: 0x00003930
		public virtual void WriteWhitespace(string ws)
		{
			this.InternalWriteWhitespace(ws);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00005739 File Offset: 0x00003939
		internal void InternalWriteWhitespace(string ws)
		{
			if (ws != null && !StringUtils.IsWhiteSpace(ws))
			{
				throw JsonWriterException.Create(this, "Only white space characters should be used.", null);
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00005753 File Offset: 0x00003953
		void IDisposable.Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000575C File Offset: 0x0000395C
		private void Dispose(bool disposing)
		{
			if (this._currentState != JsonWriter.State.Closed)
			{
				this.Close();
			}
		}

		// Token: 0x04000064 RID: 100
		private static readonly JsonWriter.State[][] StateArray;

		// Token: 0x04000065 RID: 101
		internal static readonly JsonWriter.State[][] StateArrayTempate = new JsonWriter.State[][]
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

		// Token: 0x04000066 RID: 102
		private readonly List<JsonPosition> _stack;

		// Token: 0x04000067 RID: 103
		private JsonPosition _currentPosition;

		// Token: 0x04000068 RID: 104
		private JsonWriter.State _currentState;

		// Token: 0x04000069 RID: 105
		private Formatting _formatting;

		// Token: 0x0400006A RID: 106
		private DateFormatHandling _dateFormatHandling;

		// Token: 0x0400006B RID: 107
		private DateTimeZoneHandling _dateTimeZoneHandling;

		// Token: 0x0400006C RID: 108
		private StringEscapeHandling _stringEscapeHandling;

		// Token: 0x02000012 RID: 18
		internal enum State
		{
			// Token: 0x0400006F RID: 111
			Start,
			// Token: 0x04000070 RID: 112
			Property,
			// Token: 0x04000071 RID: 113
			ObjectStart,
			// Token: 0x04000072 RID: 114
			Object,
			// Token: 0x04000073 RID: 115
			ArrayStart,
			// Token: 0x04000074 RID: 116
			Array,
			// Token: 0x04000075 RID: 117
			ConstructorStart,
			// Token: 0x04000076 RID: 118
			Constructor,
			// Token: 0x04000077 RID: 119
			Closed,
			// Token: 0x04000078 RID: 120
			Error
		}
	}
}
