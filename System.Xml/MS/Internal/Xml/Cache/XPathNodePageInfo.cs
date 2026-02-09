using System;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x02000058 RID: 88
	internal sealed class XPathNodePageInfo
	{
		// Token: 0x0600032B RID: 811 RVA: 0x0000CBAF File Offset: 0x0000ADAF
		public XPathNodePageInfo(XPathNode[] pagePrev, int pageNum)
		{
			this.pagePrev = pagePrev;
			this.pageNum = pageNum;
			this.nodeCount = 1;
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600032C RID: 812 RVA: 0x0000CBCC File Offset: 0x0000ADCC
		public int PageNumber
		{
			get
			{
				return this.pageNum;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600032D RID: 813 RVA: 0x0000CBD4 File Offset: 0x0000ADD4
		// (set) Token: 0x0600032E RID: 814 RVA: 0x0000CBDC File Offset: 0x0000ADDC
		public int NodeCount
		{
			get
			{
				return this.nodeCount;
			}
			set
			{
				this.nodeCount = value;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600032F RID: 815 RVA: 0x0000CBE5 File Offset: 0x0000ADE5
		public XPathNode[] PreviousPage
		{
			get
			{
				return this.pagePrev;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000330 RID: 816 RVA: 0x0000CBED File Offset: 0x0000ADED
		// (set) Token: 0x06000331 RID: 817 RVA: 0x0000CBF5 File Offset: 0x0000ADF5
		public XPathNode[] NextPage
		{
			get
			{
				return this.pageNext;
			}
			set
			{
				this.pageNext = value;
			}
		}

		// Token: 0x04000141 RID: 321
		private int pageNum;

		// Token: 0x04000142 RID: 322
		private int nodeCount;

		// Token: 0x04000143 RID: 323
		private XPathNode[] pagePrev;

		// Token: 0x04000144 RID: 324
		private XPathNode[] pageNext;
	}
}
