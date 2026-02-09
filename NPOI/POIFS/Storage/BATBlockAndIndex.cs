using System;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000323 RID: 803
	public class BATBlockAndIndex
	{
		// Token: 0x06001E74 RID: 7796 RVA: 0x00069ADD File Offset: 0x00067CDD
		public BATBlockAndIndex(int index, BATBlock block)
		{
			this.index = index;
			this.block = block;
		}

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06001E75 RID: 7797 RVA: 0x00069AF3 File Offset: 0x00067CF3
		public int Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06001E76 RID: 7798 RVA: 0x00069AFB File Offset: 0x00067CFB
		public BATBlock Block
		{
			get
			{
				return this.block;
			}
		}

		// Token: 0x04001106 RID: 4358
		private int index;

		// Token: 0x04001107 RID: 4359
		private BATBlock block;
	}
}
