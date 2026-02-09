using System;
using System.IO;
using NPOI.OpenXml4Net.OPC.Internal.Marshallers;

namespace NPOI.OpenXml4Net.OPC.Internal
{
	// Token: 0x02000014 RID: 20
	public class MemoryPackagePart : PackagePart
	{
		// Token: 0x0600007E RID: 126 RVA: 0x00004227 File Offset: 0x00002427
		public MemoryPackagePart(OPCPackage pack, PackagePartName partName, string contentType) : base(pack, partName, contentType)
		{
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00004232 File Offset: 0x00002432
		public MemoryPackagePart(OPCPackage pack, PackagePartName partName, string contentType, bool loadRelationships) : base(pack, partName, new ContentType(contentType), loadRelationships)
		{
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00004244 File Offset: 0x00002444
		protected override Stream GetInputStreamImpl()
		{
			if (this.data == null)
			{
				return new MemoryStream();
			}
			MemoryStream memoryStream = new MemoryStream((int)this.data.Length);
			this.data.Position = 0L;
			StreamHelper.CopyStream(this.data, memoryStream);
			memoryStream.Position = 0L;
			return memoryStream;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00004293 File Offset: 0x00002493
		protected override Stream GetOutputStreamImpl()
		{
			return new MemoryPackagePartOutputStream(this);
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000082 RID: 130 RVA: 0x0000429B File Offset: 0x0000249B
		public override long Size
		{
			get
			{
				if (this.data != null)
				{
					return this.data.Length;
				}
				return 0L;
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000042B3 File Offset: 0x000024B3
		public override void Clear()
		{
			this.data = null;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000042BC File Offset: 0x000024BC
		public override bool Save(Stream os)
		{
			return new ZipPartMarshaller().Marshall(this, os);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000042CA File Offset: 0x000024CA
		public override bool Load(Stream ios)
		{
			StreamHelper.CopyStream(ios, this.data);
			return true;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000042D9 File Offset: 0x000024D9
		public override void Close()
		{
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000042DB File Offset: 0x000024DB
		public override void Flush()
		{
		}

		// Token: 0x04000054 RID: 84
		internal MemoryStream data;
	}
}
