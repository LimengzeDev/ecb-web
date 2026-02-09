using System;

namespace Google.ProtocolBuffers.Descriptors
{
	// Token: 0x0200007C RID: 124
	public sealed class DescriptorValidationException : Exception
	{
		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000A3D RID: 2621 RVA: 0x0001799A File Offset: 0x00015B9A
		public string ProblemSymbolName
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000A3E RID: 2622 RVA: 0x000179A2 File Offset: 0x00015BA2
		public IMessage ProblemProto
		{
			get
			{
				return this.proto;
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000A3F RID: 2623 RVA: 0x000179AA File Offset: 0x00015BAA
		public string Description
		{
			get
			{
				return this.description;
			}
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x000179B2 File Offset: 0x00015BB2
		internal DescriptorValidationException(IDescriptor problemDescriptor, string description) : base(problemDescriptor.FullName + ": " + description)
		{
			this.name = problemDescriptor.FullName;
			this.proto = problemDescriptor.Proto;
			this.description = description;
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x000179EA File Offset: 0x00015BEA
		internal DescriptorValidationException(IDescriptor problemDescriptor, string description, Exception cause) : base(problemDescriptor.FullName + ": " + description, cause)
		{
			this.name = problemDescriptor.FullName;
			this.proto = problemDescriptor.Proto;
			this.description = description;
		}

		// Token: 0x04000230 RID: 560
		private readonly string name;

		// Token: 0x04000231 RID: 561
		private readonly IMessage proto;

		// Token: 0x04000232 RID: 562
		private readonly string description;
	}
}
