using System;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000083 RID: 131
	public interface IFieldDescriptorLite : IComparable<IFieldDescriptorLite>
	{
		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000A56 RID: 2646
		bool IsRepeated { get; }

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000A57 RID: 2647
		bool IsRequired { get; }

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000A58 RID: 2648
		bool IsPacked { get; }

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000A59 RID: 2649
		bool IsExtension { get; }

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000A5A RID: 2650
		bool MessageSetWireFormat { get; }

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000A5B RID: 2651
		int FieldNumber { get; }

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000A5C RID: 2652
		string Name { get; }

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000A5D RID: 2653
		string FullName { get; }

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000A5E RID: 2654
		IEnumLiteMap EnumType { get; }

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000A5F RID: 2655
		FieldType FieldType { get; }

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000A60 RID: 2656
		MappedType MappedType { get; }

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000A61 RID: 2657
		object DefaultValue { get; }
	}
}
