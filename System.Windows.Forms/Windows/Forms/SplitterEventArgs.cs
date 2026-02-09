using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x02000360 RID: 864
	[ComVisible(true)]
	public class SplitterEventArgs : EventArgs
	{
		// Token: 0x06003635 RID: 13877 RVA: 0x000F7759 File Offset: 0x000F5959
		public SplitterEventArgs(int x, int y, int splitX, int splitY)
		{
			this.x = x;
			this.y = y;
			this.splitX = splitX;
			this.splitY = splitY;
		}

		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x06003636 RID: 13878 RVA: 0x000F777E File Offset: 0x000F597E
		public int X
		{
			get
			{
				return this.x;
			}
		}

		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x06003637 RID: 13879 RVA: 0x000F7786 File Offset: 0x000F5986
		public int Y
		{
			get
			{
				return this.y;
			}
		}

		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x06003638 RID: 13880 RVA: 0x000F778E File Offset: 0x000F598E
		// (set) Token: 0x06003639 RID: 13881 RVA: 0x000F7796 File Offset: 0x000F5996
		public int SplitX
		{
			get
			{
				return this.splitX;
			}
			set
			{
				this.splitX = value;
			}
		}

		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x0600363A RID: 13882 RVA: 0x000F779F File Offset: 0x000F599F
		// (set) Token: 0x0600363B RID: 13883 RVA: 0x000F77A7 File Offset: 0x000F59A7
		public int SplitY
		{
			get
			{
				return this.splitY;
			}
			set
			{
				this.splitY = value;
			}
		}

		// Token: 0x040021B2 RID: 8626
		private readonly int x;

		// Token: 0x040021B3 RID: 8627
		private readonly int y;

		// Token: 0x040021B4 RID: 8628
		private int splitX;

		// Token: 0x040021B5 RID: 8629
		private int splitY;
	}
}
