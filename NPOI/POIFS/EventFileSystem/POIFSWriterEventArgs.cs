using System;
using NPOI.POIFS.FileSystem;

namespace NPOI.POIFS.EventFileSystem
{
	// Token: 0x020001F5 RID: 501
	public class POIFSWriterEventArgs : EventArgs
	{
		// Token: 0x06001250 RID: 4688 RVA: 0x00042C94 File Offset: 0x00040E94
		public POIFSWriterEventArgs(DocumentOutputStream stream, POIFSDocumentPath path, string documentName, int limit)
		{
			this.stream = stream;
			this.path = path;
			this.documentName = documentName;
			this.limit = limit;
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x06001251 RID: 4689 RVA: 0x00042CB9 File Offset: 0x00040EB9
		public virtual int Limit
		{
			get
			{
				return this.limit;
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06001252 RID: 4690 RVA: 0x00042CC1 File Offset: 0x00040EC1
		public virtual string Name
		{
			get
			{
				return this.documentName;
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06001253 RID: 4691 RVA: 0x00042CC9 File Offset: 0x00040EC9
		public virtual POIFSDocumentPath Path
		{
			get
			{
				return this.path;
			}
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06001254 RID: 4692 RVA: 0x00042CD1 File Offset: 0x00040ED1
		public virtual DocumentOutputStream Stream
		{
			get
			{
				return this.stream;
			}
		}

		// Token: 0x04000A92 RID: 2706
		private string documentName;

		// Token: 0x04000A93 RID: 2707
		private int limit;

		// Token: 0x04000A94 RID: 2708
		private POIFSDocumentPath path;

		// Token: 0x04000A95 RID: 2709
		private DocumentOutputStream stream;
	}
}
