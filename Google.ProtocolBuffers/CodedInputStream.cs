using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000032 RID: 50
	public sealed class CodedInputStream : ICodedInputStream
	{
		// Token: 0x060002E6 RID: 742 RVA: 0x000073B5 File Offset: 0x000055B5
		public static CodedInputStream CreateInstance(Stream input)
		{
			return new CodedInputStream(input);
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x000073BD File Offset: 0x000055BD
		public static CodedInputStream CreateInstance(byte[] buf)
		{
			return new CodedInputStream(buf, 0, buf.Length);
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x000073C9 File Offset: 0x000055C9
		public static CodedInputStream CreateInstance(byte[] buf, int offset, int length)
		{
			return new CodedInputStream(buf, offset, length);
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x000073D4 File Offset: 0x000055D4
		private CodedInputStream(byte[] buffer, int offset, int length)
		{
			this.buffer = buffer;
			this.bufferPos = offset;
			this.bufferSize = offset + length;
			this.input = null;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00007424 File Offset: 0x00005624
		private CodedInputStream(Stream input)
		{
			this.buffer = new byte[4096];
			this.bufferSize = 0;
			this.input = input;
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00007473 File Offset: 0x00005673
		void ICodedInputStream.ReadMessageStart()
		{
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00007475 File Offset: 0x00005675
		void ICodedInputStream.ReadMessageEnd()
		{
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00007477 File Offset: 0x00005677
		[CLSCompliant(false)]
		public void CheckLastTagWas(uint value)
		{
			if (this.lastTag != value)
			{
				throw InvalidProtocolBufferException.InvalidEndTag();
			}
		}

		// Token: 0x060002EE RID: 750 RVA: 0x00007488 File Offset: 0x00005688
		[CLSCompliant(false)]
		public bool PeekNextTag(out uint fieldTag, out string fieldName)
		{
			if (this.hasNextTag)
			{
				fieldName = null;
				fieldTag = this.nextTag;
				return true;
			}
			uint num = this.lastTag;
			this.hasNextTag = this.ReadTag(out this.nextTag, out fieldName);
			this.lastTag = num;
			fieldTag = this.nextTag;
			return this.hasNextTag;
		}

		// Token: 0x060002EF RID: 751 RVA: 0x000074DC File Offset: 0x000056DC
		[CLSCompliant(false)]
		public bool ReadTag(out uint fieldTag, out string fieldName)
		{
			fieldName = null;
			if (this.hasNextTag)
			{
				fieldTag = this.nextTag;
				this.lastTag = fieldTag;
				this.hasNextTag = false;
				return true;
			}
			if (this.IsAtEnd)
			{
				fieldTag = 0U;
				this.lastTag = fieldTag;
				return false;
			}
			fieldTag = this.ReadRawVarint32();
			this.lastTag = fieldTag;
			if (this.lastTag == 0U)
			{
				throw InvalidProtocolBufferException.InvalidTag();
			}
			return true;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00007541 File Offset: 0x00005741
		public bool ReadDouble(ref double value)
		{
			value = BitConverter.Int64BitsToDouble((long)this.ReadRawLittleEndian64());
			return true;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00007554 File Offset: 0x00005754
		public bool ReadFloat(ref float value)
		{
			if (BitConverter.IsLittleEndian && 4 <= this.bufferSize - this.bufferPos)
			{
				value = BitConverter.ToSingle(this.buffer, this.bufferPos);
				this.bufferPos += 4;
			}
			else
			{
				byte[] array = this.ReadRawBytes(4);
				if (!BitConverter.IsLittleEndian)
				{
					ByteArray.Reverse(array);
				}
				value = BitConverter.ToSingle(array, 0);
			}
			return true;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x000075BA File Offset: 0x000057BA
		[CLSCompliant(false)]
		public bool ReadUInt64(ref ulong value)
		{
			value = this.ReadRawVarint64();
			return true;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x000075C5 File Offset: 0x000057C5
		public bool ReadInt64(ref long value)
		{
			value = (long)this.ReadRawVarint64();
			return true;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x000075D0 File Offset: 0x000057D0
		public bool ReadInt32(ref int value)
		{
			value = (int)this.ReadRawVarint32();
			return true;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x000075DB File Offset: 0x000057DB
		[CLSCompliant(false)]
		public bool ReadFixed64(ref ulong value)
		{
			value = this.ReadRawLittleEndian64();
			return true;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x000075E6 File Offset: 0x000057E6
		[CLSCompliant(false)]
		public bool ReadFixed32(ref uint value)
		{
			value = this.ReadRawLittleEndian32();
			return true;
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x000075F1 File Offset: 0x000057F1
		public bool ReadBool(ref bool value)
		{
			value = (this.ReadRawVarint32() != 0U);
			return true;
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x00007604 File Offset: 0x00005804
		public bool ReadString(ref string value)
		{
			int num = (int)this.ReadRawVarint32();
			if (num == 0)
			{
				value = "";
				return true;
			}
			if (num <= this.bufferSize - this.bufferPos)
			{
				string @string = Encoding.UTF8.GetString(this.buffer, this.bufferPos, num);
				this.bufferPos += num;
				value = @string;
				return true;
			}
			value = Encoding.UTF8.GetString(this.ReadRawBytes(num), 0, num);
			return true;
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x00007678 File Offset: 0x00005878
		public void ReadGroup(int fieldNumber, IBuilderLite builder, ExtensionRegistry extensionRegistry)
		{
			if (this.recursionDepth >= this.recursionLimit)
			{
				throw InvalidProtocolBufferException.RecursionLimitExceeded();
			}
			this.recursionDepth++;
			builder.WeakMergeFrom(this, extensionRegistry);
			this.CheckLastTagWas(WireFormat.MakeTag(fieldNumber, WireFormat.WireType.EndGroup));
			this.recursionDepth--;
		}

		// Token: 0x060002FA RID: 762 RVA: 0x000076CC File Offset: 0x000058CC
		[Obsolete]
		public void ReadUnknownGroup(int fieldNumber, IBuilderLite builder)
		{
			if (this.recursionDepth >= this.recursionLimit)
			{
				throw InvalidProtocolBufferException.RecursionLimitExceeded();
			}
			this.recursionDepth++;
			builder.WeakMergeFrom(this);
			this.CheckLastTagWas(WireFormat.MakeTag(fieldNumber, WireFormat.WireType.EndGroup));
			this.recursionDepth--;
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00007720 File Offset: 0x00005920
		public void ReadMessage(IBuilderLite builder, ExtensionRegistry extensionRegistry)
		{
			int byteLimit = (int)this.ReadRawVarint32();
			if (this.recursionDepth >= this.recursionLimit)
			{
				throw InvalidProtocolBufferException.RecursionLimitExceeded();
			}
			int oldLimit = this.PushLimit(byteLimit);
			this.recursionDepth++;
			builder.WeakMergeFrom(this, extensionRegistry);
			this.CheckLastTagWas(0U);
			this.recursionDepth--;
			this.PopLimit(oldLimit);
		}

		// Token: 0x060002FC RID: 764 RVA: 0x00007784 File Offset: 0x00005984
		public bool ReadBytes(ref ByteString value)
		{
			int num = (int)this.ReadRawVarint32();
			if (num < this.bufferSize - this.bufferPos && num > 0)
			{
				ByteString byteString = ByteString.CopyFrom(this.buffer, this.bufferPos, num);
				this.bufferPos += num;
				value = byteString;
				return true;
			}
			value = ByteString.AttachBytes(this.ReadRawBytes(num));
			return true;
		}

		// Token: 0x060002FD RID: 765 RVA: 0x000077E1 File Offset: 0x000059E1
		[CLSCompliant(false)]
		public bool ReadUInt32(ref uint value)
		{
			value = this.ReadRawVarint32();
			return true;
		}

		// Token: 0x060002FE RID: 766 RVA: 0x000077EC File Offset: 0x000059EC
		public bool ReadEnum(ref IEnumLite value, out object unknown, IEnumLiteMap mapping)
		{
			int num = (int)this.ReadRawVarint32();
			value = mapping.FindValueByNumber(num);
			if (value != null)
			{
				unknown = null;
				return true;
			}
			unknown = num;
			return false;
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000781C File Offset: 0x00005A1C
		[CLSCompliant(false)]
		public bool ReadEnum<T>(ref T value, out object unknown) where T : struct, IComparable, IFormattable, IConvertible
		{
			int num = (int)this.ReadRawVarint32();
			if (Enum.IsDefined(typeof(T), num))
			{
				unknown = null;
				value = (T)((object)num);
				return true;
			}
			unknown = num;
			return false;
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00007866 File Offset: 0x00005A66
		public bool ReadSFixed32(ref int value)
		{
			value = (int)this.ReadRawLittleEndian32();
			return true;
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00007871 File Offset: 0x00005A71
		public bool ReadSFixed64(ref long value)
		{
			value = (long)this.ReadRawLittleEndian64();
			return true;
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000787C File Offset: 0x00005A7C
		public bool ReadSInt32(ref int value)
		{
			value = CodedInputStream.DecodeZigZag32(this.ReadRawVarint32());
			return true;
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000788C File Offset: 0x00005A8C
		public bool ReadSInt64(ref long value)
		{
			value = CodedInputStream.DecodeZigZag64(this.ReadRawVarint64());
			return true;
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000789C File Offset: 0x00005A9C
		private bool BeginArray(uint fieldTag, out bool isPacked, out int oldLimit)
		{
			isPacked = (WireFormat.GetTagWireType(fieldTag) == WireFormat.WireType.LengthDelimited);
			if (!isPacked)
			{
				oldLimit = -1;
				return true;
			}
			int num = (int)(this.ReadRawVarint32() & 2147483647U);
			if (num > 0)
			{
				oldLimit = this.PushLimit(num);
				return true;
			}
			oldLimit = -1;
			return false;
		}

		// Token: 0x06000305 RID: 773 RVA: 0x000078E0 File Offset: 0x00005AE0
		private bool ContinueArray(uint currentTag)
		{
			uint num;
			string text;
			if (this.PeekNextTag(out num, out text) && num == currentTag)
			{
				this.hasNextTag = false;
				return true;
			}
			return false;
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00007908 File Offset: 0x00005B08
		private bool ContinueArray(uint currentTag, bool packed, int oldLimit)
		{
			if (packed)
			{
				if (this.ReachedLimit)
				{
					this.PopLimit(oldLimit);
					return false;
				}
				return true;
			}
			else
			{
				uint num;
				string text;
				if (this.PeekNextTag(out num, out text) && num == currentTag)
				{
					this.hasNextTag = false;
					return true;
				}
				return false;
			}
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00007948 File Offset: 0x00005B48
		[CLSCompliant(false)]
		public void ReadPrimitiveArray(FieldType fieldType, uint fieldTag, string fieldName, ICollection<object> list)
		{
			WireFormat.WireType wireType = WireFormat.GetWireType(fieldType);
			WireFormat.WireType tagWireType = WireFormat.GetTagWireType(fieldTag);
			if (wireType != tagWireType && tagWireType == WireFormat.WireType.LengthDelimited)
			{
				int byteLimit = (int)(this.ReadRawVarint32() & 2147483647U);
				int oldLimit = this.PushLimit(byteLimit);
				while (!this.ReachedLimit)
				{
					object item = null;
					if (this.ReadPrimitiveField(fieldType, ref item))
					{
						list.Add(item);
					}
				}
				this.PopLimit(oldLimit);
				return;
			}
			object item2 = null;
			do
			{
				if (this.ReadPrimitiveField(fieldType, ref item2))
				{
					list.Add(item2);
				}
			}
			while (this.ContinueArray(fieldTag));
		}

		// Token: 0x06000308 RID: 776 RVA: 0x000079CC File Offset: 0x00005BCC
		[CLSCompliant(false)]
		public void ReadStringArray(uint fieldTag, string fieldName, ICollection<string> list)
		{
			string item = null;
			do
			{
				this.ReadString(ref item);
				list.Add(item);
			}
			while (this.ContinueArray(fieldTag));
		}

		// Token: 0x06000309 RID: 777 RVA: 0x000079F4 File Offset: 0x00005BF4
		[CLSCompliant(false)]
		public void ReadBytesArray(uint fieldTag, string fieldName, ICollection<ByteString> list)
		{
			ByteString item = null;
			do
			{
				this.ReadBytes(ref item);
				list.Add(item);
			}
			while (this.ContinueArray(fieldTag));
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00007A1C File Offset: 0x00005C1C
		[CLSCompliant(false)]
		public void ReadBoolArray(uint fieldTag, string fieldName, ICollection<bool> list)
		{
			bool packed;
			int oldLimit;
			if (this.BeginArray(fieldTag, out packed, out oldLimit))
			{
				bool item = false;
				do
				{
					this.ReadBool(ref item);
					list.Add(item);
				}
				while (this.ContinueArray(fieldTag, packed, oldLimit));
			}
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00007A54 File Offset: 0x00005C54
		[CLSCompliant(false)]
		public void ReadInt32Array(uint fieldTag, string fieldName, ICollection<int> list)
		{
			bool packed;
			int oldLimit;
			if (this.BeginArray(fieldTag, out packed, out oldLimit))
			{
				int item = 0;
				do
				{
					this.ReadInt32(ref item);
					list.Add(item);
				}
				while (this.ContinueArray(fieldTag, packed, oldLimit));
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00007A8C File Offset: 0x00005C8C
		[CLSCompliant(false)]
		public void ReadSInt32Array(uint fieldTag, string fieldName, ICollection<int> list)
		{
			bool packed;
			int oldLimit;
			if (this.BeginArray(fieldTag, out packed, out oldLimit))
			{
				int item = 0;
				do
				{
					this.ReadSInt32(ref item);
					list.Add(item);
				}
				while (this.ContinueArray(fieldTag, packed, oldLimit));
			}
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00007AC4 File Offset: 0x00005CC4
		[CLSCompliant(false)]
		public void ReadUInt32Array(uint fieldTag, string fieldName, ICollection<uint> list)
		{
			bool packed;
			int oldLimit;
			if (this.BeginArray(fieldTag, out packed, out oldLimit))
			{
				uint item = 0U;
				do
				{
					this.ReadUInt32(ref item);
					list.Add(item);
				}
				while (this.ContinueArray(fieldTag, packed, oldLimit));
			}
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00007AFC File Offset: 0x00005CFC
		[CLSCompliant(false)]
		public void ReadFixed32Array(uint fieldTag, string fieldName, ICollection<uint> list)
		{
			bool packed;
			int oldLimit;
			if (this.BeginArray(fieldTag, out packed, out oldLimit))
			{
				uint item = 0U;
				do
				{
					this.ReadFixed32(ref item);
					list.Add(item);
				}
				while (this.ContinueArray(fieldTag, packed, oldLimit));
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00007B34 File Offset: 0x00005D34
		[CLSCompliant(false)]
		public void ReadSFixed32Array(uint fieldTag, string fieldName, ICollection<int> list)
		{
			bool packed;
			int oldLimit;
			if (this.BeginArray(fieldTag, out packed, out oldLimit))
			{
				int item = 0;
				do
				{
					this.ReadSFixed32(ref item);
					list.Add(item);
				}
				while (this.ContinueArray(fieldTag, packed, oldLimit));
			}
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00007B6C File Offset: 0x00005D6C
		[CLSCompliant(false)]
		public void ReadInt64Array(uint fieldTag, string fieldName, ICollection<long> list)
		{
			bool packed;
			int oldLimit;
			if (this.BeginArray(fieldTag, out packed, out oldLimit))
			{
				long item = 0L;
				do
				{
					this.ReadInt64(ref item);
					list.Add(item);
				}
				while (this.ContinueArray(fieldTag, packed, oldLimit));
			}
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00007BA4 File Offset: 0x00005DA4
		[CLSCompliant(false)]
		public void ReadSInt64Array(uint fieldTag, string fieldName, ICollection<long> list)
		{
			bool packed;
			int oldLimit;
			if (this.BeginArray(fieldTag, out packed, out oldLimit))
			{
				long item = 0L;
				do
				{
					this.ReadSInt64(ref item);
					list.Add(item);
				}
				while (this.ContinueArray(fieldTag, packed, oldLimit));
			}
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00007BDC File Offset: 0x00005DDC
		[CLSCompliant(false)]
		public void ReadUInt64Array(uint fieldTag, string fieldName, ICollection<ulong> list)
		{
			bool packed;
			int oldLimit;
			if (this.BeginArray(fieldTag, out packed, out oldLimit))
			{
				ulong item = 0UL;
				do
				{
					this.ReadUInt64(ref item);
					list.Add(item);
				}
				while (this.ContinueArray(fieldTag, packed, oldLimit));
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00007C14 File Offset: 0x00005E14
		[CLSCompliant(false)]
		public void ReadFixed64Array(uint fieldTag, string fieldName, ICollection<ulong> list)
		{
			bool packed;
			int oldLimit;
			if (this.BeginArray(fieldTag, out packed, out oldLimit))
			{
				ulong item = 0UL;
				do
				{
					this.ReadFixed64(ref item);
					list.Add(item);
				}
				while (this.ContinueArray(fieldTag, packed, oldLimit));
			}
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00007C4C File Offset: 0x00005E4C
		[CLSCompliant(false)]
		public void ReadSFixed64Array(uint fieldTag, string fieldName, ICollection<long> list)
		{
			bool packed;
			int oldLimit;
			if (this.BeginArray(fieldTag, out packed, out oldLimit))
			{
				long item = 0L;
				do
				{
					this.ReadSFixed64(ref item);
					list.Add(item);
				}
				while (this.ContinueArray(fieldTag, packed, oldLimit));
			}
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00007C84 File Offset: 0x00005E84
		[CLSCompliant(false)]
		public void ReadDoubleArray(uint fieldTag, string fieldName, ICollection<double> list)
		{
			bool packed;
			int oldLimit;
			if (this.BeginArray(fieldTag, out packed, out oldLimit))
			{
				double item = 0.0;
				do
				{
					this.ReadDouble(ref item);
					list.Add(item);
				}
				while (this.ContinueArray(fieldTag, packed, oldLimit));
			}
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00007CC4 File Offset: 0x00005EC4
		[CLSCompliant(false)]
		public void ReadFloatArray(uint fieldTag, string fieldName, ICollection<float> list)
		{
			bool packed;
			int oldLimit;
			if (this.BeginArray(fieldTag, out packed, out oldLimit))
			{
				float item = 0f;
				do
				{
					this.ReadFloat(ref item);
					list.Add(item);
				}
				while (this.ContinueArray(fieldTag, packed, oldLimit));
			}
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00007D00 File Offset: 0x00005F00
		[CLSCompliant(false)]
		public void ReadEnumArray(uint fieldTag, string fieldName, ICollection<IEnumLite> list, out ICollection<object> unknown, IEnumLiteMap mapping)
		{
			unknown = null;
			IEnumLite item = null;
			WireFormat.WireType tagWireType = WireFormat.GetTagWireType(fieldTag);
			if (tagWireType == WireFormat.WireType.LengthDelimited)
			{
				int byteLimit = (int)(this.ReadRawVarint32() & 2147483647U);
				int oldLimit = this.PushLimit(byteLimit);
				while (!this.ReachedLimit)
				{
					object item2;
					if (this.ReadEnum(ref item, out item2, mapping))
					{
						list.Add(item);
					}
					else
					{
						if (unknown == null)
						{
							unknown = new List<object>();
						}
						unknown.Add(item2);
					}
				}
				this.PopLimit(oldLimit);
				return;
			}
			do
			{
				object item2;
				if (this.ReadEnum(ref item, out item2, mapping))
				{
					list.Add(item);
				}
				else
				{
					if (unknown == null)
					{
						unknown = new List<object>();
					}
					unknown.Add(item2);
				}
			}
			while (this.ContinueArray(fieldTag));
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00007DAC File Offset: 0x00005FAC
		[CLSCompliant(false)]
		public void ReadEnumArray<T>(uint fieldTag, string fieldName, ICollection<T> list, out ICollection<object> unknown) where T : struct, IComparable, IFormattable, IConvertible
		{
			unknown = null;
			T item = default(T);
			WireFormat.WireType tagWireType = WireFormat.GetTagWireType(fieldTag);
			if (tagWireType == WireFormat.WireType.LengthDelimited)
			{
				int byteLimit = (int)(this.ReadRawVarint32() & 2147483647U);
				int oldLimit = this.PushLimit(byteLimit);
				while (!this.ReachedLimit)
				{
					object item2;
					if (this.ReadEnum<T>(ref item, out item2))
					{
						list.Add(item);
					}
					else
					{
						if (unknown == null)
						{
							unknown = new List<object>();
						}
						unknown.Add(item2);
					}
				}
				this.PopLimit(oldLimit);
				return;
			}
			do
			{
				object item2;
				if (this.ReadEnum<T>(ref item, out item2))
				{
					list.Add(item);
				}
				else
				{
					if (unknown == null)
					{
						unknown = new List<object>();
					}
					unknown.Add(item2);
				}
			}
			while (this.ContinueArray(fieldTag));
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00007E58 File Offset: 0x00006058
		[CLSCompliant(false)]
		public void ReadMessageArray<T>(uint fieldTag, string fieldName, ICollection<T> list, T messageType, ExtensionRegistry registry) where T : IMessageLite
		{
			do
			{
				IBuilderLite builderLite = messageType.WeakCreateBuilderForType();
				this.ReadMessage(builderLite, registry);
				list.Add((T)((object)builderLite.WeakBuildPartial()));
			}
			while (this.ContinueArray(fieldTag));
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00007E98 File Offset: 0x00006098
		[CLSCompliant(false)]
		public void ReadGroupArray<T>(uint fieldTag, string fieldName, ICollection<T> list, T messageType, ExtensionRegistry registry) where T : IMessageLite
		{
			do
			{
				IBuilderLite builderLite = messageType.WeakCreateBuilderForType();
				this.ReadGroup(WireFormat.GetTagFieldNumber(fieldTag), builderLite, registry);
				list.Add((T)((object)builderLite.WeakBuildPartial()));
			}
			while (this.ContinueArray(fieldTag));
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00007EDC File Offset: 0x000060DC
		public bool ReadPrimitiveField(FieldType fieldType, ref object value)
		{
			switch (fieldType)
			{
			case FieldType.Double:
			{
				double num = 0.0;
				if (this.ReadDouble(ref num))
				{
					value = num;
					return true;
				}
				return false;
			}
			case FieldType.Float:
			{
				float num2 = 0f;
				if (this.ReadFloat(ref num2))
				{
					value = num2;
					return true;
				}
				return false;
			}
			case FieldType.Int64:
			{
				long num3 = 0L;
				if (this.ReadInt64(ref num3))
				{
					value = num3;
					return true;
				}
				return false;
			}
			case FieldType.UInt64:
			{
				ulong num4 = 0UL;
				if (this.ReadUInt64(ref num4))
				{
					value = num4;
					return true;
				}
				return false;
			}
			case FieldType.Int32:
			{
				int num5 = 0;
				if (this.ReadInt32(ref num5))
				{
					value = num5;
					return true;
				}
				return false;
			}
			case FieldType.Fixed64:
			{
				ulong num6 = 0UL;
				if (this.ReadFixed64(ref num6))
				{
					value = num6;
					return true;
				}
				return false;
			}
			case FieldType.Fixed32:
			{
				uint num7 = 0U;
				if (this.ReadFixed32(ref num7))
				{
					value = num7;
					return true;
				}
				return false;
			}
			case FieldType.Bool:
			{
				bool flag = false;
				if (this.ReadBool(ref flag))
				{
					value = flag;
					return true;
				}
				return false;
			}
			case FieldType.String:
			{
				string text = null;
				if (this.ReadString(ref text))
				{
					value = text;
					return true;
				}
				return false;
			}
			case FieldType.Group:
				throw new ArgumentException("ReadPrimitiveField() cannot handle nested groups.");
			case FieldType.Message:
				throw new ArgumentException("ReadPrimitiveField() cannot handle embedded messages.");
			case FieldType.Bytes:
			{
				ByteString byteString = null;
				if (this.ReadBytes(ref byteString))
				{
					value = byteString;
					return true;
				}
				return false;
			}
			case FieldType.UInt32:
			{
				uint num8 = 0U;
				if (this.ReadUInt32(ref num8))
				{
					value = num8;
					return true;
				}
				return false;
			}
			case FieldType.SFixed32:
			{
				int num9 = 0;
				if (this.ReadSFixed32(ref num9))
				{
					value = num9;
					return true;
				}
				return false;
			}
			case FieldType.SFixed64:
			{
				long num10 = 0L;
				if (this.ReadSFixed64(ref num10))
				{
					value = num10;
					return true;
				}
				return false;
			}
			case FieldType.SInt32:
			{
				int num11 = 0;
				if (this.ReadSInt32(ref num11))
				{
					value = num11;
					return true;
				}
				return false;
			}
			case FieldType.SInt64:
			{
				long num12 = 0L;
				if (this.ReadSInt64(ref num12))
				{
					value = num12;
					return true;
				}
				return false;
			}
			case FieldType.Enum:
				throw new ArgumentException("ReadPrimitiveField() cannot handle enums.");
			default:
				throw new ArgumentOutOfRangeException("Invalid field type " + fieldType);
			}
		}

		// Token: 0x0600031C RID: 796 RVA: 0x000080FC File Offset: 0x000062FC
		private uint SlowReadRawVarint32()
		{
			int num = (int)this.ReadRawByte();
			if (num < 128)
			{
				return (uint)num;
			}
			int num2 = num & 127;
			if ((num = (int)this.ReadRawByte()) < 128)
			{
				num2 |= num << 7;
			}
			else
			{
				num2 |= (num & 127) << 7;
				if ((num = (int)this.ReadRawByte()) < 128)
				{
					num2 |= num << 14;
				}
				else
				{
					num2 |= (num & 127) << 14;
					if ((num = (int)this.ReadRawByte()) < 128)
					{
						num2 |= num << 21;
					}
					else
					{
						num2 |= (num & 127) << 21;
						num2 |= (num = (int)this.ReadRawByte()) << 28;
						if (num >= 128)
						{
							for (int i = 0; i < 5; i++)
							{
								if (this.ReadRawByte() < 128)
								{
									return (uint)num2;
								}
							}
							throw InvalidProtocolBufferException.MalformedVarint();
						}
					}
				}
			}
			return (uint)num2;
		}

		// Token: 0x0600031D RID: 797 RVA: 0x000081C0 File Offset: 0x000063C0
		[CLSCompliant(false)]
		public uint ReadRawVarint32()
		{
			if (this.bufferPos + 5 > this.bufferSize)
			{
				return this.SlowReadRawVarint32();
			}
			int num = (int)this.buffer[this.bufferPos++];
			if (num < 128)
			{
				return (uint)num;
			}
			int num2 = num & 127;
			if ((num = (int)this.buffer[this.bufferPos++]) < 128)
			{
				num2 |= num << 7;
			}
			else
			{
				num2 |= (num & 127) << 7;
				if ((num = (int)this.buffer[this.bufferPos++]) < 128)
				{
					num2 |= num << 14;
				}
				else
				{
					num2 |= (num & 127) << 14;
					if ((num = (int)this.buffer[this.bufferPos++]) < 128)
					{
						num2 |= num << 21;
					}
					else
					{
						num2 |= (num & 127) << 21;
						num2 |= (num = (int)this.buffer[this.bufferPos++]) << 28;
						if (num >= 128)
						{
							for (int i = 0; i < 5; i++)
							{
								if (this.ReadRawByte() < 128)
								{
									return (uint)num2;
								}
							}
							throw InvalidProtocolBufferException.MalformedVarint();
						}
					}
				}
			}
			return (uint)num2;
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00008300 File Offset: 0x00006500
		[CLSCompliant(false)]
		public static uint ReadRawVarint32(Stream input)
		{
			int num = 0;
			int i;
			for (i = 0; i < 32; i += 7)
			{
				int num2 = input.ReadByte();
				if (num2 == -1)
				{
					throw InvalidProtocolBufferException.TruncatedMessage();
				}
				num |= (num2 & 127) << i;
				if ((num2 & 128) == 0)
				{
					return (uint)num;
				}
			}
			while (i < 64)
			{
				int num3 = input.ReadByte();
				if (num3 == -1)
				{
					throw InvalidProtocolBufferException.TruncatedMessage();
				}
				if ((num3 & 128) == 0)
				{
					return (uint)num;
				}
				i += 7;
			}
			throw InvalidProtocolBufferException.MalformedVarint();
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00008370 File Offset: 0x00006570
		[CLSCompliant(false)]
		public ulong ReadRawVarint64()
		{
			int i = 0;
			ulong num = 0UL;
			while (i < 64)
			{
				byte b = this.ReadRawByte();
				num |= (ulong)((ulong)((long)(b & 127)) << i);
				if ((b & 128) == 0)
				{
					return num;
				}
				i += 7;
			}
			throw InvalidProtocolBufferException.MalformedVarint();
		}

		// Token: 0x06000320 RID: 800 RVA: 0x000083B4 File Offset: 0x000065B4
		[CLSCompliant(false)]
		public uint ReadRawLittleEndian32()
		{
			uint num = (uint)this.ReadRawByte();
			uint num2 = (uint)this.ReadRawByte();
			uint num3 = (uint)this.ReadRawByte();
			uint num4 = (uint)this.ReadRawByte();
			return num | num2 << 8 | num3 << 16 | num4 << 24;
		}

		// Token: 0x06000321 RID: 801 RVA: 0x000083EC File Offset: 0x000065EC
		[CLSCompliant(false)]
		public ulong ReadRawLittleEndian64()
		{
			ulong num = (ulong)this.ReadRawByte();
			ulong num2 = (ulong)this.ReadRawByte();
			ulong num3 = (ulong)this.ReadRawByte();
			ulong num4 = (ulong)this.ReadRawByte();
			ulong num5 = (ulong)this.ReadRawByte();
			ulong num6 = (ulong)this.ReadRawByte();
			ulong num7 = (ulong)this.ReadRawByte();
			ulong num8 = (ulong)this.ReadRawByte();
			return num | num2 << 8 | num3 << 16 | num4 << 24 | num5 << 32 | num6 << 40 | num7 << 48 | num8 << 56;
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00008464 File Offset: 0x00006664
		[CLSCompliant(false)]
		public static int DecodeZigZag32(uint n)
		{
			return (int)(n >> 1 ^ -(int)(n & 1U));
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0000846E File Offset: 0x0000666E
		[CLSCompliant(false)]
		public static long DecodeZigZag64(ulong n)
		{
			return (long)(n >> 1 ^ -(long)(n & 1UL));
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0000847C File Offset: 0x0000667C
		public int SetRecursionLimit(int limit)
		{
			if (limit < 0)
			{
				throw new ArgumentOutOfRangeException("Recursion limit cannot be negative: " + limit);
			}
			int result = this.recursionLimit;
			this.recursionLimit = limit;
			return result;
		}

		// Token: 0x06000325 RID: 805 RVA: 0x000084B4 File Offset: 0x000066B4
		public int SetSizeLimit(int limit)
		{
			if (limit < 0)
			{
				throw new ArgumentOutOfRangeException("Size limit cannot be negative: " + limit);
			}
			int result = this.sizeLimit;
			this.sizeLimit = limit;
			return result;
		}

		// Token: 0x06000326 RID: 806 RVA: 0x000084EA File Offset: 0x000066EA
		public void ResetSizeCounter()
		{
			this.totalBytesRetired = 0;
		}

		// Token: 0x06000327 RID: 807 RVA: 0x000084F4 File Offset: 0x000066F4
		public int PushLimit(int byteLimit)
		{
			if (byteLimit < 0)
			{
				throw InvalidProtocolBufferException.NegativeSize();
			}
			byteLimit += this.totalBytesRetired + this.bufferPos;
			int num = this.currentLimit;
			if (byteLimit > num)
			{
				throw InvalidProtocolBufferException.TruncatedMessage();
			}
			this.currentLimit = byteLimit;
			this.RecomputeBufferSizeAfterLimit();
			return num;
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0000853C File Offset: 0x0000673C
		private void RecomputeBufferSizeAfterLimit()
		{
			this.bufferSize += this.bufferSizeAfterLimit;
			int num = this.totalBytesRetired + this.bufferSize;
			if (num > this.currentLimit)
			{
				this.bufferSizeAfterLimit = num - this.currentLimit;
				this.bufferSize -= this.bufferSizeAfterLimit;
				return;
			}
			this.bufferSizeAfterLimit = 0;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0000859C File Offset: 0x0000679C
		public void PopLimit(int oldLimit)
		{
			this.currentLimit = oldLimit;
			this.RecomputeBufferSizeAfterLimit();
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600032A RID: 810 RVA: 0x000085AC File Offset: 0x000067AC
		public bool ReachedLimit
		{
			get
			{
				if (this.currentLimit == 2147483647)
				{
					return false;
				}
				int num = this.totalBytesRetired + this.bufferPos;
				return num >= this.currentLimit;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600032B RID: 811 RVA: 0x000085E2 File Offset: 0x000067E2
		public bool IsAtEnd
		{
			get
			{
				return this.bufferPos == this.bufferSize && !this.RefillBuffer(false);
			}
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00008600 File Offset: 0x00006800
		private bool RefillBuffer(bool mustSucceed)
		{
			if (this.bufferPos < this.bufferSize)
			{
				throw new InvalidOperationException("RefillBuffer() called when buffer wasn't empty.");
			}
			if (this.totalBytesRetired + this.bufferSize == this.currentLimit)
			{
				if (mustSucceed)
				{
					throw InvalidProtocolBufferException.TruncatedMessage();
				}
				return false;
			}
			else
			{
				this.totalBytesRetired += this.bufferSize;
				this.bufferPos = 0;
				this.bufferSize = ((this.input == null) ? 0 : this.input.Read(this.buffer, 0, this.buffer.Length));
				if (this.bufferSize < 0)
				{
					throw new InvalidOperationException("Stream.Read returned a negative count");
				}
				if (this.bufferSize == 0)
				{
					if (mustSucceed)
					{
						throw InvalidProtocolBufferException.TruncatedMessage();
					}
					return false;
				}
				else
				{
					this.RecomputeBufferSizeAfterLimit();
					int num = this.totalBytesRetired + this.bufferSize + this.bufferSizeAfterLimit;
					if (num > this.sizeLimit || num < 0)
					{
						throw InvalidProtocolBufferException.SizeLimitExceeded();
					}
					return true;
				}
			}
		}

		// Token: 0x0600032D RID: 813 RVA: 0x000086E4 File Offset: 0x000068E4
		public byte ReadRawByte()
		{
			if (this.bufferPos == this.bufferSize)
			{
				this.RefillBuffer(true);
			}
			return this.buffer[this.bufferPos++];
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00008720 File Offset: 0x00006920
		public byte[] ReadRawBytes(int size)
		{
			if (size < 0)
			{
				throw InvalidProtocolBufferException.NegativeSize();
			}
			if (this.totalBytesRetired + this.bufferPos + size > this.currentLimit)
			{
				this.SkipRawBytes(this.currentLimit - this.totalBytesRetired - this.bufferPos);
				throw InvalidProtocolBufferException.TruncatedMessage();
			}
			if (size <= this.bufferSize - this.bufferPos)
			{
				byte[] array = new byte[size];
				ByteArray.Copy(this.buffer, this.bufferPos, array, 0, size);
				this.bufferPos += size;
				return array;
			}
			if (size < 4096)
			{
				byte[] array2 = new byte[size];
				int num = this.bufferSize - this.bufferPos;
				ByteArray.Copy(this.buffer, this.bufferPos, array2, 0, num);
				this.bufferPos = this.bufferSize;
				this.RefillBuffer(true);
				while (size - num > this.bufferSize)
				{
					Buffer.BlockCopy(this.buffer, 0, array2, num, this.bufferSize);
					num += this.bufferSize;
					this.bufferPos = this.bufferSize;
					this.RefillBuffer(true);
				}
				ByteArray.Copy(this.buffer, 0, array2, num, size - num);
				this.bufferPos = size - num;
				return array2;
			}
			int num2 = this.bufferPos;
			int num3 = this.bufferSize;
			this.totalBytesRetired += this.bufferSize;
			this.bufferPos = 0;
			this.bufferSize = 0;
			int i = size - (num3 - num2);
			List<byte[]> list = new List<byte[]>();
			while (i > 0)
			{
				byte[] array3 = new byte[Math.Min(i, 4096)];
				int num4;
				for (int j = 0; j < array3.Length; j += num4)
				{
					num4 = ((this.input == null) ? -1 : this.input.Read(array3, j, array3.Length - j));
					if (num4 <= 0)
					{
						throw InvalidProtocolBufferException.TruncatedMessage();
					}
					this.totalBytesRetired += num4;
				}
				i -= array3.Length;
				list.Add(array3);
			}
			byte[] array4 = new byte[size];
			int num5 = num3 - num2;
			ByteArray.Copy(this.buffer, num2, array4, 0, num5);
			foreach (byte[] array5 in list)
			{
				Buffer.BlockCopy(array5, 0, array4, num5, array5.Length);
				num5 += array5.Length;
			}
			return array4;
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00008980 File Offset: 0x00006B80
		[CLSCompliant(false)]
		public bool SkipField()
		{
			uint tag = this.lastTag;
			switch (WireFormat.GetTagWireType(tag))
			{
			case WireFormat.WireType.Varint:
				this.ReadRawVarint64();
				return true;
			case WireFormat.WireType.Fixed64:
				this.ReadRawLittleEndian64();
				return true;
			case WireFormat.WireType.LengthDelimited:
				this.SkipRawBytes((int)this.ReadRawVarint32());
				return true;
			case WireFormat.WireType.StartGroup:
				this.SkipMessage();
				this.CheckLastTagWas(WireFormat.MakeTag(WireFormat.GetTagFieldNumber(tag), WireFormat.WireType.EndGroup));
				return true;
			case WireFormat.WireType.EndGroup:
				return false;
			case WireFormat.WireType.Fixed32:
				this.ReadRawLittleEndian32();
				return true;
			default:
				throw InvalidProtocolBufferException.InvalidWireType();
			}
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00008A08 File Offset: 0x00006C08
		public void SkipMessage()
		{
			uint num;
			string text;
			while (this.ReadTag(out num, out text))
			{
				if (!this.SkipField())
				{
					return;
				}
			}
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00008A2C File Offset: 0x00006C2C
		public void SkipRawBytes(int size)
		{
			if (size < 0)
			{
				throw InvalidProtocolBufferException.NegativeSize();
			}
			if (this.totalBytesRetired + this.bufferPos + size > this.currentLimit)
			{
				this.SkipRawBytes(this.currentLimit - this.totalBytesRetired - this.bufferPos);
				throw InvalidProtocolBufferException.TruncatedMessage();
			}
			if (size <= this.bufferSize - this.bufferPos)
			{
				this.bufferPos += size;
				return;
			}
			int num = this.bufferSize - this.bufferPos;
			this.totalBytesRetired += num;
			this.bufferPos = 0;
			this.bufferSize = 0;
			if (num < size)
			{
				if (this.input == null)
				{
					throw InvalidProtocolBufferException.TruncatedMessage();
				}
				this.SkipImpl(size - num);
				this.totalBytesRetired += size - num;
			}
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00008AF0 File Offset: 0x00006CF0
		private void SkipImpl(int amountToSkip)
		{
			if (this.input.CanSeek)
			{
				long position = this.input.Position;
				this.input.Position += (long)amountToSkip;
				if (this.input.Position != position + (long)amountToSkip)
				{
					throw InvalidProtocolBufferException.TruncatedMessage();
				}
			}
			else
			{
				byte[] array = new byte[1024];
				while (amountToSkip > 0)
				{
					int num = this.input.Read(array, 0, array.Length);
					if (num <= 0)
					{
						throw InvalidProtocolBufferException.TruncatedMessage();
					}
					amountToSkip -= num;
				}
			}
		}

		// Token: 0x04000029 RID: 41
		internal const int DefaultRecursionLimit = 64;

		// Token: 0x0400002A RID: 42
		internal const int DefaultSizeLimit = 67108864;

		// Token: 0x0400002B RID: 43
		public const int BufferSize = 4096;

		// Token: 0x0400002C RID: 44
		private readonly byte[] buffer;

		// Token: 0x0400002D RID: 45
		private int bufferSize;

		// Token: 0x0400002E RID: 46
		private int bufferSizeAfterLimit;

		// Token: 0x0400002F RID: 47
		private int bufferPos;

		// Token: 0x04000030 RID: 48
		private readonly Stream input;

		// Token: 0x04000031 RID: 49
		private uint lastTag;

		// Token: 0x04000032 RID: 50
		private uint nextTag;

		// Token: 0x04000033 RID: 51
		private bool hasNextTag;

		// Token: 0x04000034 RID: 52
		private int totalBytesRetired;

		// Token: 0x04000035 RID: 53
		private int currentLimit = int.MaxValue;

		// Token: 0x04000036 RID: 54
		private int recursionDepth;

		// Token: 0x04000037 RID: 55
		private int recursionLimit = 64;

		// Token: 0x04000038 RID: 56
		private int sizeLimit = 67108864;
	}
}
