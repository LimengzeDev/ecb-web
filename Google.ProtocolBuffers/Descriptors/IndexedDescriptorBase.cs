using System;
using Google.ProtocolBuffers.DescriptorProtos;

namespace Google.ProtocolBuffers.Descriptors
{
	// Token: 0x0200007D RID: 125
	public abstract class IndexedDescriptorBase<TProto, TOptions> : DescriptorBase<TProto, TOptions> where TProto : IMessage<TProto>, IDescriptorProto<TOptions>
	{
		// Token: 0x06000A42 RID: 2626 RVA: 0x00017A23 File Offset: 0x00015C23
		protected IndexedDescriptorBase(TProto proto, FileDescriptor file, string fullName, int index) : base(proto, file, fullName)
		{
			this.index = index;
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x00017A36 File Offset: 0x00015C36
		public int Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x04000233 RID: 563
		private readonly int index;
	}
}
