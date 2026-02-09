using System;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000091 RID: 145
	public sealed class ExtensionInfo : IGeneratedExtensionLite
	{
		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000AD1 RID: 2769 RVA: 0x000198F5 File Offset: 0x00017AF5
		// (set) Token: 0x06000AD2 RID: 2770 RVA: 0x000198FD File Offset: 0x00017AFD
		public FieldDescriptor Descriptor { get; private set; }

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000AD3 RID: 2771 RVA: 0x00019906 File Offset: 0x00017B06
		IFieldDescriptorLite IGeneratedExtensionLite.Descriptor
		{
			get
			{
				return this.Descriptor;
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000AD4 RID: 2772 RVA: 0x0001990E File Offset: 0x00017B0E
		// (set) Token: 0x06000AD5 RID: 2773 RVA: 0x00019916 File Offset: 0x00017B16
		public IMessageLite DefaultInstance { get; private set; }

		// Token: 0x06000AD6 RID: 2774 RVA: 0x0001991F File Offset: 0x00017B1F
		internal ExtensionInfo(FieldDescriptor descriptor) : this(descriptor, null)
		{
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x00019929 File Offset: 0x00017B29
		internal ExtensionInfo(FieldDescriptor descriptor, IMessageLite defaultInstance)
		{
			this.Descriptor = descriptor;
			this.DefaultInstance = defaultInstance;
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000AD8 RID: 2776 RVA: 0x0001993F File Offset: 0x00017B3F
		int IGeneratedExtensionLite.Number
		{
			get
			{
				return this.Descriptor.FieldNumber;
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x0001994C File Offset: 0x00017B4C
		object IGeneratedExtensionLite.ContainingType
		{
			get
			{
				return this.Descriptor.ContainingType;
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000ADA RID: 2778 RVA: 0x00019959 File Offset: 0x00017B59
		IMessageLite IGeneratedExtensionLite.MessageDefaultInstance
		{
			get
			{
				return this.DefaultInstance;
			}
		}
	}
}
