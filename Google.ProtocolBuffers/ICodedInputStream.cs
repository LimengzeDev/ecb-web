using System;
using System.Collections.Generic;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000031 RID: 49
	public interface ICodedInputStream
	{
		// Token: 0x060002B8 RID: 696
		void ReadMessageStart();

		// Token: 0x060002B9 RID: 697
		void ReadMessageEnd();

		// Token: 0x060002BA RID: 698
		[CLSCompliant(false)]
		bool ReadTag(out uint fieldTag, out string fieldName);

		// Token: 0x060002BB RID: 699
		bool ReadDouble(ref double value);

		// Token: 0x060002BC RID: 700
		bool ReadFloat(ref float value);

		// Token: 0x060002BD RID: 701
		[CLSCompliant(false)]
		bool ReadUInt64(ref ulong value);

		// Token: 0x060002BE RID: 702
		bool ReadInt64(ref long value);

		// Token: 0x060002BF RID: 703
		bool ReadInt32(ref int value);

		// Token: 0x060002C0 RID: 704
		[CLSCompliant(false)]
		bool ReadFixed64(ref ulong value);

		// Token: 0x060002C1 RID: 705
		[CLSCompliant(false)]
		bool ReadFixed32(ref uint value);

		// Token: 0x060002C2 RID: 706
		bool ReadBool(ref bool value);

		// Token: 0x060002C3 RID: 707
		bool ReadString(ref string value);

		// Token: 0x060002C4 RID: 708
		void ReadGroup(int fieldNumber, IBuilderLite builder, ExtensionRegistry extensionRegistry);

		// Token: 0x060002C5 RID: 709
		[Obsolete]
		void ReadUnknownGroup(int fieldNumber, IBuilderLite builder);

		// Token: 0x060002C6 RID: 710
		void ReadMessage(IBuilderLite builder, ExtensionRegistry extensionRegistry);

		// Token: 0x060002C7 RID: 711
		bool ReadBytes(ref ByteString value);

		// Token: 0x060002C8 RID: 712
		[CLSCompliant(false)]
		bool ReadUInt32(ref uint value);

		// Token: 0x060002C9 RID: 713
		bool ReadEnum(ref IEnumLite value, out object unknown, IEnumLiteMap mapping);

		// Token: 0x060002CA RID: 714
		[CLSCompliant(false)]
		bool ReadEnum<T>(ref T value, out object unknown) where T : struct, IComparable, IFormattable, IConvertible;

		// Token: 0x060002CB RID: 715
		bool ReadSFixed32(ref int value);

		// Token: 0x060002CC RID: 716
		bool ReadSFixed64(ref long value);

		// Token: 0x060002CD RID: 717
		bool ReadSInt32(ref int value);

		// Token: 0x060002CE RID: 718
		bool ReadSInt64(ref long value);

		// Token: 0x060002CF RID: 719
		[CLSCompliant(false)]
		void ReadPrimitiveArray(FieldType fieldType, uint fieldTag, string fieldName, ICollection<object> list);

		// Token: 0x060002D0 RID: 720
		[CLSCompliant(false)]
		void ReadEnumArray(uint fieldTag, string fieldName, ICollection<IEnumLite> list, out ICollection<object> unknown, IEnumLiteMap mapping);

		// Token: 0x060002D1 RID: 721
		[CLSCompliant(false)]
		void ReadEnumArray<T>(uint fieldTag, string fieldName, ICollection<T> list, out ICollection<object> unknown) where T : struct, IComparable, IFormattable, IConvertible;

		// Token: 0x060002D2 RID: 722
		[CLSCompliant(false)]
		void ReadMessageArray<T>(uint fieldTag, string fieldName, ICollection<T> list, T messageType, ExtensionRegistry registry) where T : IMessageLite;

		// Token: 0x060002D3 RID: 723
		[CLSCompliant(false)]
		void ReadGroupArray<T>(uint fieldTag, string fieldName, ICollection<T> list, T messageType, ExtensionRegistry registry) where T : IMessageLite;

		// Token: 0x060002D4 RID: 724
		bool ReadPrimitiveField(FieldType fieldType, ref object value);

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060002D5 RID: 725
		bool IsAtEnd { get; }

		// Token: 0x060002D6 RID: 726
		[CLSCompliant(false)]
		bool SkipField();

		// Token: 0x060002D7 RID: 727
		[CLSCompliant(false)]
		void ReadStringArray(uint fieldTag, string fieldName, ICollection<string> list);

		// Token: 0x060002D8 RID: 728
		[CLSCompliant(false)]
		void ReadBytesArray(uint fieldTag, string fieldName, ICollection<ByteString> list);

		// Token: 0x060002D9 RID: 729
		[CLSCompliant(false)]
		void ReadBoolArray(uint fieldTag, string fieldName, ICollection<bool> list);

		// Token: 0x060002DA RID: 730
		[CLSCompliant(false)]
		void ReadInt32Array(uint fieldTag, string fieldName, ICollection<int> list);

		// Token: 0x060002DB RID: 731
		[CLSCompliant(false)]
		void ReadSInt32Array(uint fieldTag, string fieldName, ICollection<int> list);

		// Token: 0x060002DC RID: 732
		[CLSCompliant(false)]
		void ReadUInt32Array(uint fieldTag, string fieldName, ICollection<uint> list);

		// Token: 0x060002DD RID: 733
		[CLSCompliant(false)]
		void ReadFixed32Array(uint fieldTag, string fieldName, ICollection<uint> list);

		// Token: 0x060002DE RID: 734
		[CLSCompliant(false)]
		void ReadSFixed32Array(uint fieldTag, string fieldName, ICollection<int> list);

		// Token: 0x060002DF RID: 735
		[CLSCompliant(false)]
		void ReadInt64Array(uint fieldTag, string fieldName, ICollection<long> list);

		// Token: 0x060002E0 RID: 736
		[CLSCompliant(false)]
		void ReadSInt64Array(uint fieldTag, string fieldName, ICollection<long> list);

		// Token: 0x060002E1 RID: 737
		[CLSCompliant(false)]
		void ReadUInt64Array(uint fieldTag, string fieldName, ICollection<ulong> list);

		// Token: 0x060002E2 RID: 738
		[CLSCompliant(false)]
		void ReadFixed64Array(uint fieldTag, string fieldName, ICollection<ulong> list);

		// Token: 0x060002E3 RID: 739
		[CLSCompliant(false)]
		void ReadSFixed64Array(uint fieldTag, string fieldName, ICollection<long> list);

		// Token: 0x060002E4 RID: 740
		[CLSCompliant(false)]
		void ReadDoubleArray(uint fieldTag, string fieldName, ICollection<double> list);

		// Token: 0x060002E5 RID: 741
		[CLSCompliant(false)]
		void ReadFloatArray(uint fieldTag, string fieldName, ICollection<float> list);
	}
}
