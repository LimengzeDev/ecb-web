using System;
using NPOI.POIFS.FileSystem;

namespace NPOI.POIFS.EventFileSystem
{
	// Token: 0x020002DD RID: 733
	public class POIFSReaderEvent
	{
		// Token: 0x06001C3E RID: 7230 RVA: 0x000637DE File Offset: 0x000619DE
		public POIFSReaderEvent(DocumentInputStream stream, POIFSDocumentPath path, string documentName)
		{
			this.stream = stream;
			this.path = path;
			this.documentName = documentName;
		}

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x06001C3F RID: 7231 RVA: 0x000637FB File Offset: 0x000619FB
		public DocumentInputStream Stream
		{
			get
			{
				return this.stream;
			}
		}

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06001C40 RID: 7232 RVA: 0x00063803 File Offset: 0x00061A03
		public POIFSDocumentPath Path
		{
			get
			{
				return this.path;
			}
		}

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06001C41 RID: 7233 RVA: 0x0006380B File Offset: 0x00061A0B
		public string Name
		{
			get
			{
				return this.documentName;
			}
		}

		// Token: 0x04001037 RID: 4151
		private DocumentInputStream stream;

		// Token: 0x04001038 RID: 4152
		private POIFSDocumentPath path;

		// Token: 0x04001039 RID: 4153
		private string documentName;
	}
}
