using System;

namespace System.Windows.Forms
{
	// Token: 0x020003BB RID: 955
	internal class ToolStripItemImageIndexer : ImageList.Indexer
	{
		// Token: 0x0600401F RID: 16415 RVA: 0x00115A1F File Offset: 0x00113C1F
		public ToolStripItemImageIndexer(ToolStripItem item)
		{
			this.item = item;
		}

		// Token: 0x17001002 RID: 4098
		// (get) Token: 0x06004020 RID: 16416 RVA: 0x00115A2E File Offset: 0x00113C2E
		// (set) Token: 0x06004021 RID: 16417 RVA: 0x0000704A File Offset: 0x0000524A
		public override ImageList ImageList
		{
			get
			{
				if (this.item != null && this.item.Owner != null)
				{
					return this.item.Owner.ImageList;
				}
				return null;
			}
			set
			{
			}
		}

		// Token: 0x0400248C RID: 9356
		private ToolStripItem item;
	}
}
