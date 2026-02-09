using System;
using NPOI.POIFS.FileSystem;

namespace NPOI.POIFS.EventFileSystem
{
	// Token: 0x020002DE RID: 734
	public class POIFSReaderEventArgs : EventArgs
	{
		// Token: 0x06001C42 RID: 7234 RVA: 0x00063813 File Offset: 0x00061A13
		public POIFSReaderEventArgs(string name, POIFSDocumentPath path, POIFSDocument document)
		{
			this.name = name;
			this.path = path;
			this.document = document;
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06001C43 RID: 7235 RVA: 0x00063830 File Offset: 0x00061A30
		public virtual POIFSDocumentPath Path
		{
			get
			{
				return this.path;
			}
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06001C44 RID: 7236 RVA: 0x00063838 File Offset: 0x00061A38
		public virtual POIFSDocument Document
		{
			get
			{
				return this.document;
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06001C45 RID: 7237 RVA: 0x00063840 File Offset: 0x00061A40
		public virtual DocumentInputStream Stream
		{
			get
			{
				return new DocumentInputStream(this.document);
			}
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06001C46 RID: 7238 RVA: 0x0006384D File Offset: 0x00061A4D
		public virtual string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x0400103A RID: 4154
		private POIFSDocumentPath path;

		// Token: 0x0400103B RID: 4155
		private POIFSDocument document;

		// Token: 0x0400103C RID: 4156
		private string name;
	}
}
