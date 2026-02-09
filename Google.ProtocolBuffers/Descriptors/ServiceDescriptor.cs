using System;
using System.Collections.Generic;
using Google.ProtocolBuffers.DescriptorProtos;

namespace Google.ProtocolBuffers.Descriptors
{
	// Token: 0x0200008D RID: 141
	public sealed class ServiceDescriptor : IndexedDescriptorBase<ServiceDescriptorProto, ServiceOptions>
	{
		// Token: 0x06000AC0 RID: 2752 RVA: 0x0001966C File Offset: 0x0001786C
		public ServiceDescriptor(ServiceDescriptorProto proto, FileDescriptor file, int index) : base(proto, file, DescriptorBase<ServiceDescriptorProto, ServiceOptions>.ComputeFullName(file, null, proto.Name), index)
		{
			ServiceDescriptor <>4__this = this;
			this.methods = DescriptorUtil.ConvertAndMakeReadOnly<MethodDescriptorProto, MethodDescriptor>(proto.MethodList, (MethodDescriptorProto method, int i) => new MethodDescriptor(method, file, <>4__this, i));
			file.DescriptorPool.AddSymbol(this);
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x000196E2 File Offset: 0x000178E2
		public IList<MethodDescriptor> Methods
		{
			get
			{
				return this.methods;
			}
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x000196EA File Offset: 0x000178EA
		public MethodDescriptor FindMethodByName(string name)
		{
			return base.File.DescriptorPool.FindSymbol<MethodDescriptor>(base.FullName + "." + name);
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x00019710 File Offset: 0x00017910
		internal void CrossLink()
		{
			foreach (MethodDescriptor methodDescriptor in this.methods)
			{
				methodDescriptor.CrossLink();
			}
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x0001975C File Offset: 0x0001795C
		internal override void ReplaceProto(ServiceDescriptorProto newProto)
		{
			base.ReplaceProto(newProto);
			for (int i = 0; i < this.methods.Count; i++)
			{
				this.methods[i].ReplaceProto(newProto.GetMethod(i));
			}
		}

		// Token: 0x04000279 RID: 633
		private readonly IList<MethodDescriptor> methods;
	}
}
