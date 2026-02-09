using System;
using Google.ProtocolBuffers.DescriptorProtos;

namespace Google.ProtocolBuffers.Descriptors
{
	// Token: 0x0200008B RID: 139
	public sealed class MethodDescriptor : IndexedDescriptorBase<MethodDescriptorProto, MethodOptions>
	{
		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000AB6 RID: 2742 RVA: 0x0001950C File Offset: 0x0001770C
		public ServiceDescriptor Service
		{
			get
			{
				return this.service;
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000AB7 RID: 2743 RVA: 0x00019514 File Offset: 0x00017714
		public MessageDescriptor InputType
		{
			get
			{
				return this.inputType;
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000AB8 RID: 2744 RVA: 0x0001951C File Offset: 0x0001771C
		public MessageDescriptor OutputType
		{
			get
			{
				return this.outputType;
			}
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x00019524 File Offset: 0x00017724
		internal MethodDescriptor(MethodDescriptorProto proto, FileDescriptor file, ServiceDescriptor parent, int index) : base(proto, file, parent.FullName + "." + proto.Name, index)
		{
			this.service = parent;
			file.DescriptorPool.AddSymbol(this);
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x0001955C File Offset: 0x0001775C
		internal void CrossLink()
		{
			IDescriptor descriptor = base.File.DescriptorPool.LookupSymbol(base.Proto.InputType, this);
			if (!(descriptor is MessageDescriptor))
			{
				throw new DescriptorValidationException(this, "\"" + base.Proto.InputType + "\" is not a message type.");
			}
			this.inputType = (MessageDescriptor)descriptor;
			descriptor = base.File.DescriptorPool.LookupSymbol(base.Proto.OutputType, this);
			if (!(descriptor is MessageDescriptor))
			{
				throw new DescriptorValidationException(this, "\"" + base.Proto.OutputType + "\" is not a message type.");
			}
			this.outputType = (MessageDescriptor)descriptor;
		}

		// Token: 0x04000273 RID: 627
		private readonly ServiceDescriptor service;

		// Token: 0x04000274 RID: 628
		private MessageDescriptor inputType;

		// Token: 0x04000275 RID: 629
		private MessageDescriptor outputType;
	}
}
