using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json
{
	// Token: 0x02000004 RID: 4
	public abstract class JsonReader : IDisposable
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002839 File Offset: 0x00000A39
		protected JsonReader.State CurrentState
		{
			get
			{
				return this._currentState;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002841 File Offset: 0x00000A41
		// (set) Token: 0x06000010 RID: 16 RVA: 0x00002849 File Offset: 0x00000A49
		public bool CloseInput { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00002852 File Offset: 0x00000A52
		// (set) Token: 0x06000012 RID: 18 RVA: 0x0000285A File Offset: 0x00000A5A
		public virtual char QuoteChar
		{
			get
			{
				return this._quoteChar;
			}
			protected internal set
			{
				this._quoteChar = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002863 File Offset: 0x00000A63
		// (set) Token: 0x06000014 RID: 20 RVA: 0x0000286B File Offset: 0x00000A6B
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

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002874 File Offset: 0x00000A74
		// (set) Token: 0x06000016 RID: 22 RVA: 0x0000287C File Offset: 0x00000A7C
		public DateParseHandling DateParseHandling
		{
			get
			{
				return this._dateParseHandling;
			}
			set
			{
				this._dateParseHandling = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002885 File Offset: 0x00000A85
		// (set) Token: 0x06000018 RID: 24 RVA: 0x00002890 File Offset: 0x00000A90
		public int? MaxDepth
		{
			get
			{
				return this._maxDepth;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentException("Value must be positive.", "value");
				}
				this._maxDepth = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000019 RID: 25 RVA: 0x000028CC File Offset: 0x00000ACC
		public virtual JsonToken TokenType
		{
			get
			{
				return this._tokenType;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000028D4 File Offset: 0x00000AD4
		public virtual object Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001B RID: 27 RVA: 0x000028DC File Offset: 0x00000ADC
		public virtual Type ValueType
		{
			get
			{
				if (this._value == null)
				{
					return null;
				}
				return this._value.GetType();
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000028F4 File Offset: 0x00000AF4
		public virtual int Depth
		{
			get
			{
				int count = this._stack.Count;
				if (JsonReader.IsStartToken(this.TokenType) || this._currentPosition.Type == JsonContainerType.None)
				{
					return count;
				}
				return count + 1;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001D RID: 29 RVA: 0x0000292C File Offset: 0x00000B2C
		public virtual string Path
		{
			get
			{
				if (this._currentPosition.Type == JsonContainerType.None)
				{
					return string.Empty;
				}
				bool flag = this._currentState != JsonReader.State.ArrayStart && this._currentState != JsonReader.State.ConstructorStart && this._currentState != JsonReader.State.ObjectStart;
				IEnumerable<JsonPosition> positions = (!flag) ? this._stack : this._stack.Concat(new JsonPosition[]
				{
					this._currentPosition
				});
				return JsonPosition.BuildPath(positions);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001E RID: 30 RVA: 0x000029A6 File Offset: 0x00000BA6
		// (set) Token: 0x0600001F RID: 31 RVA: 0x000029B7 File Offset: 0x00000BB7
		public CultureInfo Culture
		{
			get
			{
				return this._culture ?? CultureInfo.InvariantCulture;
			}
			set
			{
				this._culture = value;
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000029C0 File Offset: 0x00000BC0
		internal JsonPosition GetPosition(int depth)
		{
			if (depth < this._stack.Count)
			{
				return this._stack[depth];
			}
			return this._currentPosition;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000029E3 File Offset: 0x00000BE3
		protected JsonReader()
		{
			this._currentState = JsonReader.State.Start;
			this._stack = new List<JsonPosition>(4);
			this._dateTimeZoneHandling = DateTimeZoneHandling.RoundtripKind;
			this._dateParseHandling = DateParseHandling.DateTime;
			this.CloseInput = true;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002A14 File Offset: 0x00000C14
		private void Push(JsonContainerType value)
		{
			this.UpdateScopeWithFinishedValue();
			if (this._currentPosition.Type == JsonContainerType.None)
			{
				this._currentPosition = new JsonPosition(value);
				return;
			}
			this._stack.Add(this._currentPosition);
			this._currentPosition = new JsonPosition(value);
			if (this._maxDepth != null && this.Depth + 1 > this._maxDepth && !this._hasExceededMaxDepth)
			{
				this._hasExceededMaxDepth = true;
				throw JsonReaderException.Create(this, "The reader's MaxDepth of {0} has been exceeded.".FormatWith(CultureInfo.InvariantCulture, this._maxDepth));
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002AC4 File Offset: 0x00000CC4
		private JsonContainerType Pop()
		{
			JsonPosition currentPosition;
			if (this._stack.Count > 0)
			{
				currentPosition = this._currentPosition;
				this._currentPosition = this._stack[this._stack.Count - 1];
				this._stack.RemoveAt(this._stack.Count - 1);
			}
			else
			{
				currentPosition = this._currentPosition;
				this._currentPosition = default(JsonPosition);
			}
			if (this._maxDepth != null && this.Depth <= this._maxDepth)
			{
				this._hasExceededMaxDepth = false;
			}
			return currentPosition.Type;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002B70 File Offset: 0x00000D70
		private JsonContainerType Peek()
		{
			return this._currentPosition.Type;
		}

		// Token: 0x06000025 RID: 37
		public abstract bool Read();

		// Token: 0x06000026 RID: 38
		public abstract int? ReadAsInt32();

		// Token: 0x06000027 RID: 39
		public abstract string ReadAsString();

		// Token: 0x06000028 RID: 40
		public abstract byte[] ReadAsBytes();

		// Token: 0x06000029 RID: 41
		public abstract decimal? ReadAsDecimal();

		// Token: 0x0600002A RID: 42
		public abstract DateTime? ReadAsDateTime();

		// Token: 0x0600002B RID: 43
		public abstract DateTimeOffset? ReadAsDateTimeOffset();

		// Token: 0x0600002C RID: 44 RVA: 0x00002B7D File Offset: 0x00000D7D
		internal virtual bool ReadInternal()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002B84 File Offset: 0x00000D84
		internal DateTimeOffset? ReadAsDateTimeOffsetInternal()
		{
			this._readType = ReadType.ReadAsDateTimeOffset;
			while (this.ReadInternal())
			{
				if (this.TokenType != JsonToken.Comment)
				{
					if (this.TokenType == JsonToken.Date)
					{
						if (this.Value is DateTime)
						{
							this.SetToken(JsonToken.Date, new DateTimeOffset((DateTime)this.Value));
						}
						return new DateTimeOffset?((DateTimeOffset)this.Value);
					}
					if (this.TokenType == JsonToken.Null)
					{
						return null;
					}
					if (this.TokenType == JsonToken.String)
					{
						string text = (string)this.Value;
						if (string.IsNullOrEmpty(text))
						{
							this.SetToken(JsonToken.Null);
							return null;
						}
						DateTimeOffset dateTimeOffset;
						if (DateTimeOffset.TryParse(text, this.Culture, DateTimeStyles.RoundtripKind, out dateTimeOffset))
						{
							this.SetToken(JsonToken.Date, dateTimeOffset);
							return new DateTimeOffset?(dateTimeOffset);
						}
						throw JsonReaderException.Create(this, "Could not convert string to DateTimeOffset: {0}.".FormatWith(CultureInfo.InvariantCulture, this.Value));
					}
					else
					{
						if (this.TokenType == JsonToken.EndArray)
						{
							return null;
						}
						throw JsonReaderException.Create(this, "Error reading date. Unexpected token: {0}.".FormatWith(CultureInfo.InvariantCulture, this.TokenType));
					}
				}
			}
			this.SetToken(JsonToken.None);
			return null;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002CC0 File Offset: 0x00000EC0
		internal byte[] ReadAsBytesInternal()
		{
			this._readType = ReadType.ReadAsBytes;
			while (this.ReadInternal())
			{
				if (this.TokenType != JsonToken.Comment)
				{
					if (this.IsWrappedInTypeObject())
					{
						byte[] array = this.ReadAsBytes();
						this.ReadInternal();
						this.SetToken(JsonToken.Bytes, array);
						return array;
					}
					if (this.TokenType == JsonToken.String)
					{
						string text = (string)this.Value;
						byte[] value = (text.Length == 0) ? new byte[0] : Convert.FromBase64String(text);
						this.SetToken(JsonToken.Bytes, value);
					}
					if (this.TokenType == JsonToken.Null)
					{
						return null;
					}
					if (this.TokenType == JsonToken.Bytes)
					{
						return (byte[])this.Value;
					}
					if (this.TokenType == JsonToken.StartArray)
					{
						List<byte> list = new List<byte>();
						while (this.ReadInternal())
						{
							JsonToken tokenType = this.TokenType;
							switch (tokenType)
							{
							case JsonToken.Comment:
								continue;
							case JsonToken.Raw:
								break;
							case JsonToken.Integer:
								list.Add(Convert.ToByte(this.Value, CultureInfo.InvariantCulture));
								continue;
							default:
								if (tokenType == JsonToken.EndArray)
								{
									byte[] array2 = list.ToArray();
									this.SetToken(JsonToken.Bytes, array2);
									return array2;
								}
								break;
							}
							throw JsonReaderException.Create(this, "Unexpected token when reading bytes: {0}.".FormatWith(CultureInfo.InvariantCulture, this.TokenType));
						}
						throw JsonReaderException.Create(this, "Unexpected end when reading bytes.");
					}
					if (this.TokenType == JsonToken.EndArray)
					{
						return null;
					}
					throw JsonReaderException.Create(this, "Error reading bytes. Unexpected token: {0}.".FormatWith(CultureInfo.InvariantCulture, this.TokenType));
				}
			}
			this.SetToken(JsonToken.None);
			return null;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002E30 File Offset: 0x00001030
		internal decimal? ReadAsDecimalInternal()
		{
			this._readType = ReadType.ReadAsDecimal;
			while (this.ReadInternal())
			{
				if (this.TokenType != JsonToken.Comment)
				{
					if (this.TokenType == JsonToken.Integer || this.TokenType == JsonToken.Float)
					{
						if (!(this.Value is decimal))
						{
							this.SetToken(JsonToken.Float, Convert.ToDecimal(this.Value, CultureInfo.InvariantCulture));
						}
						return new decimal?((decimal)this.Value);
					}
					if (this.TokenType == JsonToken.Null)
					{
						return null;
					}
					if (this.TokenType == JsonToken.String)
					{
						string text = (string)this.Value;
						if (string.IsNullOrEmpty(text))
						{
							this.SetToken(JsonToken.Null);
							return null;
						}
						decimal num;
						if (decimal.TryParse(text, NumberStyles.Number, this.Culture, out num))
						{
							this.SetToken(JsonToken.Float, num);
							return new decimal?(num);
						}
						throw JsonReaderException.Create(this, "Could not convert string to decimal: {0}.".FormatWith(CultureInfo.InvariantCulture, this.Value));
					}
					else
					{
						if (this.TokenType == JsonToken.EndArray)
						{
							return null;
						}
						throw JsonReaderException.Create(this, "Error reading decimal. Unexpected token: {0}.".FormatWith(CultureInfo.InvariantCulture, this.TokenType));
					}
				}
			}
			this.SetToken(JsonToken.None);
			return null;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002F70 File Offset: 0x00001170
		internal int? ReadAsInt32Internal()
		{
			this._readType = ReadType.ReadAsInt32;
			while (this.ReadInternal())
			{
				if (this.TokenType != JsonToken.Comment)
				{
					if (this.TokenType == JsonToken.Integer || this.TokenType == JsonToken.Float)
					{
						if (!(this.Value is int))
						{
							this.SetToken(JsonToken.Integer, Convert.ToInt32(this.Value, CultureInfo.InvariantCulture));
						}
						return new int?((int)this.Value);
					}
					if (this.TokenType == JsonToken.Null)
					{
						return null;
					}
					if (this.TokenType == JsonToken.String)
					{
						string text = (string)this.Value;
						if (string.IsNullOrEmpty(text))
						{
							this.SetToken(JsonToken.Null);
							return null;
						}
						int num;
						if (int.TryParse(text, NumberStyles.Integer, this.Culture, out num))
						{
							this.SetToken(JsonToken.Integer, num);
							return new int?(num);
						}
						throw JsonReaderException.Create(this, "Could not convert string to integer: {0}.".FormatWith(CultureInfo.InvariantCulture, this.Value));
					}
					else
					{
						if (this.TokenType == JsonToken.EndArray)
						{
							return null;
						}
						throw JsonReaderException.Create(this, "Error reading integer. Unexpected token: {0}.".FormatWith(CultureInfo.InvariantCulture, this.TokenType));
					}
				}
			}
			this.SetToken(JsonToken.None);
			return null;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000030B0 File Offset: 0x000012B0
		internal string ReadAsStringInternal()
		{
			this._readType = ReadType.ReadAsString;
			while (this.ReadInternal())
			{
				if (this.TokenType != JsonToken.Comment)
				{
					if (this.TokenType == JsonToken.String)
					{
						return (string)this.Value;
					}
					if (this.TokenType == JsonToken.Null)
					{
						return null;
					}
					if (JsonReader.IsPrimitiveToken(this.TokenType) && this.Value != null)
					{
						string text;
						if (ConvertUtils.IsConvertible(this.Value))
						{
							text = ConvertUtils.ToConvertible(this.Value).ToString(this.Culture);
						}
						else if (this.Value is IFormattable)
						{
							text = ((IFormattable)this.Value).ToString(null, this.Culture);
						}
						else
						{
							text = this.Value.ToString();
						}
						this.SetToken(JsonToken.String, text);
						return text;
					}
					if (this.TokenType == JsonToken.EndArray)
					{
						return null;
					}
					throw JsonReaderException.Create(this, "Error reading string. Unexpected token: {0}.".FormatWith(CultureInfo.InvariantCulture, this.TokenType));
				}
			}
			this.SetToken(JsonToken.None);
			return null;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000031A8 File Offset: 0x000013A8
		internal DateTime? ReadAsDateTimeInternal()
		{
			this._readType = ReadType.ReadAsDateTime;
			while (this.ReadInternal())
			{
				if (this.TokenType != JsonToken.Comment)
				{
					if (this.TokenType == JsonToken.Date)
					{
						return new DateTime?((DateTime)this.Value);
					}
					if (this.TokenType == JsonToken.Null)
					{
						return null;
					}
					if (this.TokenType == JsonToken.String)
					{
						string text = (string)this.Value;
						if (string.IsNullOrEmpty(text))
						{
							this.SetToken(JsonToken.Null);
							return null;
						}
						DateTime dateTime;
						if (DateTime.TryParse(text, this.Culture, DateTimeStyles.RoundtripKind, out dateTime))
						{
							dateTime = JsonConvert.EnsureDateTime(dateTime, this.DateTimeZoneHandling);
							this.SetToken(JsonToken.Date, dateTime);
							return new DateTime?(dateTime);
						}
						throw JsonReaderException.Create(this, "Could not convert string to DateTime: {0}.".FormatWith(CultureInfo.InvariantCulture, this.Value));
					}
					else
					{
						if (this.TokenType == JsonToken.EndArray)
						{
							return null;
						}
						throw JsonReaderException.Create(this, "Error reading date. Unexpected token: {0}.".FormatWith(CultureInfo.InvariantCulture, this.TokenType));
					}
				}
			}
			this.SetToken(JsonToken.None);
			return null;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000032C8 File Offset: 0x000014C8
		private bool IsWrappedInTypeObject()
		{
			this._readType = ReadType.Read;
			if (this.TokenType != JsonToken.StartObject)
			{
				return false;
			}
			if (!this.ReadInternal())
			{
				throw JsonReaderException.Create(this, "Unexpected end when reading bytes.");
			}
			if (this.Value.ToString() == "$type")
			{
				this.ReadInternal();
				if (this.Value != null && this.Value.ToString().StartsWith("System.Byte[]"))
				{
					this.ReadInternal();
					if (this.Value.ToString() == "$value")
					{
						return true;
					}
				}
			}
			throw JsonReaderException.Create(this, "Error reading bytes. Unexpected token: {0}.".FormatWith(CultureInfo.InvariantCulture, JsonToken.StartObject));
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00003378 File Offset: 0x00001578
		public void Skip()
		{
			if (this.TokenType == JsonToken.PropertyName)
			{
				this.Read();
			}
			if (JsonReader.IsStartToken(this.TokenType))
			{
				int depth = this.Depth;
				while (this.Read() && depth < this.Depth)
				{
				}
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000033BA File Offset: 0x000015BA
		protected void SetToken(JsonToken newToken)
		{
			this.SetToken(newToken, null);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000033C4 File Offset: 0x000015C4
		protected void SetToken(JsonToken newToken, object value)
		{
			this._tokenType = newToken;
			this._value = value;
			switch (newToken)
			{
			case JsonToken.StartObject:
				this._currentState = JsonReader.State.ObjectStart;
				this.Push(JsonContainerType.Object);
				return;
			case JsonToken.StartArray:
				this._currentState = JsonReader.State.ArrayStart;
				this.Push(JsonContainerType.Array);
				return;
			case JsonToken.StartConstructor:
				this._currentState = JsonReader.State.ConstructorStart;
				this.Push(JsonContainerType.Constructor);
				return;
			case JsonToken.PropertyName:
				this._currentState = JsonReader.State.Property;
				this._currentPosition.PropertyName = (string)value;
				return;
			case JsonToken.Comment:
				break;
			case JsonToken.Raw:
			case JsonToken.Integer:
			case JsonToken.Float:
			case JsonToken.String:
			case JsonToken.Boolean:
			case JsonToken.Null:
			case JsonToken.Undefined:
			case JsonToken.Date:
			case JsonToken.Bytes:
				this._currentState = ((this.Peek() != JsonContainerType.None) ? JsonReader.State.PostValue : JsonReader.State.Finished);
				this.UpdateScopeWithFinishedValue();
				break;
			case JsonToken.EndObject:
				this.ValidateEnd(JsonToken.EndObject);
				return;
			case JsonToken.EndArray:
				this.ValidateEnd(JsonToken.EndArray);
				return;
			case JsonToken.EndConstructor:
				this.ValidateEnd(JsonToken.EndConstructor);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000034A9 File Offset: 0x000016A9
		private void UpdateScopeWithFinishedValue()
		{
			if (this._currentPosition.HasIndex)
			{
				this._currentPosition.Position = this._currentPosition.Position + 1;
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000034CC File Offset: 0x000016CC
		private void ValidateEnd(JsonToken endToken)
		{
			JsonContainerType jsonContainerType = this.Pop();
			if (this.GetTypeForCloseToken(endToken) != jsonContainerType)
			{
				throw JsonReaderException.Create(this, "JsonToken {0} is not valid for closing JsonType {1}.".FormatWith(CultureInfo.InvariantCulture, endToken, jsonContainerType));
			}
			this._currentState = ((this.Peek() != JsonContainerType.None) ? JsonReader.State.PostValue : JsonReader.State.Finished);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003520 File Offset: 0x00001720
		protected void SetStateBasedOnCurrent()
		{
			JsonContainerType jsonContainerType = this.Peek();
			switch (jsonContainerType)
			{
			case JsonContainerType.None:
				this._currentState = JsonReader.State.Finished;
				return;
			case JsonContainerType.Object:
				this._currentState = JsonReader.State.Object;
				return;
			case JsonContainerType.Array:
				this._currentState = JsonReader.State.Array;
				return;
			case JsonContainerType.Constructor:
				this._currentState = JsonReader.State.Constructor;
				return;
			default:
				throw JsonReaderException.Create(this, "While setting the reader state back to current object an unexpected JsonType was encountered: {0}".FormatWith(CultureInfo.InvariantCulture, jsonContainerType));
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x0000358C File Offset: 0x0000178C
		internal static bool IsPrimitiveToken(JsonToken token)
		{
			switch (token)
			{
			case JsonToken.Integer:
			case JsonToken.Float:
			case JsonToken.String:
			case JsonToken.Boolean:
			case JsonToken.Null:
			case JsonToken.Undefined:
			case JsonToken.Date:
			case JsonToken.Bytes:
				return true;
			}
			return false;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000035D4 File Offset: 0x000017D4
		internal static bool IsStartToken(JsonToken token)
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

		// Token: 0x0600003C RID: 60 RVA: 0x000035FC File Offset: 0x000017FC
		private JsonContainerType GetTypeForCloseToken(JsonToken token)
		{
			switch (token)
			{
			case JsonToken.EndObject:
				return JsonContainerType.Object;
			case JsonToken.EndArray:
				return JsonContainerType.Array;
			case JsonToken.EndConstructor:
				return JsonContainerType.Constructor;
			default:
				throw JsonReaderException.Create(this, "Not a valid close JsonToken: {0}".FormatWith(CultureInfo.InvariantCulture, token));
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00003643 File Offset: 0x00001843
		void IDisposable.Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x0000364C File Offset: 0x0000184C
		protected virtual void Dispose(bool disposing)
		{
			if (this._currentState != JsonReader.State.Closed && disposing)
			{
				this.Close();
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003660 File Offset: 0x00001860
		public virtual void Close()
		{
			this._currentState = JsonReader.State.Closed;
			this._tokenType = JsonToken.None;
			this._value = null;
		}

		// Token: 0x0400000C RID: 12
		private JsonToken _tokenType;

		// Token: 0x0400000D RID: 13
		private object _value;

		// Token: 0x0400000E RID: 14
		private char _quoteChar;

		// Token: 0x0400000F RID: 15
		internal JsonReader.State _currentState;

		// Token: 0x04000010 RID: 16
		internal ReadType _readType;

		// Token: 0x04000011 RID: 17
		private JsonPosition _currentPosition;

		// Token: 0x04000012 RID: 18
		private CultureInfo _culture;

		// Token: 0x04000013 RID: 19
		private DateTimeZoneHandling _dateTimeZoneHandling;

		// Token: 0x04000014 RID: 20
		private int? _maxDepth;

		// Token: 0x04000015 RID: 21
		private bool _hasExceededMaxDepth;

		// Token: 0x04000016 RID: 22
		internal DateParseHandling _dateParseHandling;

		// Token: 0x04000017 RID: 23
		private readonly List<JsonPosition> _stack;

		// Token: 0x02000005 RID: 5
		protected internal enum State
		{
			// Token: 0x0400001A RID: 26
			Start,
			// Token: 0x0400001B RID: 27
			Complete,
			// Token: 0x0400001C RID: 28
			Property,
			// Token: 0x0400001D RID: 29
			ObjectStart,
			// Token: 0x0400001E RID: 30
			Object,
			// Token: 0x0400001F RID: 31
			ArrayStart,
			// Token: 0x04000020 RID: 32
			Array,
			// Token: 0x04000021 RID: 33
			Closed,
			// Token: 0x04000022 RID: 34
			PostValue,
			// Token: 0x04000023 RID: 35
			ConstructorStart,
			// Token: 0x04000024 RID: 36
			Constructor,
			// Token: 0x04000025 RID: 37
			Error,
			// Token: 0x04000026 RID: 38
			Finished
		}
	}
}
