using System;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x020002E0 RID: 736
	public class MeasureItemEventArgs : EventArgs
	{
		// Token: 0x06002C45 RID: 11333 RVA: 0x000CEB79 File Offset: 0x000CCD79
		public MeasureItemEventArgs(Graphics graphics, int index, int itemHeight)
		{
			this.graphics = graphics;
			this.index = index;
			this.itemHeight = itemHeight;
			this.itemWidth = 0;
		}

		// Token: 0x06002C46 RID: 11334 RVA: 0x000CEB9D File Offset: 0x000CCD9D
		public MeasureItemEventArgs(Graphics graphics, int index)
		{
			this.graphics = graphics;
			this.index = index;
			this.itemHeight = 0;
			this.itemWidth = 0;
		}

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x06002C47 RID: 11335 RVA: 0x000CEBC1 File Offset: 0x000CCDC1
		public Graphics Graphics
		{
			get
			{
				return this.graphics;
			}
		}

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x06002C48 RID: 11336 RVA: 0x000CEBC9 File Offset: 0x000CCDC9
		public int Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x06002C49 RID: 11337 RVA: 0x000CEBD1 File Offset: 0x000CCDD1
		// (set) Token: 0x06002C4A RID: 11338 RVA: 0x000CEBD9 File Offset: 0x000CCDD9
		public int ItemHeight
		{
			get
			{
				return this.itemHeight;
			}
			set
			{
				this.itemHeight = value;
			}
		}

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x06002C4B RID: 11339 RVA: 0x000CEBE2 File Offset: 0x000CCDE2
		// (set) Token: 0x06002C4C RID: 11340 RVA: 0x000CEBEA File Offset: 0x000CCDEA
		public int ItemWidth
		{
			get
			{
				return this.itemWidth;
			}
			set
			{
				this.itemWidth = value;
			}
		}

		// Token: 0x040012EE RID: 4846
		private int itemHeight;

		// Token: 0x040012EF RID: 4847
		private int itemWidth;

		// Token: 0x040012F0 RID: 4848
		private int index;

		// Token: 0x040012F1 RID: 4849
		private readonly Graphics graphics;
	}
}
