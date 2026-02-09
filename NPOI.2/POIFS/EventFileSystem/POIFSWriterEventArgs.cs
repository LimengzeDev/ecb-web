using System;
using NPOI.POIFS.FileSystem;

namespace NPOI.POIFS.EventFileSystem
{
	// Token: 0x02000166 RID: 358
	public class POIFSWriterEventArgs : EventArgs
	{
		// Token: 0x06000D6F RID: 3439 RVA: 0x00021B49 File Offset: 0x0001FD49
		public POIFSWriterEventArgs(POIFSDocumentWriter stream, POIFSDocumentPath path, string documentName, int limit)
		{
			this.stream = stream;
			this.path = path;
			this.documentName = documentName;
			this.limit = limit;
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000D70 RID: 3440 RVA: 0x00021B6E File Offset: 0x0001FD6E
		public virtual int Limit
		{
			get
			{
				return this.limit;
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000D71 RID: 3441 RVA: 0x00021B76 File Offset: 0x0001FD76
		public virtual string Name
		{
			get
			{
				return this.documentName;
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000D72 RID: 3442 RVA: 0x00021B7E File Offset: 0x0001FD7E
		public virtual POIFSDocumentPath Path
		{
			get
			{
				return this.path;
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000D73 RID: 3443 RVA: 0x00021B86 File Offset: 0x0001FD86
		public virtual POIFSDocumentWriter Stream
		{
			get
			{
				return this.stream;
			}
		}

		// Token: 0x04000506 RID: 1286
		private string documentName;

		// Token: 0x04000507 RID: 1287
		private int limit;

		// Token: 0x04000508 RID: 1288
		private POIFSDocumentPath path;

		// Token: 0x04000509 RID: 1289
		private POIFSDocumentWriter stream;
	}
}
