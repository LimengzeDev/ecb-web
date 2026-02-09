using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json
{
	// Token: 0x02000003 RID: 3
	public abstract class JsonReader : IDisposable
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002048 File Offset: 0x00000248
		protected JsonReader.State CurrentState
		{
			get
			{
				return this._currentState;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000003 RID: 3 RVA: 0x00002058 File Offset: 0x00000258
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

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002064 File Offset: 0x00000264
		public virtual JsonToken TokenType
		{
			get
			{
				return this._token;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000005 RID: 5 RVA: 0x0000206C File Offset: 0x0000026C
		public virtual object Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002074 File Offset: 0x00000274
		public virtual Type ValueType
		{
			get
			{
				return this._valueType;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000007 RID: 7 RVA: 0x0000207C File Offset: 0x0000027C
		public virtual int Depth
		{
			get
			{
				int num = this._top - 1;
				if (JsonReader.IsStartToken(this.TokenType))
				{
					return num - 1;
				}
				return num;
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000020AC File Offset: 0x000002AC
		protected JsonReader()
		{
			this._currentState = JsonReader.State.Start;
			this._stack = new List<JTokenType>();
			this.Push(JTokenType.None);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000020D0 File Offset: 0x000002D0
		private void Push(JTokenType value)
		{
			this._stack.Add(value);
			this._top++;
			this._currentTypeContext = value;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000020F4 File Offset: 0x000002F4
		private JTokenType Pop()
		{
			JTokenType result = this.Peek();
			this._stack.RemoveAt(this._stack.Count - 1);
			this._top--;
			this._currentTypeContext = this._stack[this._top - 1];
			return result;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x0000214C File Offset: 0x0000034C
		private JTokenType Peek()
		{
			return this._currentTypeContext;
		}

		// Token: 0x0600000C RID: 12
		public abstract bool Read();

		// Token: 0x0600000D RID: 13
		public abstract byte[] ReadAsBytes();

		// Token: 0x0600000E RID: 14 RVA: 0x00002154 File Offset: 0x00000354
		public void Skip()
		{
			if (JsonReader.IsStartToken(this.TokenType))
			{
				int depth = this.Depth;
				while (this.Read() && depth < this.Depth)
				{
				}
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002190 File Offset: 0x00000390
		protected void SetToken(JsonToken newToken)
		{
			this.SetToken(newToken, null);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000219C File Offset: 0x0000039C
		protected virtual void SetToken(JsonToken newToken, object value)
		{
			this._token = newToken;
			switch (newToken)
			{
			case JsonToken.StartObject:
				this._currentState = JsonReader.State.ObjectStart;
				this.Push(JTokenType.Object);
				break;
			case JsonToken.StartArray:
				this._currentState = JsonReader.State.ArrayStart;
				this.Push(JTokenType.Array);
				break;
			case JsonToken.StartConstructor:
				this._currentState = JsonReader.State.ConstructorStart;
				this.Push(JTokenType.Constructor);
				break;
			case JsonToken.PropertyName:
				this._currentState = JsonReader.State.Property;
				this.Push(JTokenType.Property);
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
				this._currentState = JsonReader.State.PostValue;
				break;
			case JsonToken.EndObject:
				this.ValidateEnd(JsonToken.EndObject);
				this._currentState = JsonReader.State.PostValue;
				break;
			case JsonToken.EndArray:
				this.ValidateEnd(JsonToken.EndArray);
				this._currentState = JsonReader.State.PostValue;
				break;
			case JsonToken.EndConstructor:
				this.ValidateEnd(JsonToken.EndConstructor);
				this._currentState = JsonReader.State.PostValue;
				break;
			}
			JTokenType jtokenType = this.Peek();
			if (jtokenType == JTokenType.Property && this._currentState == JsonReader.State.PostValue)
			{
				this.Pop();
			}
			if (value != null)
			{
				this._value = value;
				this._valueType = value.GetType();
				return;
			}
			this._value = null;
			this._valueType = null;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000022E0 File Offset: 0x000004E0
		private void ValidateEnd(JsonToken endToken)
		{
			JTokenType jtokenType = this.Pop();
			if (this.GetTypeForCloseToken(endToken) != jtokenType)
			{
				throw new JsonReaderException("JsonToken {0} is not valid for closing JsonType {1}.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					endToken,
					jtokenType
				}));
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000233C File Offset: 0x0000053C
		protected void SetStateBasedOnCurrent()
		{
			JTokenType jtokenType = this.Peek();
			switch (jtokenType)
			{
			case JTokenType.None:
				this._currentState = JsonReader.State.Finished;
				return;
			case JTokenType.Object:
				this._currentState = JsonReader.State.Object;
				return;
			case JTokenType.Array:
				this._currentState = JsonReader.State.Array;
				return;
			case JTokenType.Constructor:
				this._currentState = JsonReader.State.Constructor;
				return;
			default:
				throw new JsonReaderException("While setting the reader state back to current object an unexpected JsonType was encountered: " + jtokenType);
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000023A8 File Offset: 0x000005A8
		internal static bool IsStartToken(JsonToken token)
		{
			switch (token)
			{
			case JsonToken.None:
			case JsonToken.Comment:
			case JsonToken.Raw:
			case JsonToken.Integer:
			case JsonToken.Float:
			case JsonToken.String:
			case JsonToken.Boolean:
			case JsonToken.Null:
			case JsonToken.Undefined:
			case JsonToken.EndObject:
			case JsonToken.EndArray:
			case JsonToken.EndConstructor:
			case JsonToken.Date:
			case JsonToken.Bytes:
				return false;
			case JsonToken.StartObject:
			case JsonToken.StartArray:
			case JsonToken.StartConstructor:
			case JsonToken.PropertyName:
				return true;
			default:
				throw MiscellaneousUtils.CreateArgumentOutOfRangeException("token", token, "Unexpected JsonToken value.");
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002428 File Offset: 0x00000628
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
				throw new JsonReaderException("Not a valid close JsonToken: " + token);
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002470 File Offset: 0x00000670
		void IDisposable.Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000247C File Offset: 0x0000067C
		protected virtual void Dispose(bool disposing)
		{
			if (this._currentState != JsonReader.State.Closed && disposing)
			{
				this.Close();
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002498 File Offset: 0x00000698
		public virtual void Close()
		{
			this._currentState = JsonReader.State.Closed;
			this._token = JsonToken.None;
			this._value = null;
			this._valueType = null;
		}

		// Token: 0x04000007 RID: 7
		private JsonToken _token;

		// Token: 0x04000008 RID: 8
		private object _value;

		// Token: 0x04000009 RID: 9
		private Type _valueType;

		// Token: 0x0400000A RID: 10
		private char _quoteChar;

		// Token: 0x0400000B RID: 11
		private JsonReader.State _currentState;

		// Token: 0x0400000C RID: 12
		private JTokenType _currentTypeContext;

		// Token: 0x0400000D RID: 13
		private int _top;

		// Token: 0x0400000E RID: 14
		private readonly List<JTokenType> _stack;

		// Token: 0x020000A1 RID: 161
		protected enum State
		{
			// Token: 0x04000214 RID: 532
			Start,
			// Token: 0x04000215 RID: 533
			Complete,
			// Token: 0x04000216 RID: 534
			Property,
			// Token: 0x04000217 RID: 535
			ObjectStart,
			// Token: 0x04000218 RID: 536
			Object,
			// Token: 0x04000219 RID: 537
			ArrayStart,
			// Token: 0x0400021A RID: 538
			Array,
			// Token: 0x0400021B RID: 539
			Closed,
			// Token: 0x0400021C RID: 540
			PostValue,
			// Token: 0x0400021D RID: 541
			ConstructorStart,
			// Token: 0x0400021E RID: 542
			Constructor,
			// Token: 0x0400021F RID: 543
			Error,
			// Token: 0x04000220 RID: 544
			Finished
		}
	}
}
