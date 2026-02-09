using System;
using ICSharpCode.SharpZipLib.Zip;

namespace NPOI.OpenXml4Net.OPC.Internal.Unmarshallers
{
	// Token: 0x0200001A RID: 26
	public class UnmarshallContext
	{
		// Token: 0x06000100 RID: 256 RVA: 0x0000510F File Offset: 0x0000330F
		public UnmarshallContext(OPCPackage targetPackage, PackagePartName partName)
		{
			this._package = targetPackage;
			this.partName = partName;
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00005125 File Offset: 0x00003325
		// (set) Token: 0x06000102 RID: 258 RVA: 0x0000512D File Offset: 0x0000332D
		internal OPCPackage Package
		{
			get
			{
				return this._package;
			}
			set
			{
				this._package = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00005136 File Offset: 0x00003336
		// (set) Token: 0x06000104 RID: 260 RVA: 0x0000513E File Offset: 0x0000333E
		internal PackagePartName PartName
		{
			get
			{
				return this.partName;
			}
			set
			{
				this.partName = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00005147 File Offset: 0x00003347
		// (set) Token: 0x06000106 RID: 262 RVA: 0x0000514F File Offset: 0x0000334F
		internal ZipEntry ZipEntry
		{
			get
			{
				return this.zipEntry;
			}
			set
			{
				this.zipEntry = value;
			}
		}

		// Token: 0x04000082 RID: 130
		private OPCPackage _package;

		// Token: 0x04000083 RID: 131
		private PackagePartName partName;

		// Token: 0x04000084 RID: 132
		private ZipEntry zipEntry;
	}
}
