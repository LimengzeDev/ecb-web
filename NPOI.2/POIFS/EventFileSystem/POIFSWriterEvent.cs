using System;
using System.IO;
using NPOI.POIFS.FileSystem;

namespace NPOI.POIFS.EventFileSystem
{
	// Token: 0x020000B9 RID: 185
	public class POIFSWriterEvent
	{
		// Token: 0x0600062C RID: 1580 RVA: 0x0000DEDA File Offset: 0x0000C0DA
		public POIFSWriterEvent(Stream stream, POIFSDocumentPath path, string documentName, int limit)
		{
			this.stream = stream;
			this.path = path;
			this.documentName = documentName;
			this.limit = limit;
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x0000DEFF File Offset: 0x0000C0FF
		public virtual int Limit
		{
			get
			{
				return this.limit;
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x0000DF07 File Offset: 0x0000C107
		public virtual string Name
		{
			get
			{
				return this.documentName;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x0000DF0F File Offset: 0x0000C10F
		public virtual POIFSDocumentPath Path
		{
			get
			{
				return this.path;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x0000DF17 File Offset: 0x0000C117
		public virtual Stream Stream
		{
			get
			{
				return this.stream;
			}
		}

		// Token: 0x040002A7 RID: 679
		private string documentName;

		// Token: 0x040002A8 RID: 680
		private int limit;

		// Token: 0x040002A9 RID: 681
		private POIFSDocumentPath path;

		// Token: 0x040002AA RID: 682
		private Stream stream;
	}
}
