using System;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;
using NPOI.OpenXml4Net.OPC.Internal.Marshallers;

namespace NPOI.OpenXml4Net.OPC
{
	// Token: 0x0200002A RID: 42
	public class ZipPackagePart : PackagePart
	{
		// Token: 0x060001C6 RID: 454 RVA: 0x00009066 File Offset: 0x00007266
		public ZipPackagePart(OPCPackage container, PackagePartName partName, string contentType) : base(container, partName, contentType)
		{
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00009071 File Offset: 0x00007271
		public ZipPackagePart(OPCPackage container, ZipEntry zipEntry, PackagePartName partName, string contentType) : base(container, partName, contentType)
		{
			this.zipEntry = zipEntry;
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x00009084 File Offset: 0x00007284
		public ZipEntry ZipArchive
		{
			get
			{
				return this.zipEntry;
			}
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000908C File Offset: 0x0000728C
		protected override Stream GetInputStreamImpl()
		{
			return ((ZipPackage)this._container).ZipArchive.GetInputStream(this.zipEntry);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x000090A9 File Offset: 0x000072A9
		protected override Stream GetOutputStreamImpl()
		{
			return null;
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060001CB RID: 459 RVA: 0x000090AC File Offset: 0x000072AC
		public override long Size
		{
			get
			{
				return this.zipEntry.Size;
			}
		}

		// Token: 0x060001CC RID: 460 RVA: 0x000090B9 File Offset: 0x000072B9
		public override bool Save(Stream os)
		{
			return new ZipPartMarshaller().Marshall(this, os);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x000090C7 File Offset: 0x000072C7
		public override bool Load(Stream ios)
		{
			throw new InvalidOperationException("Method not implemented !");
		}

		// Token: 0x060001CE RID: 462 RVA: 0x000090D3 File Offset: 0x000072D3
		public override void Close()
		{
			throw new InvalidOperationException("Method not implemented !");
		}

		// Token: 0x060001CF RID: 463 RVA: 0x000090DF File Offset: 0x000072DF
		public override void Flush()
		{
			throw new InvalidOperationException("Method not implemented !");
		}

		// Token: 0x040000E8 RID: 232
		private ZipEntry zipEntry;
	}
}
