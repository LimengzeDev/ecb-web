using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x02000004 RID: 4
	public class BsonReader : JsonReader
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000018 RID: 24 RVA: 0x000024B8 File Offset: 0x000006B8
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000024C0 File Offset: 0x000006C0
		public bool ReadRootValueAsArray
		{
			get
			{
				return this._readRootValueAsArray;
			}
			set
			{
				this._readRootValueAsArray = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000024CC File Offset: 0x000006CC
		// (set) Token: 0x0600001B RID: 27 RVA: 0x000024D4 File Offset: 0x000006D4
		public DateTimeKind DateTimeKindHandling
		{
			get
			{
				return this._dateTimeKindHandling;
			}
			set
			{
				this._dateTimeKindHandling = value;
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000024E0 File Offset: 0x000006E0
		public BsonReader(Stream stream) : this(stream, false, DateTimeKind.Local)
		{
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000024EC File Offset: 0x000006EC
		public BsonReader(Stream stream, bool readRootValueAsArray, DateTimeKind dateTimeKindHandling)
		{
			ValidationUtils.ArgumentNotNull(stream, "stream");
			this._reader = new BinaryReader(stream);
			this._stack = new List<BsonReader.ContainerContext>();
			this._readRootValueAsArray = readRootValueAsArray;
			this._dateTimeKindHandling = dateTimeKindHandling;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002524 File Offset: 0x00000724
		private string ReadElement()
		{
			this._currentElementType = this.ReadType();
			return this.ReadString();
		}

		// Token: 0x0600001F RID: 31 RVA: 0x0000254C File Offset: 0x0000074C
		public override byte[] ReadAsBytes()
		{
			this.Read();
			if (this.TokenType != JsonToken.Bytes)
			{
				throw new JsonReaderException("Error reading bytes. Expected bytes but got {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					this.TokenType
				}));
			}
			return (byte[])this.Value;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000025AC File Offset: 0x000007AC
		public override bool Read()
		{
			bool result;
			try
			{
				switch (this._bsonReaderState)
				{
				case BsonReader.BsonReaderState.Normal:
					result = this.ReadNormal();
					break;
				case BsonReader.BsonReaderState.ReferenceStart:
				case BsonReader.BsonReaderState.ReferenceRef:
				case BsonReader.BsonReaderState.ReferenceId:
					result = this.ReadReference();
					break;
				case BsonReader.BsonReaderState.CodeWScopeStart:
				case BsonReader.BsonReaderState.CodeWScopeCode:
				case BsonReader.BsonReaderState.CodeWScopeScope:
				case BsonReader.BsonReaderState.CodeWScopeScopeObject:
				case BsonReader.BsonReaderState.CodeWScopeScopeEnd:
					result = this.ReadCodeWScope();
					break;
				default:
					throw new JsonReaderException("Unexpected state: {0}".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						this._bsonReaderState
					}));
				}
			}
			catch (EndOfStreamException)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x0000265C File Offset: 0x0000085C
		private bool ReadCodeWScope()
		{
			switch (this._bsonReaderState)
			{
			case BsonReader.BsonReaderState.CodeWScopeStart:
				this.SetToken(JsonToken.PropertyName, "$code");
				this._bsonReaderState = BsonReader.BsonReaderState.CodeWScopeCode;
				return true;
			case BsonReader.BsonReaderState.CodeWScopeCode:
				this.ReadInt32();
				this.SetToken(JsonToken.String, this.ReadLengthString());
				this._bsonReaderState = BsonReader.BsonReaderState.CodeWScopeScope;
				return true;
			case BsonReader.BsonReaderState.CodeWScopeScope:
			{
				if (base.CurrentState == JsonReader.State.PostValue)
				{
					this.SetToken(JsonToken.PropertyName, "$scope");
					return true;
				}
				base.SetToken(JsonToken.StartObject);
				this._bsonReaderState = BsonReader.BsonReaderState.CodeWScopeScopeObject;
				BsonReader.ContainerContext containerContext = new BsonReader.ContainerContext(JTokenType.Object);
				this.PushContext(containerContext);
				containerContext.Length = this.ReadInt32();
				return true;
			}
			case BsonReader.BsonReaderState.CodeWScopeScopeObject:
			{
				bool flag = this.ReadNormal();
				if (flag && this.TokenType == JsonToken.EndObject)
				{
					this._bsonReaderState = BsonReader.BsonReaderState.CodeWScopeScopeEnd;
				}
				return flag;
			}
			case BsonReader.BsonReaderState.CodeWScopeScopeEnd:
				base.SetToken(JsonToken.EndObject);
				this._bsonReaderState = BsonReader.BsonReaderState.Normal;
				return true;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002748 File Offset: 0x00000948
		private bool ReadReference()
		{
			JsonReader.State currentState = base.CurrentState;
			switch (currentState)
			{
			case JsonReader.State.Property:
				if (this._bsonReaderState == BsonReader.BsonReaderState.ReferenceRef)
				{
					this.SetToken(JsonToken.String, this.ReadLengthString());
					return true;
				}
				if (this._bsonReaderState == BsonReader.BsonReaderState.ReferenceId)
				{
					this.SetToken(JsonToken.Bytes, this.ReadBytes(12));
					return true;
				}
				throw new JsonReaderException("Unexpected state when reading BSON reference: " + this._bsonReaderState);
			case JsonReader.State.ObjectStart:
				this.SetToken(JsonToken.PropertyName, "$ref");
				this._bsonReaderState = BsonReader.BsonReaderState.ReferenceRef;
				return true;
			default:
				if (currentState != JsonReader.State.PostValue)
				{
					throw new JsonReaderException("Unexpected state when reading BSON reference: " + base.CurrentState);
				}
				if (this._bsonReaderState == BsonReader.BsonReaderState.ReferenceRef)
				{
					this.SetToken(JsonToken.PropertyName, "$id");
					this._bsonReaderState = BsonReader.BsonReaderState.ReferenceId;
					return true;
				}
				if (this._bsonReaderState == BsonReader.BsonReaderState.ReferenceId)
				{
					base.SetToken(JsonToken.EndObject);
					this._bsonReaderState = BsonReader.BsonReaderState.Normal;
					return true;
				}
				throw new JsonReaderException("Unexpected state when reading BSON reference: " + this._bsonReaderState);
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x0000285C File Offset: 0x00000A5C
		private bool ReadNormal()
		{
			switch (base.CurrentState)
			{
			case JsonReader.State.Start:
			{
				JsonToken token = (!this._readRootValueAsArray) ? JsonToken.StartObject : JsonToken.StartArray;
				JTokenType type = (!this._readRootValueAsArray) ? JTokenType.Object : JTokenType.Array;
				base.SetToken(token);
				BsonReader.ContainerContext containerContext = new BsonReader.ContainerContext(type);
				this.PushContext(containerContext);
				containerContext.Length = this.ReadInt32();
				return true;
			}
			case JsonReader.State.Complete:
			case JsonReader.State.Closed:
				return false;
			case JsonReader.State.Property:
				this.ReadType(this._currentElementType);
				return true;
			case JsonReader.State.ObjectStart:
			case JsonReader.State.ArrayStart:
			case JsonReader.State.PostValue:
			{
				BsonReader.ContainerContext currentContext = this._currentContext;
				if (currentContext == null)
				{
					return false;
				}
				int num = currentContext.Length - 1;
				if (currentContext.Position < num)
				{
					if (currentContext.Type == JTokenType.Array)
					{
						this.ReadElement();
						this.ReadType(this._currentElementType);
						return true;
					}
					this.SetToken(JsonToken.PropertyName, this.ReadElement());
					return true;
				}
				else
				{
					if (currentContext.Position != num)
					{
						throw new JsonReaderException("Read past end of current container context.");
					}
					if (this.ReadByte() != 0)
					{
						throw new JsonReaderException("Unexpected end of object byte value.");
					}
					this.PopContext();
					if (this._currentContext != null)
					{
						this.MovePosition(currentContext.Length);
					}
					JsonToken token2 = (currentContext.Type == JTokenType.Object) ? JsonToken.EndObject : JsonToken.EndArray;
					base.SetToken(token2);
					return true;
				}
				break;
			}
			case JsonReader.State.ConstructorStart:
			case JsonReader.State.Constructor:
			case JsonReader.State.Error:
			case JsonReader.State.Finished:
				return false;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000029E0 File Offset: 0x00000BE0
		private void PopContext()
		{
			this._stack.RemoveAt(this._stack.Count - 1);
			if (this._stack.Count == 0)
			{
				this._currentContext = null;
				return;
			}
			this._currentContext = this._stack[this._stack.Count - 1];
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002A40 File Offset: 0x00000C40
		private void PushContext(BsonReader.ContainerContext newContext)
		{
			this._stack.Add(newContext);
			this._currentContext = newContext;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002A58 File Offset: 0x00000C58
		private byte ReadByte()
		{
			this.MovePosition(1);
			return this._reader.ReadByte();
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002A6C File Offset: 0x00000C6C
		private void ReadType(BsonType type)
		{
			switch (type)
			{
			case BsonType.Number:
				this.SetToken(JsonToken.Float, this.ReadDouble());
				return;
			case BsonType.String:
			case BsonType.Symbol:
				this.SetToken(JsonToken.String, this.ReadLengthString());
				return;
			case BsonType.Object:
			{
				base.SetToken(JsonToken.StartObject);
				BsonReader.ContainerContext containerContext = new BsonReader.ContainerContext(JTokenType.Object);
				this.PushContext(containerContext);
				containerContext.Length = this.ReadInt32();
				return;
			}
			case BsonType.Array:
			{
				base.SetToken(JsonToken.StartArray);
				BsonReader.ContainerContext containerContext2 = new BsonReader.ContainerContext(JTokenType.Array);
				this.PushContext(containerContext2);
				containerContext2.Length = this.ReadInt32();
				return;
			}
			case BsonType.Binary:
				this.SetToken(JsonToken.Bytes, this.ReadBinary());
				return;
			case BsonType.Undefined:
				base.SetToken(JsonToken.Undefined);
				return;
			case BsonType.Oid:
			{
				byte[] value = this.ReadBytes(12);
				this.SetToken(JsonToken.Bytes, value);
				return;
			}
			case BsonType.Boolean:
			{
				bool flag = Convert.ToBoolean(this.ReadByte());
				this.SetToken(JsonToken.Boolean, flag);
				return;
			}
			case BsonType.Date:
			{
				long javaScriptTicks = this.ReadInt64();
				DateTime dateTime = JsonConvert.ConvertJavaScriptTicksToDateTime(javaScriptTicks);
				DateTime dateTime2;
				switch (this.DateTimeKindHandling)
				{
				case DateTimeKind.Unspecified:
					dateTime2 = DateTime.SpecifyKind(dateTime.ToLocalTime(), DateTimeKind.Unspecified);
					goto IL_15C;
				case DateTimeKind.Local:
					dateTime2 = dateTime.ToLocalTime();
					goto IL_15C;
				}
				dateTime2 = dateTime;
				IL_15C:
				this.SetToken(JsonToken.Date, dateTime2);
				return;
			}
			case BsonType.Null:
				base.SetToken(JsonToken.Null);
				return;
			case BsonType.Regex:
			{
				string str = this.ReadString();
				string str2 = this.ReadString();
				string value2 = "/" + str + "/" + str2;
				this.SetToken(JsonToken.String, value2);
				return;
			}
			case BsonType.Reference:
				base.SetToken(JsonToken.StartObject);
				this._bsonReaderState = BsonReader.BsonReaderState.ReferenceStart;
				return;
			case BsonType.Code:
				this.SetToken(JsonToken.String, this.ReadLengthString());
				return;
			case BsonType.CodeWScope:
				base.SetToken(JsonToken.StartObject);
				this._bsonReaderState = BsonReader.BsonReaderState.CodeWScopeStart;
				return;
			case BsonType.Integer:
				this.SetToken(JsonToken.Integer, (long)this.ReadInt32());
				return;
			case BsonType.TimeStamp:
			case BsonType.Long:
				this.SetToken(JsonToken.Integer, this.ReadInt64());
				return;
			default:
				throw new ArgumentOutOfRangeException("type", "Unexpected BsonType value: " + type);
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002C90 File Offset: 0x00000E90
		private byte[] ReadBinary()
		{
			int count = this.ReadInt32();
			this.ReadByte();
			return this.ReadBytes(count);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002CB8 File Offset: 0x00000EB8
		private string ReadString()
		{
			this.EnsureBuffers();
			StringBuilder stringBuilder = null;
			int num = 0;
			int chars;
			for (;;)
			{
				int num2 = 0;
				byte b;
				while (num2 < 128 && (b = this._reader.ReadByte()) > 0)
				{
					this._byteBuffer[num2++] = b;
				}
				num += num2;
				chars = Encoding.UTF8.GetChars(this._byteBuffer, 0, num2, this._charBuffer, 0);
				if (num2 < 128 && stringBuilder == null)
				{
					break;
				}
				if (stringBuilder == null)
				{
					stringBuilder = new StringBuilder(256);
				}
				stringBuilder.Append(this._charBuffer, 0, chars);
				if (num2 < 128)
				{
					goto Block_5;
				}
			}
			this.MovePosition(num + 1);
			return new string(this._charBuffer, 0, chars);
			Block_5:
			this.MovePosition(num + 1);
			return stringBuilder.ToString();
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002D88 File Offset: 0x00000F88
		private string ReadLengthString()
		{
			int num = this.ReadInt32();
			this.MovePosition(num);
			string @string = this.GetString(num - 1);
			this._reader.ReadByte();
			return @string;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002DC0 File Offset: 0x00000FC0
		private string GetString(int length)
		{
			if (length == 0)
			{
				return string.Empty;
			}
			this.EnsureBuffers();
			StringBuilder stringBuilder = null;
			int num = 0;
			int chars;
			for (;;)
			{
				int count = (length - num > 128) ? 128 : (length - num);
				int num2 = this._reader.BaseStream.Read(this._byteBuffer, 0, count);
				if (num2 == 0)
				{
					break;
				}
				chars = Encoding.UTF8.GetChars(this._byteBuffer, 0, num2, this._charBuffer, 0);
				if (num == 0 && num2 == length)
				{
					goto Block_5;
				}
				if (stringBuilder == null)
				{
					stringBuilder = new StringBuilder(length);
				}
				stringBuilder.Append(this._charBuffer, 0, chars);
				num += num2;
				if (num >= length)
				{
					goto Block_7;
				}
			}
			throw new EndOfStreamException("Unable to read beyond the end of the stream.");
			Block_5:
			return new string(this._charBuffer, 0, chars);
			Block_7:
			return stringBuilder.ToString();
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002E94 File Offset: 0x00001094
		private void EnsureBuffers()
		{
			if (this._byteBuffer == null)
			{
				this._byteBuffer = new byte[128];
			}
			if (this._charBuffer == null)
			{
				int maxCharCount = Encoding.UTF8.GetMaxCharCount(128);
				this._charBuffer = new char[maxCharCount];
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002EE8 File Offset: 0x000010E8
		private double ReadDouble()
		{
			this.MovePosition(8);
			return this._reader.ReadDouble();
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002EFC File Offset: 0x000010FC
		private int ReadInt32()
		{
			this.MovePosition(4);
			return this._reader.ReadInt32();
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002F10 File Offset: 0x00001110
		private long ReadInt64()
		{
			this.MovePosition(8);
			return this._reader.ReadInt64();
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002F24 File Offset: 0x00001124
		private BsonType ReadType()
		{
			this.MovePosition(1);
			return (BsonType)this._reader.ReadSByte();
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002F38 File Offset: 0x00001138
		private void MovePosition(int count)
		{
			this._currentContext.Position += count;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002F50 File Offset: 0x00001150
		private byte[] ReadBytes(int count)
		{
			this.MovePosition(count);
			return this._reader.ReadBytes(count);
		}

		// Token: 0x0400000F RID: 15
		private const int MaxCharBytesSize = 128;

		// Token: 0x04000010 RID: 16
		private readonly BinaryReader _reader;

		// Token: 0x04000011 RID: 17
		private readonly List<BsonReader.ContainerContext> _stack;

		// Token: 0x04000012 RID: 18
		private byte[] _byteBuffer;

		// Token: 0x04000013 RID: 19
		private char[] _charBuffer;

		// Token: 0x04000014 RID: 20
		private BsonType _currentElementType;

		// Token: 0x04000015 RID: 21
		private BsonReader.BsonReaderState _bsonReaderState;

		// Token: 0x04000016 RID: 22
		private BsonReader.ContainerContext _currentContext;

		// Token: 0x04000017 RID: 23
		private bool _readRootValueAsArray;

		// Token: 0x04000018 RID: 24
		private DateTimeKind _dateTimeKindHandling;

		// Token: 0x020000A2 RID: 162
		private enum BsonReaderState
		{
			// Token: 0x04000222 RID: 546
			Normal,
			// Token: 0x04000223 RID: 547
			ReferenceStart,
			// Token: 0x04000224 RID: 548
			ReferenceRef,
			// Token: 0x04000225 RID: 549
			ReferenceId,
			// Token: 0x04000226 RID: 550
			CodeWScopeStart,
			// Token: 0x04000227 RID: 551
			CodeWScopeCode,
			// Token: 0x04000228 RID: 552
			CodeWScopeScope,
			// Token: 0x04000229 RID: 553
			CodeWScopeScopeObject,
			// Token: 0x0400022A RID: 554
			CodeWScopeScopeEnd
		}

		// Token: 0x020000A3 RID: 163
		private class ContainerContext
		{
			// Token: 0x06000799 RID: 1945 RVA: 0x0001E6B8 File Offset: 0x0001C8B8
			public ContainerContext(JTokenType type)
			{
				this.Type = type;
			}

			// Token: 0x0400022B RID: 555
			public readonly JTokenType Type;

			// Token: 0x0400022C RID: 556
			public int Length;

			// Token: 0x0400022D RID: 557
			public int Position;
		}
	}
}
