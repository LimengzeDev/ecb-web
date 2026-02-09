using System;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x02000056 RID: 86
	internal struct XPathNodeRef
	{
		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600030E RID: 782 RVA: 0x0000C33C File Offset: 0x0000A53C
		public static XPathNodeRef Null
		{
			get
			{
				return default(XPathNodeRef);
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0000C352 File Offset: 0x0000A552
		public XPathNodeRef(XPathNode[] page, int idx)
		{
			this.page = page;
			this.idx = idx;
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000310 RID: 784 RVA: 0x0000C362 File Offset: 0x0000A562
		public bool IsNull
		{
			get
			{
				return this.page == null;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000311 RID: 785 RVA: 0x0000C36D File Offset: 0x0000A56D
		public XPathNode[] Page
		{
			get
			{
				return this.page;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000312 RID: 786 RVA: 0x0000C375 File Offset: 0x0000A575
		public int Index
		{
			get
			{
				return this.idx;
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0000C37D File Offset: 0x0000A57D
		public override int GetHashCode()
		{
			return XPathNodeHelper.GetLocation(this.page, this.idx);
		}

		// Token: 0x0400013F RID: 319
		private XPathNode[] page;

		// Token: 0x04000140 RID: 320
		private int idx;
	}
}
