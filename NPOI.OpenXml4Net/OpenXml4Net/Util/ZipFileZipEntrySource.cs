using System;
using System.Collections;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;

namespace NPOI.OpenXml4Net.Util
{
	// Token: 0x0200002E RID: 46
	public class ZipFileZipEntrySource : ZipEntrySource
	{
		// Token: 0x060001F9 RID: 505 RVA: 0x000099AC File Offset: 0x00007BAC
		public ZipFileZipEntrySource(ZipFile zipFile)
		{
			this.zipArchive = zipFile;
		}

		// Token: 0x060001FA RID: 506 RVA: 0x000099BB File Offset: 0x00007BBB
		public void Close()
		{
			if (this.zipArchive != null)
			{
				this.zipArchive.Close();
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060001FB RID: 507 RVA: 0x000099D0 File Offset: 0x00007BD0
		public IEnumerator Entries
		{
			get
			{
				if (this.zipArchive == null)
				{
					throw new InvalidDataException("Zip File is closed");
				}
				return this.zipArchive.GetEnumerator();
			}
		}

		// Token: 0x060001FC RID: 508 RVA: 0x000099F0 File Offset: 0x00007BF0
		public Stream GetInputStream(ZipEntry entry)
		{
			if (this.zipArchive == null)
			{
				throw new InvalidDataException("Zip File is closed");
			}
			return this.zipArchive.GetInputStream(entry);
		}

		// Token: 0x040000E9 RID: 233
		private ZipFile zipArchive;
	}
}
