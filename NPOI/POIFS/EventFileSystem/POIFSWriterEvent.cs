using System;
using NPOI.POIFS.FileSystem;

namespace NPOI.POIFS.EventFileSystem
{
	// Token: 0x020001F4 RID: 500
	public class POIFSWriterEvent
	{
		// Token: 0x0600124B RID: 4683 RVA: 0x00042C4F File Offset: 0x00040E4F
		public POIFSWriterEvent(DocumentOutputStream stream, POIFSDocumentPath path, string documentName, int limit)
		{
			this.stream = stream;
			this.path = path;
			this.documentName = documentName;
			this.limit = limit;
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x0600124C RID: 4684 RVA: 0x00042C74 File Offset: 0x00040E74
		public DocumentOutputStream Stream
		{
			get
			{
				return this.stream;
			}
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x0600124D RID: 4685 RVA: 0x00042C7C File Offset: 0x00040E7C
		public POIFSDocumentPath Path
		{
			get
			{
				return this.path;
			}
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x0600124E RID: 4686 RVA: 0x00042C84 File Offset: 0x00040E84
		public string Name
		{
			get
			{
				return this.documentName;
			}
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x0600124F RID: 4687 RVA: 0x00042C8C File Offset: 0x00040E8C
		public int Limit
		{
			get
			{
				return this.limit;
			}
		}

		// Token: 0x04000A8E RID: 2702
		private DocumentOutputStream stream;

		// Token: 0x04000A8F RID: 2703
		private POIFSDocumentPath path;

		// Token: 0x04000A90 RID: 2704
		private string documentName;

		// Token: 0x04000A91 RID: 2705
		private int limit;
	}
}
