using System;
using NPOI.POIFS.FileSystem;

namespace NPOI.POIFS.EventFileSystem
{
	// Token: 0x020003E5 RID: 997
	public class POIFSReaderEventArgs : EventArgs
	{
		// Token: 0x0600240D RID: 9229 RVA: 0x0006C4C9 File Offset: 0x0006A6C9
		public POIFSReaderEventArgs(string name, POIFSDocumentPath path, POIFSDocument document)
		{
			this.name = name;
			this.path = path;
			this.document = document;
		}

		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x0600240E RID: 9230 RVA: 0x0006C4E6 File Offset: 0x0006A6E6
		public virtual POIFSDocumentPath Path
		{
			get
			{
				return this.path;
			}
		}

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x0600240F RID: 9231 RVA: 0x0006C4EE File Offset: 0x0006A6EE
		public virtual POIFSDocument Document
		{
			get
			{
				return this.document;
			}
		}

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x06002410 RID: 9232 RVA: 0x0006C4F6 File Offset: 0x0006A6F6
		public virtual POIFSDocumentReader Stream
		{
			get
			{
				return new POIFSDocumentReader(this.document);
			}
		}

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x06002411 RID: 9233 RVA: 0x0006C503 File Offset: 0x0006A703
		public virtual string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x04001108 RID: 4360
		private POIFSDocumentPath path;

		// Token: 0x04001109 RID: 4361
		private POIFSDocument document;

		// Token: 0x0400110A RID: 4362
		private string name;
	}
}
