using System;
using Google.ProtocolBuffers.DescriptorProtos;

namespace Google.ProtocolBuffers.Descriptors
{
	// Token: 0x02000077 RID: 119
	public abstract class DescriptorBase<TProto, TOptions> : IDescriptor<TProto>, IDescriptor where TProto : IMessage, IDescriptorProto<TOptions>
	{
		// Token: 0x06000A20 RID: 2592 RVA: 0x00017336 File Offset: 0x00015536
		protected DescriptorBase(TProto proto, FileDescriptor file, string fullName)
		{
			this.proto = proto;
			this.file = file;
			this.fullName = fullName;
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x00017353 File Offset: 0x00015553
		internal virtual void ReplaceProto(TProto newProto)
		{
			this.proto = newProto;
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x0001735C File Offset: 0x0001555C
		protected static string ComputeFullName(FileDescriptor file, MessageDescriptor parent, string name)
		{
			if (parent != null)
			{
				return parent.FullName + "." + name;
			}
			if (file.Package.Length > 0)
			{
				return file.Package + "." + name;
			}
			return name;
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000A23 RID: 2595 RVA: 0x00017394 File Offset: 0x00015594
		IMessage IDescriptor.Proto
		{
			get
			{
				return this.proto;
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000A24 RID: 2596 RVA: 0x000173A1 File Offset: 0x000155A1
		public TProto Proto
		{
			get
			{
				return this.proto;
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000A25 RID: 2597 RVA: 0x000173A9 File Offset: 0x000155A9
		public TOptions Options
		{
			get
			{
				return this.proto.Options;
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000A26 RID: 2598 RVA: 0x000173BC File Offset: 0x000155BC
		public string FullName
		{
			get
			{
				return this.fullName;
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000A27 RID: 2599 RVA: 0x000173C4 File Offset: 0x000155C4
		public string Name
		{
			get
			{
				return this.proto.Name;
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000A28 RID: 2600 RVA: 0x000173D7 File Offset: 0x000155D7
		public FileDescriptor File
		{
			get
			{
				return this.file;
			}
		}

		// Token: 0x04000226 RID: 550
		private TProto proto;

		// Token: 0x04000227 RID: 551
		private readonly FileDescriptor file;

		// Token: 0x04000228 RID: 552
		private readonly string fullName;
	}
}
