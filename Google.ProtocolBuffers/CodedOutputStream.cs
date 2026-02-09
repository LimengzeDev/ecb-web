using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Google.ProtocolBuffers.Collections;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x0200001B RID: 27
	public sealed class CodedOutputStream : ICodedOutputStream
	{
		// Token: 0x0600015C RID: 348 RVA: 0x00003452 File Offset: 0x00001652
		public static int ComputeDoubleSize(int fieldNumber, double value)
		{
			return CodedOutputStream.ComputeTagSize(fieldNumber) + 8;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0000345C File Offset: 0x0000165C
		public static int ComputeFloatSize(int fieldNumber, float value)
		{
			return CodedOutputStream.ComputeTagSize(fieldNumber) + 4;
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00003466 File Offset: 0x00001666
		[CLSCompliant(false)]
		public static int ComputeUInt64Size(int fieldNumber, ulong value)
		{
			return CodedOutputStream.ComputeTagSize(fieldNumber) + CodedOutputStream.ComputeRawVarint64Size(value);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00003475 File Offset: 0x00001675
		public static int ComputeInt64Size(int fieldNumber, long value)
		{
			return CodedOutputStream.ComputeTagSize(fieldNumber) + CodedOutputStream.ComputeRawVarint64Size((ulong)value);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00003484 File Offset: 0x00001684
		public static int ComputeInt32Size(int fieldNumber, int value)
		{
			if (value >= 0)
			{
				return CodedOutputStream.ComputeTagSize(fieldNumber) + CodedOutputStream.ComputeRawVarint32Size((uint)value);
			}
			return CodedOutputStream.ComputeTagSize(fieldNumber) + 10;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x000034A1 File Offset: 0x000016A1
		[CLSCompliant(false)]
		public static int ComputeFixed64Size(int fieldNumber, ulong value)
		{
			return CodedOutputStream.ComputeTagSize(fieldNumber) + 8;
		}

		// Token: 0x06000162 RID: 354 RVA: 0x000034AB File Offset: 0x000016AB
		[CLSCompliant(false)]
		public static int ComputeFixed32Size(int fieldNumber, uint value)
		{
			return CodedOutputStream.ComputeTagSize(fieldNumber) + 4;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x000034B5 File Offset: 0x000016B5
		public static int ComputeBoolSize(int fieldNumber, bool value)
		{
			return CodedOutputStream.ComputeTagSize(fieldNumber) + 1;
		}

		// Token: 0x06000164 RID: 356 RVA: 0x000034C0 File Offset: 0x000016C0
		public static int ComputeStringSize(int fieldNumber, string value)
		{
			int byteCount = Encoding.UTF8.GetByteCount(value);
			return CodedOutputStream.ComputeTagSize(fieldNumber) + CodedOutputStream.ComputeRawVarint32Size((uint)byteCount) + byteCount;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x000034E8 File Offset: 0x000016E8
		public static int ComputeGroupSize(int fieldNumber, IMessageLite value)
		{
			return CodedOutputStream.ComputeTagSize(fieldNumber) * 2 + value.SerializedSize;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x000034F9 File Offset: 0x000016F9
		[Obsolete]
		public static int ComputeUnknownGroupSize(int fieldNumber, IMessageLite value)
		{
			return CodedOutputStream.ComputeTagSize(fieldNumber) * 2 + value.SerializedSize;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000350C File Offset: 0x0000170C
		public static int ComputeMessageSize(int fieldNumber, IMessageLite value)
		{
			int serializedSize = value.SerializedSize;
			return CodedOutputStream.ComputeTagSize(fieldNumber) + CodedOutputStream.ComputeRawVarint32Size((uint)serializedSize) + serializedSize;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0000352F File Offset: 0x0000172F
		public static int ComputeBytesSize(int fieldNumber, ByteString value)
		{
			return CodedOutputStream.ComputeTagSize(fieldNumber) + CodedOutputStream.ComputeRawVarint32Size((uint)value.Length) + value.Length;
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000354A File Offset: 0x0000174A
		[CLSCompliant(false)]
		public static int ComputeUInt32Size(int fieldNumber, uint value)
		{
			return CodedOutputStream.ComputeTagSize(fieldNumber) + CodedOutputStream.ComputeRawVarint32Size(value);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00003559 File Offset: 0x00001759
		public static int ComputeEnumSize(int fieldNumber, int value)
		{
			return CodedOutputStream.ComputeTagSize(fieldNumber) + CodedOutputStream.ComputeEnumSizeNoTag(value);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00003568 File Offset: 0x00001768
		public static int ComputeSFixed32Size(int fieldNumber, int value)
		{
			return CodedOutputStream.ComputeTagSize(fieldNumber) + 4;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00003572 File Offset: 0x00001772
		public static int ComputeSFixed64Size(int fieldNumber, long value)
		{
			return CodedOutputStream.ComputeTagSize(fieldNumber) + 8;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000357C File Offset: 0x0000177C
		public static int ComputeSInt32Size(int fieldNumber, int value)
		{
			return CodedOutputStream.ComputeTagSize(fieldNumber) + CodedOutputStream.ComputeRawVarint32Size(CodedOutputStream.EncodeZigZag32(value));
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00003590 File Offset: 0x00001790
		public static int ComputeSInt64Size(int fieldNumber, long value)
		{
			return CodedOutputStream.ComputeTagSize(fieldNumber) + CodedOutputStream.ComputeRawVarint64Size(CodedOutputStream.EncodeZigZag64(value));
		}

		// Token: 0x0600016F RID: 367 RVA: 0x000035A4 File Offset: 0x000017A4
		public static int ComputeDoubleSizeNoTag(double value)
		{
			return 8;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x000035A7 File Offset: 0x000017A7
		public static int ComputeFloatSizeNoTag(float value)
		{
			return 4;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x000035AA File Offset: 0x000017AA
		[CLSCompliant(false)]
		public static int ComputeUInt64SizeNoTag(ulong value)
		{
			return CodedOutputStream.ComputeRawVarint64Size(value);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x000035B2 File Offset: 0x000017B2
		public static int ComputeInt64SizeNoTag(long value)
		{
			return CodedOutputStream.ComputeRawVarint64Size((ulong)value);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x000035BA File Offset: 0x000017BA
		public static int ComputeInt32SizeNoTag(int value)
		{
			if (value >= 0)
			{
				return CodedOutputStream.ComputeRawVarint32Size((uint)value);
			}
			return 10;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x000035C9 File Offset: 0x000017C9
		[CLSCompliant(false)]
		public static int ComputeFixed64SizeNoTag(ulong value)
		{
			return 8;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x000035CC File Offset: 0x000017CC
		[CLSCompliant(false)]
		public static int ComputeFixed32SizeNoTag(uint value)
		{
			return 4;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x000035CF File Offset: 0x000017CF
		public static int ComputeBoolSizeNoTag(bool value)
		{
			return 1;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x000035D4 File Offset: 0x000017D4
		public static int ComputeStringSizeNoTag(string value)
		{
			int byteCount = Encoding.UTF8.GetByteCount(value);
			return CodedOutputStream.ComputeRawVarint32Size((uint)byteCount) + byteCount;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x000035F5 File Offset: 0x000017F5
		public static int ComputeGroupSizeNoTag(IMessageLite value)
		{
			return value.SerializedSize;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x000035FD File Offset: 0x000017FD
		[Obsolete]
		public static int ComputeUnknownGroupSizeNoTag(IMessageLite value)
		{
			return value.SerializedSize;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00003608 File Offset: 0x00001808
		public static int ComputeMessageSizeNoTag(IMessageLite value)
		{
			int serializedSize = value.SerializedSize;
			return CodedOutputStream.ComputeRawVarint32Size((uint)serializedSize) + serializedSize;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00003624 File Offset: 0x00001824
		public static int ComputeBytesSizeNoTag(ByteString value)
		{
			return CodedOutputStream.ComputeRawVarint32Size((uint)value.Length) + value.Length;
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00003638 File Offset: 0x00001838
		[CLSCompliant(false)]
		public static int ComputeUInt32SizeNoTag(uint value)
		{
			return CodedOutputStream.ComputeRawVarint32Size(value);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00003640 File Offset: 0x00001840
		public static int ComputeEnumSizeNoTag(int value)
		{
			return CodedOutputStream.ComputeInt32SizeNoTag(value);
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00003648 File Offset: 0x00001848
		public static int ComputeSFixed32SizeNoTag(int value)
		{
			return 4;
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000364B File Offset: 0x0000184B
		public static int ComputeSFixed64SizeNoTag(long value)
		{
			return 8;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000364E File Offset: 0x0000184E
		public static int ComputeSInt32SizeNoTag(int value)
		{
			return CodedOutputStream.ComputeRawVarint32Size(CodedOutputStream.EncodeZigZag32(value));
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000365B File Offset: 0x0000185B
		public static int ComputeSInt64SizeNoTag(long value)
		{
			return CodedOutputStream.ComputeRawVarint64Size(CodedOutputStream.EncodeZigZag64(value));
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00003668 File Offset: 0x00001868
		public static int ComputeMessageSetExtensionSize(int fieldNumber, IMessageLite value)
		{
			return CodedOutputStream.ComputeTagSize(1) * 2 + CodedOutputStream.ComputeUInt32Size(2, (uint)fieldNumber) + CodedOutputStream.ComputeMessageSize(3, value);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00003682 File Offset: 0x00001882
		public static int ComputeRawMessageSetExtensionSize(int fieldNumber, ByteString value)
		{
			return CodedOutputStream.ComputeTagSize(1) * 2 + CodedOutputStream.ComputeUInt32Size(2, (uint)fieldNumber) + CodedOutputStream.ComputeBytesSize(3, value);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000369C File Offset: 0x0000189C
		[CLSCompliant(false)]
		public static int ComputeRawVarint32Size(uint value)
		{
			if ((value & 4294967168U) == 0U)
			{
				return 1;
			}
			if ((value & 4294950912U) == 0U)
			{
				return 2;
			}
			if ((value & 4292870144U) == 0U)
			{
				return 3;
			}
			if ((value & 4026531840U) == 0U)
			{
				return 4;
			}
			return 5;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x000036C8 File Offset: 0x000018C8
		[CLSCompliant(false)]
		public static int ComputeRawVarint64Size(ulong value)
		{
			if ((value & 18446744073709551488UL) == 0UL)
			{
				return 1;
			}
			if ((value & 18446744073709535232UL) == 0UL)
			{
				return 2;
			}
			if ((value & 18446744073707454464UL) == 0UL)
			{
				return 3;
			}
			if ((value & 18446744073441116160UL) == 0UL)
			{
				return 4;
			}
			if ((value & 18446744039349813248UL) == 0UL)
			{
				return 5;
			}
			if ((value & 18446739675663040512UL) == 0UL)
			{
				return 6;
			}
			if ((value & 18446181123756130304UL) == 0UL)
			{
				return 7;
			}
			if ((value & 18374686479671623680UL) == 0UL)
			{
				return 8;
			}
			if ((value & 9223372036854775808UL) == 0UL)
			{
				return 9;
			}
			return 10;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00003764 File Offset: 0x00001964
		public static int ComputeFieldSize(FieldType fieldType, int fieldNumber, object value)
		{
			switch (fieldType)
			{
			case FieldType.Double:
				return CodedOutputStream.ComputeDoubleSize(fieldNumber, (double)value);
			case FieldType.Float:
				return CodedOutputStream.ComputeFloatSize(fieldNumber, (float)value);
			case FieldType.Int64:
				return CodedOutputStream.ComputeInt64Size(fieldNumber, (long)value);
			case FieldType.UInt64:
				return CodedOutputStream.ComputeUInt64Size(fieldNumber, (ulong)value);
			case FieldType.Int32:
				return CodedOutputStream.ComputeInt32Size(fieldNumber, (int)value);
			case FieldType.Fixed64:
				return CodedOutputStream.ComputeFixed64Size(fieldNumber, (ulong)value);
			case FieldType.Fixed32:
				return CodedOutputStream.ComputeFixed32Size(fieldNumber, (uint)value);
			case FieldType.Bool:
				return CodedOutputStream.ComputeBoolSize(fieldNumber, (bool)value);
			case FieldType.String:
				return CodedOutputStream.ComputeStringSize(fieldNumber, (string)value);
			case FieldType.Group:
				return CodedOutputStream.ComputeGroupSize(fieldNumber, (IMessageLite)value);
			case FieldType.Message:
				return CodedOutputStream.ComputeMessageSize(fieldNumber, (IMessageLite)value);
			case FieldType.Bytes:
				return CodedOutputStream.ComputeBytesSize(fieldNumber, (ByteString)value);
			case FieldType.UInt32:
				return CodedOutputStream.ComputeUInt32Size(fieldNumber, (uint)value);
			case FieldType.SFixed32:
				return CodedOutputStream.ComputeSFixed32Size(fieldNumber, (int)value);
			case FieldType.SFixed64:
				return CodedOutputStream.ComputeSFixed64Size(fieldNumber, (long)value);
			case FieldType.SInt32:
				return CodedOutputStream.ComputeSInt32Size(fieldNumber, (int)value);
			case FieldType.SInt64:
				return CodedOutputStream.ComputeSInt64Size(fieldNumber, (long)value);
			case FieldType.Enum:
				if (value is Enum)
				{
					return CodedOutputStream.ComputeEnumSize(fieldNumber, ((IConvertible)value).ToInt32(CultureInfo.InvariantCulture));
				}
				return CodedOutputStream.ComputeEnumSize(fieldNumber, ((IEnumLite)value).Number);
			default:
				throw new ArgumentOutOfRangeException("Invalid field type " + fieldType);
			}
		}

		// Token: 0x06000187 RID: 391 RVA: 0x000038EC File Offset: 0x00001AEC
		public static int ComputeFieldSizeNoTag(FieldType fieldType, object value)
		{
			switch (fieldType)
			{
			case FieldType.Double:
				return CodedOutputStream.ComputeDoubleSizeNoTag((double)value);
			case FieldType.Float:
				return CodedOutputStream.ComputeFloatSizeNoTag((float)value);
			case FieldType.Int64:
				return CodedOutputStream.ComputeInt64SizeNoTag((long)value);
			case FieldType.UInt64:
				return CodedOutputStream.ComputeUInt64SizeNoTag((ulong)value);
			case FieldType.Int32:
				return CodedOutputStream.ComputeInt32SizeNoTag((int)value);
			case FieldType.Fixed64:
				return CodedOutputStream.ComputeFixed64SizeNoTag((ulong)value);
			case FieldType.Fixed32:
				return CodedOutputStream.ComputeFixed32SizeNoTag((uint)value);
			case FieldType.Bool:
				return CodedOutputStream.ComputeBoolSizeNoTag((bool)value);
			case FieldType.String:
				return CodedOutputStream.ComputeStringSizeNoTag((string)value);
			case FieldType.Group:
				return CodedOutputStream.ComputeGroupSizeNoTag((IMessageLite)value);
			case FieldType.Message:
				return CodedOutputStream.ComputeMessageSizeNoTag((IMessageLite)value);
			case FieldType.Bytes:
				return CodedOutputStream.ComputeBytesSizeNoTag((ByteString)value);
			case FieldType.UInt32:
				return CodedOutputStream.ComputeUInt32SizeNoTag((uint)value);
			case FieldType.SFixed32:
				return CodedOutputStream.ComputeSFixed32SizeNoTag((int)value);
			case FieldType.SFixed64:
				return CodedOutputStream.ComputeSFixed64SizeNoTag((long)value);
			case FieldType.SInt32:
				return CodedOutputStream.ComputeSInt32SizeNoTag((int)value);
			case FieldType.SInt64:
				return CodedOutputStream.ComputeSInt64SizeNoTag((long)value);
			case FieldType.Enum:
				if (value is Enum)
				{
					return CodedOutputStream.ComputeEnumSizeNoTag(((IConvertible)value).ToInt32(CultureInfo.InvariantCulture));
				}
				return CodedOutputStream.ComputeEnumSizeNoTag(((IEnumLite)value).Number);
			default:
				throw new ArgumentOutOfRangeException("Invalid field type " + fieldType);
			}
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00003A5E File Offset: 0x00001C5E
		public static int ComputeTagSize(int fieldNumber)
		{
			return CodedOutputStream.ComputeRawVarint32Size(WireFormat.MakeTag(fieldNumber, WireFormat.WireType.Varint));
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00003A6C File Offset: 0x00001C6C
		private CodedOutputStream(byte[] buffer, int offset, int length)
		{
			this.output = null;
			this.buffer = buffer;
			this.position = offset;
			this.limit = offset + length;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00003A92 File Offset: 0x00001C92
		private CodedOutputStream(Stream output, byte[] buffer)
		{
			this.output = output;
			this.buffer = buffer;
			this.position = 0;
			this.limit = buffer.Length;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00003AB8 File Offset: 0x00001CB8
		public static CodedOutputStream CreateInstance(Stream output)
		{
			return CodedOutputStream.CreateInstance(output, CodedOutputStream.DefaultBufferSize);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00003AC5 File Offset: 0x00001CC5
		public static CodedOutputStream CreateInstance(Stream output, int bufferSize)
		{
			return new CodedOutputStream(output, new byte[bufferSize]);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00003AD3 File Offset: 0x00001CD3
		public static CodedOutputStream CreateInstance(byte[] flatArray)
		{
			return CodedOutputStream.CreateInstance(flatArray, 0, flatArray.Length);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00003ADF File Offset: 0x00001CDF
		public static CodedOutputStream CreateInstance(byte[] flatArray, int offset, int length)
		{
			return new CodedOutputStream(flatArray, offset, length);
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00003AE9 File Offset: 0x00001CE9
		void ICodedOutputStream.WriteMessageStart()
		{
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00003AEB File Offset: 0x00001CEB
		void ICodedOutputStream.WriteMessageEnd()
		{
			this.Flush();
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00003AF3 File Offset: 0x00001CF3
		[Obsolete]
		public void WriteUnknownGroup(int fieldNumber, IMessageLite value)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.StartGroup);
			value.WriteTo(this);
			this.WriteTag(fieldNumber, WireFormat.WireType.EndGroup);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00003B0C File Offset: 0x00001D0C
		public void WriteUnknownBytes(int fieldNumber, ByteString value)
		{
			this.WriteBytes(fieldNumber, null, value);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00003B17 File Offset: 0x00001D17
		[CLSCompliant(false)]
		public void WriteUnknownField(int fieldNumber, WireFormat.WireType wireType, ulong value)
		{
			if (wireType == WireFormat.WireType.Varint)
			{
				this.WriteUInt64(fieldNumber, null, value);
				return;
			}
			if (wireType == WireFormat.WireType.Fixed32)
			{
				this.WriteFixed32(fieldNumber, null, (uint)value);
				return;
			}
			if (wireType == WireFormat.WireType.Fixed64)
			{
				this.WriteFixed64(fieldNumber, null, value);
				return;
			}
			throw InvalidProtocolBufferException.InvalidWireType();
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00003B48 File Offset: 0x00001D48
		public void WriteField(FieldType fieldType, int fieldNumber, string fieldName, object value)
		{
			switch (fieldType)
			{
			case FieldType.Double:
				this.WriteDouble(fieldNumber, fieldName, (double)value);
				return;
			case FieldType.Float:
				this.WriteFloat(fieldNumber, fieldName, (float)value);
				return;
			case FieldType.Int64:
				this.WriteInt64(fieldNumber, fieldName, (long)value);
				return;
			case FieldType.UInt64:
				this.WriteUInt64(fieldNumber, fieldName, (ulong)value);
				return;
			case FieldType.Int32:
				this.WriteInt32(fieldNumber, fieldName, (int)value);
				return;
			case FieldType.Fixed64:
				this.WriteFixed64(fieldNumber, fieldName, (ulong)value);
				return;
			case FieldType.Fixed32:
				this.WriteFixed32(fieldNumber, fieldName, (uint)value);
				return;
			case FieldType.Bool:
				this.WriteBool(fieldNumber, fieldName, (bool)value);
				return;
			case FieldType.String:
				this.WriteString(fieldNumber, fieldName, (string)value);
				return;
			case FieldType.Group:
				this.WriteGroup(fieldNumber, fieldName, (IMessageLite)value);
				return;
			case FieldType.Message:
				this.WriteMessage(fieldNumber, fieldName, (IMessageLite)value);
				return;
			case FieldType.Bytes:
				this.WriteBytes(fieldNumber, fieldName, (ByteString)value);
				return;
			case FieldType.UInt32:
				this.WriteUInt32(fieldNumber, fieldName, (uint)value);
				return;
			case FieldType.SFixed32:
				this.WriteSFixed32(fieldNumber, fieldName, (int)value);
				return;
			case FieldType.SFixed64:
				this.WriteSFixed64(fieldNumber, fieldName, (long)value);
				return;
			case FieldType.SInt32:
				this.WriteSInt32(fieldNumber, fieldName, (int)value);
				return;
			case FieldType.SInt64:
				this.WriteSInt64(fieldNumber, fieldName, (long)value);
				return;
			case FieldType.Enum:
				if (value is Enum)
				{
					this.WriteEnum(fieldNumber, fieldName, (int)value, null);
					return;
				}
				this.WriteEnum(fieldNumber, fieldName, ((IEnumLite)value).Number, null);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00003CE5 File Offset: 0x00001EE5
		public void WriteDouble(int fieldNumber, string fieldName, double value)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.Fixed64);
			this.WriteDoubleNoTag(value);
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00003CF6 File Offset: 0x00001EF6
		public void WriteFloat(int fieldNumber, string fieldName, float value)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.Fixed32);
			this.WriteFloatNoTag(value);
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00003D07 File Offset: 0x00001F07
		[CLSCompliant(false)]
		public void WriteUInt64(int fieldNumber, string fieldName, ulong value)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.Varint);
			this.WriteRawVarint64(value);
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00003D18 File Offset: 0x00001F18
		public void WriteInt64(int fieldNumber, string fieldName, long value)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.Varint);
			this.WriteRawVarint64((ulong)value);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00003D29 File Offset: 0x00001F29
		public void WriteInt32(int fieldNumber, string fieldName, int value)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.Varint);
			if (value >= 0)
			{
				this.WriteRawVarint32((uint)value);
				return;
			}
			this.WriteRawVarint64((ulong)((long)value));
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00003D47 File Offset: 0x00001F47
		[CLSCompliant(false)]
		public void WriteFixed64(int fieldNumber, string fieldName, ulong value)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.Fixed64);
			this.WriteRawLittleEndian64(value);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00003D58 File Offset: 0x00001F58
		[CLSCompliant(false)]
		public void WriteFixed32(int fieldNumber, string fieldName, uint value)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.Fixed32);
			this.WriteRawLittleEndian32(value);
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00003D69 File Offset: 0x00001F69
		public void WriteBool(int fieldNumber, string fieldName, bool value)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.Varint);
			this.WriteRawByte(value ? 1 : 0);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00003D80 File Offset: 0x00001F80
		public void WriteString(int fieldNumber, string fieldName, string value)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.LengthDelimited);
			int byteCount = Encoding.UTF8.GetByteCount(value);
			this.WriteRawVarint32((uint)byteCount);
			if (this.limit - this.position >= byteCount)
			{
				Encoding.UTF8.GetBytes(value, 0, value.Length, this.buffer, this.position);
				this.position += byteCount;
				return;
			}
			byte[] bytes = Encoding.UTF8.GetBytes(value);
			this.WriteRawBytes(bytes);
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00003DF9 File Offset: 0x00001FF9
		public void WriteGroup(int fieldNumber, string fieldName, IMessageLite value)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.StartGroup);
			value.WriteTo(this);
			this.WriteTag(fieldNumber, WireFormat.WireType.EndGroup);
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00003E12 File Offset: 0x00002012
		public void WriteMessage(int fieldNumber, string fieldName, IMessageLite value)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.LengthDelimited);
			this.WriteRawVarint32((uint)value.SerializedSize);
			value.WriteTo(this);
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00003E2F File Offset: 0x0000202F
		public void WriteBytes(int fieldNumber, string fieldName, ByteString value)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.LengthDelimited);
			this.WriteRawVarint32((uint)value.Length);
			value.WriteRawBytesTo(this);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00003E4C File Offset: 0x0000204C
		[CLSCompliant(false)]
		public void WriteUInt32(int fieldNumber, string fieldName, uint value)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.Varint);
			this.WriteRawVarint32(value);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00003E5D File Offset: 0x0000205D
		public void WriteEnum(int fieldNumber, string fieldName, int value, object rawValue)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.Varint);
			this.WriteInt32NoTag(value);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00003E6E File Offset: 0x0000206E
		public void WriteSFixed32(int fieldNumber, string fieldName, int value)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.Fixed32);
			this.WriteRawLittleEndian32((uint)value);
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00003E7F File Offset: 0x0000207F
		public void WriteSFixed64(int fieldNumber, string fieldName, long value)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.Fixed64);
			this.WriteRawLittleEndian64((ulong)value);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00003E90 File Offset: 0x00002090
		public void WriteSInt32(int fieldNumber, string fieldName, int value)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.Varint);
			this.WriteRawVarint32(CodedOutputStream.EncodeZigZag32(value));
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00003EA6 File Offset: 0x000020A6
		public void WriteSInt64(int fieldNumber, string fieldName, long value)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.Varint);
			this.WriteRawVarint64(CodedOutputStream.EncodeZigZag64(value));
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00003EBC File Offset: 0x000020BC
		public void WriteMessageSetExtension(int fieldNumber, string fieldName, IMessageLite value)
		{
			this.WriteTag(1, WireFormat.WireType.StartGroup);
			this.WriteUInt32(2, "type_id", (uint)fieldNumber);
			this.WriteMessage(3, "message", value);
			this.WriteTag(1, WireFormat.WireType.EndGroup);
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00003EE8 File Offset: 0x000020E8
		public void WriteMessageSetExtension(int fieldNumber, string fieldName, ByteString value)
		{
			this.WriteTag(1, WireFormat.WireType.StartGroup);
			this.WriteUInt32(2, "type_id", (uint)fieldNumber);
			this.WriteBytes(3, "message", value);
			this.WriteTag(1, WireFormat.WireType.EndGroup);
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00003F14 File Offset: 0x00002114
		public void WriteFieldNoTag(FieldType fieldType, object value)
		{
			switch (fieldType)
			{
			case FieldType.Double:
				this.WriteDoubleNoTag((double)value);
				return;
			case FieldType.Float:
				this.WriteFloatNoTag((float)value);
				return;
			case FieldType.Int64:
				this.WriteInt64NoTag((long)value);
				return;
			case FieldType.UInt64:
				this.WriteUInt64NoTag((ulong)value);
				return;
			case FieldType.Int32:
				this.WriteInt32NoTag((int)value);
				return;
			case FieldType.Fixed64:
				this.WriteFixed64NoTag((ulong)value);
				return;
			case FieldType.Fixed32:
				this.WriteFixed32NoTag((uint)value);
				return;
			case FieldType.Bool:
				this.WriteBoolNoTag((bool)value);
				return;
			case FieldType.String:
				this.WriteStringNoTag((string)value);
				return;
			case FieldType.Group:
				this.WriteGroupNoTag((IMessageLite)value);
				return;
			case FieldType.Message:
				this.WriteMessageNoTag((IMessageLite)value);
				return;
			case FieldType.Bytes:
				this.WriteBytesNoTag((ByteString)value);
				return;
			case FieldType.UInt32:
				this.WriteUInt32NoTag((uint)value);
				return;
			case FieldType.SFixed32:
				this.WriteSFixed32NoTag((int)value);
				return;
			case FieldType.SFixed64:
				this.WriteSFixed64NoTag((long)value);
				return;
			case FieldType.SInt32:
				this.WriteSInt32NoTag((int)value);
				return;
			case FieldType.SInt64:
				this.WriteSInt64NoTag((long)value);
				return;
			case FieldType.Enum:
				if (value is Enum)
				{
					this.WriteEnumNoTag((int)value);
					return;
				}
				this.WriteEnumNoTag(((IEnumLite)value).Number);
				return;
			default:
				return;
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00004075 File Offset: 0x00002275
		public void WriteDoubleNoTag(double value)
		{
			this.WriteRawLittleEndian64((ulong)BitConverter.DoubleToInt64Bits(value));
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00004084 File Offset: 0x00002284
		public void WriteFloatNoTag(float value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				ByteArray.Reverse(bytes);
			}
			if (this.limit - this.position >= 4)
			{
				this.buffer[this.position++] = bytes[0];
				this.buffer[this.position++] = bytes[1];
				this.buffer[this.position++] = bytes[2];
				this.buffer[this.position++] = bytes[3];
				return;
			}
			this.WriteRawBytes(bytes, 0, 4);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000412D File Offset: 0x0000232D
		[CLSCompliant(false)]
		public void WriteUInt64NoTag(ulong value)
		{
			this.WriteRawVarint64(value);
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00004136 File Offset: 0x00002336
		public void WriteInt64NoTag(long value)
		{
			this.WriteRawVarint64((ulong)value);
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000413F File Offset: 0x0000233F
		public void WriteInt32NoTag(int value)
		{
			if (value >= 0)
			{
				this.WriteRawVarint32((uint)value);
				return;
			}
			this.WriteRawVarint64((ulong)((long)value));
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00004155 File Offset: 0x00002355
		[CLSCompliant(false)]
		public void WriteFixed64NoTag(ulong value)
		{
			this.WriteRawLittleEndian64(value);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000415E File Offset: 0x0000235E
		[CLSCompliant(false)]
		public void WriteFixed32NoTag(uint value)
		{
			this.WriteRawLittleEndian32(value);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00004167 File Offset: 0x00002367
		public void WriteBoolNoTag(bool value)
		{
			this.WriteRawByte(value ? 1 : 0);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00004178 File Offset: 0x00002378
		public void WriteStringNoTag(string value)
		{
			int byteCount = Encoding.UTF8.GetByteCount(value);
			this.WriteRawVarint32((uint)byteCount);
			if (this.limit - this.position >= byteCount)
			{
				Encoding.UTF8.GetBytes(value, 0, value.Length, this.buffer, this.position);
				this.position += byteCount;
				return;
			}
			byte[] bytes = Encoding.UTF8.GetBytes(value);
			this.WriteRawBytes(bytes);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x000041E9 File Offset: 0x000023E9
		public void WriteGroupNoTag(IMessageLite value)
		{
			value.WriteTo(this);
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x000041F2 File Offset: 0x000023F2
		public void WriteMessageNoTag(IMessageLite value)
		{
			this.WriteRawVarint32((uint)value.SerializedSize);
			value.WriteTo(this);
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00004207 File Offset: 0x00002407
		public void WriteBytesNoTag(ByteString value)
		{
			this.WriteRawVarint32((uint)value.Length);
			value.WriteRawBytesTo(this);
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000421C File Offset: 0x0000241C
		[CLSCompliant(false)]
		public void WriteUInt32NoTag(uint value)
		{
			this.WriteRawVarint32(value);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00004225 File Offset: 0x00002425
		public void WriteEnumNoTag(int value)
		{
			this.WriteInt32NoTag(value);
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000422E File Offset: 0x0000242E
		public void WriteSFixed32NoTag(int value)
		{
			this.WriteRawLittleEndian32((uint)value);
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00004237 File Offset: 0x00002437
		public void WriteSFixed64NoTag(long value)
		{
			this.WriteRawLittleEndian64((ulong)value);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00004240 File Offset: 0x00002440
		public void WriteSInt32NoTag(int value)
		{
			this.WriteRawVarint32(CodedOutputStream.EncodeZigZag32(value));
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000424E File Offset: 0x0000244E
		public void WriteSInt64NoTag(long value)
		{
			this.WriteRawVarint64(CodedOutputStream.EncodeZigZag64(value));
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000425C File Offset: 0x0000245C
		public void WriteArray(FieldType fieldType, int fieldNumber, string fieldName, IEnumerable list)
		{
			foreach (object value in list)
			{
				this.WriteField(fieldType, fieldNumber, fieldName, value);
			}
		}

		// Token: 0x060001BD RID: 445 RVA: 0x000042B0 File Offset: 0x000024B0
		public void WriteGroupArray<T>(int fieldNumber, string fieldName, IEnumerable<T> list) where T : IMessageLite
		{
			foreach (T t in list)
			{
				IMessageLite value = t;
				this.WriteGroup(fieldNumber, fieldName, value);
			}
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00004300 File Offset: 0x00002500
		public void WriteMessageArray<T>(int fieldNumber, string fieldName, IEnumerable<T> list) where T : IMessageLite
		{
			foreach (T t in list)
			{
				IMessageLite value = t;
				this.WriteMessage(fieldNumber, fieldName, value);
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00004350 File Offset: 0x00002550
		public void WriteStringArray(int fieldNumber, string fieldName, IEnumerable<string> list)
		{
			foreach (string value in list)
			{
				this.WriteString(fieldNumber, fieldName, value);
			}
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000439C File Offset: 0x0000259C
		public void WriteBytesArray(int fieldNumber, string fieldName, IEnumerable<ByteString> list)
		{
			foreach (ByteString value in list)
			{
				this.WriteBytes(fieldNumber, fieldName, value);
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x000043E8 File Offset: 0x000025E8
		public void WriteBoolArray(int fieldNumber, string fieldName, IEnumerable<bool> list)
		{
			foreach (bool value in list)
			{
				this.WriteBool(fieldNumber, fieldName, value);
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00004434 File Offset: 0x00002634
		public void WriteInt32Array(int fieldNumber, string fieldName, IEnumerable<int> list)
		{
			foreach (int value in list)
			{
				this.WriteInt32(fieldNumber, fieldName, value);
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00004480 File Offset: 0x00002680
		public void WriteSInt32Array(int fieldNumber, string fieldName, IEnumerable<int> list)
		{
			foreach (int value in list)
			{
				this.WriteSInt32(fieldNumber, fieldName, value);
			}
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x000044CC File Offset: 0x000026CC
		public void WriteUInt32Array(int fieldNumber, string fieldName, IEnumerable<uint> list)
		{
			foreach (uint value in list)
			{
				this.WriteUInt32(fieldNumber, fieldName, value);
			}
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00004518 File Offset: 0x00002718
		public void WriteFixed32Array(int fieldNumber, string fieldName, IEnumerable<uint> list)
		{
			foreach (uint value in list)
			{
				this.WriteFixed32(fieldNumber, fieldName, value);
			}
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00004564 File Offset: 0x00002764
		public void WriteSFixed32Array(int fieldNumber, string fieldName, IEnumerable<int> list)
		{
			foreach (int value in list)
			{
				this.WriteSFixed32(fieldNumber, fieldName, value);
			}
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x000045B0 File Offset: 0x000027B0
		public void WriteInt64Array(int fieldNumber, string fieldName, IEnumerable<long> list)
		{
			foreach (long value in list)
			{
				this.WriteInt64(fieldNumber, fieldName, value);
			}
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x000045FC File Offset: 0x000027FC
		public void WriteSInt64Array(int fieldNumber, string fieldName, IEnumerable<long> list)
		{
			foreach (long value in list)
			{
				this.WriteSInt64(fieldNumber, fieldName, value);
			}
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00004648 File Offset: 0x00002848
		public void WriteUInt64Array(int fieldNumber, string fieldName, IEnumerable<ulong> list)
		{
			foreach (ulong value in list)
			{
				this.WriteUInt64(fieldNumber, fieldName, value);
			}
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00004694 File Offset: 0x00002894
		public void WriteFixed64Array(int fieldNumber, string fieldName, IEnumerable<ulong> list)
		{
			foreach (ulong value in list)
			{
				this.WriteFixed64(fieldNumber, fieldName, value);
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x000046E0 File Offset: 0x000028E0
		public void WriteSFixed64Array(int fieldNumber, string fieldName, IEnumerable<long> list)
		{
			foreach (long value in list)
			{
				this.WriteSFixed64(fieldNumber, fieldName, value);
			}
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000472C File Offset: 0x0000292C
		public void WriteDoubleArray(int fieldNumber, string fieldName, IEnumerable<double> list)
		{
			foreach (double num in list)
			{
				double value = num;
				this.WriteDouble(fieldNumber, fieldName, value);
			}
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00004778 File Offset: 0x00002978
		public void WriteFloatArray(int fieldNumber, string fieldName, IEnumerable<float> list)
		{
			foreach (float num in list)
			{
				float value = num;
				this.WriteFloat(fieldNumber, fieldName, value);
			}
		}

		// Token: 0x060001CE RID: 462 RVA: 0x000047C4 File Offset: 0x000029C4
		[CLSCompliant(false)]
		public void WriteEnumArray<T>(int fieldNumber, string fieldName, IEnumerable<T> list) where T : struct, IComparable, IFormattable, IConvertible
		{
			if (list is ICastArray)
			{
				using (IEnumerator<int> enumerator = ((ICastArray)list).CastArray<int>().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						int value = enumerator.Current;
						this.WriteEnum(fieldNumber, fieldName, value, null);
					}
					return;
				}
			}
			foreach (T t in list)
			{
				object obj = t;
				this.WriteEnum(fieldNumber, fieldName, (int)obj, null);
			}
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00004868 File Offset: 0x00002A68
		public void WritePackedArray(FieldType fieldType, int fieldNumber, string fieldName, IEnumerable list)
		{
			int num = 0;
			foreach (object value in list)
			{
				num += CodedOutputStream.ComputeFieldSizeNoTag(fieldType, value);
			}
			this.WriteTag(fieldNumber, WireFormat.WireType.LengthDelimited);
			this.WriteRawVarint32((uint)num);
			foreach (object value2 in list)
			{
				this.WriteFieldNoTag(fieldType, value2);
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00004918 File Offset: 0x00002B18
		public void WritePackedGroupArray<T>(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<T> list) where T : IMessageLite
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.LengthDelimited);
			this.WriteRawVarint32((uint)calculatedSize);
			foreach (T t in list)
			{
				IMessageLite value = t;
				this.WriteGroupNoTag(value);
			}
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00004978 File Offset: 0x00002B78
		public void WritePackedMessageArray<T>(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<T> list) where T : IMessageLite
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.LengthDelimited);
			this.WriteRawVarint32((uint)calculatedSize);
			foreach (T t in list)
			{
				IMessageLite value = t;
				this.WriteMessageNoTag(value);
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x000049D8 File Offset: 0x00002BD8
		public void WritePackedStringArray(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<string> list)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.LengthDelimited);
			this.WriteRawVarint32((uint)calculatedSize);
			foreach (string value in list)
			{
				this.WriteStringNoTag(value);
			}
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00004A30 File Offset: 0x00002C30
		public void WritePackedBytesArray(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<ByteString> list)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.LengthDelimited);
			this.WriteRawVarint32((uint)calculatedSize);
			foreach (ByteString value in list)
			{
				this.WriteBytesNoTag(value);
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00004A88 File Offset: 0x00002C88
		public void WritePackedBoolArray(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<bool> list)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.LengthDelimited);
			this.WriteRawVarint32((uint)calculatedSize);
			foreach (bool value in list)
			{
				this.WriteBoolNoTag(value);
			}
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00004AE0 File Offset: 0x00002CE0
		public void WritePackedInt32Array(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<int> list)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.LengthDelimited);
			this.WriteRawVarint32((uint)calculatedSize);
			foreach (int value in list)
			{
				this.WriteInt32NoTag(value);
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00004B38 File Offset: 0x00002D38
		public void WritePackedSInt32Array(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<int> list)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.LengthDelimited);
			this.WriteRawVarint32((uint)calculatedSize);
			foreach (int value in list)
			{
				this.WriteSInt32NoTag(value);
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00004B90 File Offset: 0x00002D90
		public void WritePackedUInt32Array(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<uint> list)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.LengthDelimited);
			this.WriteRawVarint32((uint)calculatedSize);
			foreach (uint value in list)
			{
				this.WriteUInt32NoTag(value);
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00004BE8 File Offset: 0x00002DE8
		public void WritePackedFixed32Array(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<uint> list)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.LengthDelimited);
			this.WriteRawVarint32((uint)calculatedSize);
			foreach (uint value in list)
			{
				this.WriteFixed32NoTag(value);
			}
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00004C40 File Offset: 0x00002E40
		public void WritePackedSFixed32Array(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<int> list)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.LengthDelimited);
			this.WriteRawVarint32((uint)calculatedSize);
			foreach (int value in list)
			{
				this.WriteSFixed32NoTag(value);
			}
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00004C98 File Offset: 0x00002E98
		public void WritePackedInt64Array(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<long> list)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.LengthDelimited);
			this.WriteRawVarint32((uint)calculatedSize);
			foreach (long value in list)
			{
				this.WriteInt64NoTag(value);
			}
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00004CF0 File Offset: 0x00002EF0
		public void WritePackedSInt64Array(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<long> list)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.LengthDelimited);
			this.WriteRawVarint32((uint)calculatedSize);
			foreach (long value in list)
			{
				this.WriteSInt64NoTag(value);
			}
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00004D48 File Offset: 0x00002F48
		public void WritePackedUInt64Array(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<ulong> list)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.LengthDelimited);
			this.WriteRawVarint32((uint)calculatedSize);
			foreach (ulong value in list)
			{
				this.WriteUInt64NoTag(value);
			}
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00004DA0 File Offset: 0x00002FA0
		public void WritePackedFixed64Array(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<ulong> list)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.LengthDelimited);
			this.WriteRawVarint32((uint)calculatedSize);
			foreach (ulong value in list)
			{
				this.WriteFixed64NoTag(value);
			}
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00004DF8 File Offset: 0x00002FF8
		public void WritePackedSFixed64Array(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<long> list)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.LengthDelimited);
			this.WriteRawVarint32((uint)calculatedSize);
			foreach (long value in list)
			{
				this.WriteSFixed64NoTag(value);
			}
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00004E50 File Offset: 0x00003050
		public void WritePackedDoubleArray(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<double> list)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.LengthDelimited);
			this.WriteRawVarint32((uint)calculatedSize);
			foreach (double num in list)
			{
				double value = num;
				this.WriteDoubleNoTag(value);
			}
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00004EAC File Offset: 0x000030AC
		public void WritePackedFloatArray(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<float> list)
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.LengthDelimited);
			this.WriteRawVarint32((uint)calculatedSize);
			foreach (float num in list)
			{
				float value = num;
				this.WriteFloatNoTag(value);
			}
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00004F08 File Offset: 0x00003108
		[CLSCompliant(false)]
		public void WritePackedEnumArray<T>(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<T> list) where T : struct, IComparable, IFormattable, IConvertible
		{
			this.WriteTag(fieldNumber, WireFormat.WireType.LengthDelimited);
			this.WriteRawVarint32((uint)calculatedSize);
			if (list is ICastArray)
			{
				using (IEnumerator<int> enumerator = ((ICastArray)list).CastArray<int>().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						int value = enumerator.Current;
						this.WriteEnumNoTag(value);
					}
					return;
				}
			}
			foreach (T t in list)
			{
				object obj = t;
				this.WriteEnumNoTag((int)obj);
			}
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00004FB8 File Offset: 0x000031B8
		[CLSCompliant(false)]
		public void WriteTag(int fieldNumber, WireFormat.WireType type)
		{
			this.WriteRawVarint32(WireFormat.MakeTag(fieldNumber, type));
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00004FC8 File Offset: 0x000031C8
		[CLSCompliant(false)]
		public void WriteRawVarint32(uint value)
		{
			while (value > 127U)
			{
				if (this.position >= this.limit)
				{
					break;
				}
				this.buffer[this.position++] = (byte)((value & 127U) | 128U);
				value >>= 7;
			}
			while (value > 127U)
			{
				this.WriteRawByte((byte)((value & 127U) | 128U));
				value >>= 7;
			}
			if (this.position < this.limit)
			{
				this.buffer[this.position++] = (byte)value;
				return;
			}
			this.WriteRawByte((byte)value);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00005060 File Offset: 0x00003260
		[CLSCompliant(false)]
		public void WriteRawVarint64(ulong value)
		{
			while (value > 127UL)
			{
				if (this.position >= this.limit)
				{
					break;
				}
				this.buffer[this.position++] = (byte)((value & 127UL) | 128UL);
				value >>= 7;
			}
			while (value > 127UL)
			{
				this.WriteRawByte((byte)((value & 127UL) | 128UL));
				value >>= 7;
			}
			if (this.position < this.limit)
			{
				this.buffer[this.position++] = (byte)value;
				return;
			}
			this.WriteRawByte((byte)value);
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00005100 File Offset: 0x00003300
		[CLSCompliant(false)]
		public void WriteRawLittleEndian32(uint value)
		{
			if (this.position + 4 > this.limit)
			{
				this.WriteRawByte((byte)value);
				this.WriteRawByte((byte)(value >> 8));
				this.WriteRawByte((byte)(value >> 16));
				this.WriteRawByte((byte)(value >> 24));
				return;
			}
			this.buffer[this.position++] = (byte)value;
			this.buffer[this.position++] = (byte)(value >> 8);
			this.buffer[this.position++] = (byte)(value >> 16);
			this.buffer[this.position++] = (byte)(value >> 24);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x000051B8 File Offset: 0x000033B8
		[CLSCompliant(false)]
		public void WriteRawLittleEndian64(ulong value)
		{
			if (this.position + 8 > this.limit)
			{
				this.WriteRawByte((byte)value);
				this.WriteRawByte((byte)(value >> 8));
				this.WriteRawByte((byte)(value >> 16));
				this.WriteRawByte((byte)(value >> 24));
				this.WriteRawByte((byte)(value >> 32));
				this.WriteRawByte((byte)(value >> 40));
				this.WriteRawByte((byte)(value >> 48));
				this.WriteRawByte((byte)(value >> 56));
				return;
			}
			this.buffer[this.position++] = (byte)value;
			this.buffer[this.position++] = (byte)(value >> 8);
			this.buffer[this.position++] = (byte)(value >> 16);
			this.buffer[this.position++] = (byte)(value >> 24);
			this.buffer[this.position++] = (byte)(value >> 32);
			this.buffer[this.position++] = (byte)(value >> 40);
			this.buffer[this.position++] = (byte)(value >> 48);
			this.buffer[this.position++] = (byte)(value >> 56);
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00005318 File Offset: 0x00003518
		public void WriteRawByte(byte value)
		{
			if (this.position == this.limit)
			{
				this.RefreshBuffer();
			}
			this.buffer[this.position++] = value;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00005352 File Offset: 0x00003552
		[CLSCompliant(false)]
		public void WriteRawByte(uint value)
		{
			this.WriteRawByte((byte)value);
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000535C File Offset: 0x0000355C
		public void WriteRawBytes(byte[] value)
		{
			this.WriteRawBytes(value, 0, value.Length);
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000536C File Offset: 0x0000356C
		public void WriteRawBytes(byte[] value, int offset, int length)
		{
			if (this.limit - this.position >= length)
			{
				ByteArray.Copy(value, offset, this.buffer, this.position, length);
				this.position += length;
				return;
			}
			int num = this.limit - this.position;
			ByteArray.Copy(value, offset, this.buffer, this.position, num);
			offset += num;
			length -= num;
			this.position = this.limit;
			this.RefreshBuffer();
			if (length <= this.limit)
			{
				ByteArray.Copy(value, offset, this.buffer, 0, length);
				this.position = length;
				return;
			}
			this.output.Write(value, offset, length);
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00005418 File Offset: 0x00003618
		[CLSCompliant(false)]
		public static uint EncodeZigZag32(int n)
		{
			return (uint)(n << 1 ^ n >> 31);
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00005422 File Offset: 0x00003622
		[CLSCompliant(false)]
		public static ulong EncodeZigZag64(long n)
		{
			return (ulong)(n << 1 ^ n >> 63);
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000542C File Offset: 0x0000362C
		private void RefreshBuffer()
		{
			if (this.output == null)
			{
				throw new CodedOutputStream.OutOfSpaceException();
			}
			this.output.Write(this.buffer, 0, this.position);
			this.position = 0;
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000545B File Offset: 0x0000365B
		public void Flush()
		{
			if (this.output != null)
			{
				this.RefreshBuffer();
			}
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000546B File Offset: 0x0000366B
		public void CheckNoSpaceLeft()
		{
			if (this.SpaceLeft != 0)
			{
				throw new InvalidOperationException("Did not write as much data as expected.");
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x00005480 File Offset: 0x00003680
		public int SpaceLeft
		{
			get
			{
				if (this.output == null)
				{
					return this.limit - this.position;
				}
				throw new InvalidOperationException("SpaceLeft can only be called on CodedOutputStreams that are writing to a flat array.");
			}
		}

		// Token: 0x04000012 RID: 18
		private const int LittleEndian64Size = 8;

		// Token: 0x04000013 RID: 19
		private const int LittleEndian32Size = 4;

		// Token: 0x04000014 RID: 20
		public static readonly int DefaultBufferSize = 4096;

		// Token: 0x04000015 RID: 21
		private readonly byte[] buffer;

		// Token: 0x04000016 RID: 22
		private readonly int limit;

		// Token: 0x04000017 RID: 23
		private int position;

		// Token: 0x04000018 RID: 24
		private readonly Stream output;

		// Token: 0x0200001C RID: 28
		public sealed class OutOfSpaceException : IOException
		{
			// Token: 0x060001F2 RID: 498 RVA: 0x000054AE File Offset: 0x000036AE
			internal OutOfSpaceException() : base("CodedOutputStream was writing to a flat byte array and ran out of space.")
			{
			}
		}
	}
}
