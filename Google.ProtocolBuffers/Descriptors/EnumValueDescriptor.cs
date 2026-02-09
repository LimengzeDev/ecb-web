using System;
using Google.ProtocolBuffers.DescriptorProtos;

namespace Google.ProtocolBuffers.Descriptors
{
	// Token: 0x02000082 RID: 130
	public sealed class EnumValueDescriptor : IndexedDescriptorBase<EnumValueDescriptorProto, EnumValueOptions>, IEnumLite
	{
		// Token: 0x06000A53 RID: 2643 RVA: 0x00017BA8 File Offset: 0x00015DA8
		internal EnumValueDescriptor(EnumValueDescriptorProto proto, FileDescriptor file, EnumDescriptor parent, int index) : base(proto, file, parent.FullName + "." + proto.Name, index)
		{
			this.enumDescriptor = parent;
			file.DescriptorPool.AddSymbol(this);
			file.DescriptorPool.AddEnumValueByNumber(this);
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000A54 RID: 2644 RVA: 0x00017BF4 File Offset: 0x00015DF4
		public int Number
		{
			get
			{
				return base.Proto.Number;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x00017C01 File Offset: 0x00015E01
		public EnumDescriptor EnumDescriptor
		{
			get
			{
				return this.enumDescriptor;
			}
		}

		// Token: 0x04000236 RID: 566
		private readonly EnumDescriptor enumDescriptor;
	}
}
