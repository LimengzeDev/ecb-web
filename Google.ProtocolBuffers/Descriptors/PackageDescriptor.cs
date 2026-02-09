using System;

namespace Google.ProtocolBuffers.Descriptors
{
	// Token: 0x0200008C RID: 140
	internal sealed class PackageDescriptor : IDescriptor<IMessage>, IDescriptor
	{
		// Token: 0x06000ABB RID: 2747 RVA: 0x0001960D File Offset: 0x0001780D
		internal PackageDescriptor(string name, string fullName, FileDescriptor file)
		{
			this.file = file;
			this.fullName = fullName;
			this.name = name;
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000ABC RID: 2748 RVA: 0x0001962A File Offset: 0x0001782A
		public IMessage Proto
		{
			get
			{
				return this.file.Proto;
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000ABD RID: 2749 RVA: 0x00019637 File Offset: 0x00017837
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000ABE RID: 2750 RVA: 0x0001963F File Offset: 0x0001783F
		public string FullName
		{
			get
			{
				return this.fullName;
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000ABF RID: 2751 RVA: 0x00019647 File Offset: 0x00017847
		public FileDescriptor File
		{
			get
			{
				return this.file;
			}
		}

		// Token: 0x04000276 RID: 630
		private readonly string name;

		// Token: 0x04000277 RID: 631
		private readonly string fullName;

		// Token: 0x04000278 RID: 632
		private readonly FileDescriptor file;
	}
}
