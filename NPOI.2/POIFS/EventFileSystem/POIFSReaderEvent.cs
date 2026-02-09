using System;
using System.IO;
using NPOI.POIFS.FileSystem;

namespace NPOI.POIFS.EventFileSystem
{
	// Token: 0x02000245 RID: 581
	public class POIFSReaderEvent
	{
		// Token: 0x06001550 RID: 5456 RVA: 0x00039852 File Offset: 0x00037A52
		public POIFSReaderEvent(Stream stream, POIFSDocumentPath path, string documentName)
		{
			this.stream = stream;
			this.path = path;
			this.documentName = documentName;
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06001551 RID: 5457 RVA: 0x0003986F File Offset: 0x00037A6F
		public Stream Stream
		{
			get
			{
				return this.stream;
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06001552 RID: 5458 RVA: 0x00039877 File Offset: 0x00037A77
		public POIFSDocumentPath Path
		{
			get
			{
				return this.path;
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06001553 RID: 5459 RVA: 0x0003987F File Offset: 0x00037A7F
		public string Name
		{
			get
			{
				return this.documentName;
			}
		}

		// Token: 0x0400096B RID: 2411
		private Stream stream;

		// Token: 0x0400096C RID: 2412
		private POIFSDocumentPath path;

		// Token: 0x0400096D RID: 2413
		private string documentName;
	}
}
