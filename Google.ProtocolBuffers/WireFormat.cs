using System;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x020000B9 RID: 185
	public static class WireFormat
	{
		// Token: 0x06000C47 RID: 3143 RVA: 0x0001F5C1 File Offset: 0x0001D7C1
		[CLSCompliant(false)]
		public static WireFormat.WireType GetTagWireType(uint tag)
		{
			return (WireFormat.WireType)(tag & 7U);
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x0001F5C6 File Offset: 0x0001D7C6
		[CLSCompliant(false)]
		public static bool IsEndGroupTag(uint tag)
		{
			return (tag & 7U) == 4U;
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x0001F5CE File Offset: 0x0001D7CE
		[CLSCompliant(false)]
		public static int GetTagFieldNumber(uint tag)
		{
			return (int)tag >> 3;
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x0001F5D3 File Offset: 0x0001D7D3
		[CLSCompliant(false)]
		public static uint MakeTag(int fieldNumber, WireFormat.WireType wireType)
		{
			return (uint)(fieldNumber << 3 | (int)wireType);
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x0001F5DA File Offset: 0x0001D7DA
		[CLSCompliant(false)]
		public static uint MakeTag(FieldDescriptor field)
		{
			return WireFormat.MakeTag(field.FieldNumber, WireFormat.GetWireType(field));
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x0001F5ED File Offset: 0x0001D7ED
		internal static WireFormat.WireType GetWireType(FieldDescriptor descriptor)
		{
			if (!descriptor.IsPacked)
			{
				return WireFormat.GetWireType(descriptor.FieldType);
			}
			return WireFormat.WireType.LengthDelimited;
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x0001F604 File Offset: 0x0001D804
		[CLSCompliant(false)]
		public static WireFormat.WireType GetWireType(FieldType fieldType)
		{
			switch (fieldType)
			{
			case FieldType.Double:
				return WireFormat.WireType.Fixed64;
			case FieldType.Float:
				return WireFormat.WireType.Fixed32;
			case FieldType.Int64:
			case FieldType.UInt64:
			case FieldType.Int32:
				return WireFormat.WireType.Varint;
			case FieldType.Fixed64:
				return WireFormat.WireType.Fixed64;
			case FieldType.Fixed32:
				return WireFormat.WireType.Fixed32;
			case FieldType.Bool:
				return WireFormat.WireType.Varint;
			case FieldType.String:
				return WireFormat.WireType.LengthDelimited;
			case FieldType.Group:
				return WireFormat.WireType.StartGroup;
			case FieldType.Message:
			case FieldType.Bytes:
				return WireFormat.WireType.LengthDelimited;
			case FieldType.UInt32:
				return WireFormat.WireType.Varint;
			case FieldType.SFixed32:
				return WireFormat.WireType.Fixed32;
			case FieldType.SFixed64:
				return WireFormat.WireType.Fixed64;
			case FieldType.SInt32:
			case FieldType.SInt64:
			case FieldType.Enum:
				return WireFormat.WireType.Varint;
			default:
				throw new ArgumentOutOfRangeException("No such field type");
			}
		}

		// Token: 0x040002D9 RID: 729
		public const int Fixed32Size = 4;

		// Token: 0x040002DA RID: 730
		public const int Fixed64Size = 8;

		// Token: 0x040002DB RID: 731
		public const int SFixed32Size = 4;

		// Token: 0x040002DC RID: 732
		public const int SFixed64Size = 8;

		// Token: 0x040002DD RID: 733
		public const int FloatSize = 4;

		// Token: 0x040002DE RID: 734
		public const int DoubleSize = 8;

		// Token: 0x040002DF RID: 735
		public const int BoolSize = 1;

		// Token: 0x040002E0 RID: 736
		private const int TagTypeBits = 3;

		// Token: 0x040002E1 RID: 737
		private const uint TagTypeMask = 7U;

		// Token: 0x020000BA RID: 186
		[CLSCompliant(false)]
		public enum WireType : uint
		{
			// Token: 0x040002E3 RID: 739
			Varint,
			// Token: 0x040002E4 RID: 740
			Fixed64,
			// Token: 0x040002E5 RID: 741
			LengthDelimited,
			// Token: 0x040002E6 RID: 742
			StartGroup,
			// Token: 0x040002E7 RID: 743
			EndGroup,
			// Token: 0x040002E8 RID: 744
			Fixed32
		}

		// Token: 0x020000BB RID: 187
		internal static class MessageSetField
		{
			// Token: 0x040002E9 RID: 745
			internal const int Item = 1;

			// Token: 0x040002EA RID: 746
			internal const int TypeID = 2;

			// Token: 0x040002EB RID: 747
			internal const int Message = 3;
		}

		// Token: 0x020000BC RID: 188
		internal static class MessageSetTag
		{
			// Token: 0x040002EC RID: 748
			internal static readonly uint ItemStart = WireFormat.MakeTag(1, WireFormat.WireType.StartGroup);

			// Token: 0x040002ED RID: 749
			internal static readonly uint ItemEnd = WireFormat.MakeTag(1, WireFormat.WireType.EndGroup);

			// Token: 0x040002EE RID: 750
			internal static readonly uint TypeID = WireFormat.MakeTag(2, WireFormat.WireType.Varint);

			// Token: 0x040002EF RID: 751
			internal static readonly uint Message = WireFormat.MakeTag(3, WireFormat.WireType.LengthDelimited);
		}
	}
}
