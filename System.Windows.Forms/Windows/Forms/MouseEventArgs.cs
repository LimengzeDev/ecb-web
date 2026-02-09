using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x020002F2 RID: 754
	[ComVisible(true)]
	public class MouseEventArgs : EventArgs
	{
		// Token: 0x06002DCD RID: 11725 RVA: 0x000D5240 File Offset: 0x000D3440
		public MouseEventArgs(MouseButtons button, int clicks, int x, int y, int delta)
		{
			this.button = button;
			this.clicks = clicks;
			this.x = x;
			this.y = y;
			this.delta = delta;
		}

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x06002DCE RID: 11726 RVA: 0x000D526D File Offset: 0x000D346D
		public MouseButtons Button
		{
			get
			{
				return this.button;
			}
		}

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x06002DCF RID: 11727 RVA: 0x000D5275 File Offset: 0x000D3475
		public int Clicks
		{
			get
			{
				return this.clicks;
			}
		}

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x06002DD0 RID: 11728 RVA: 0x000D527D File Offset: 0x000D347D
		public int X
		{
			get
			{
				return this.x;
			}
		}

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x06002DD1 RID: 11729 RVA: 0x000D5285 File Offset: 0x000D3485
		public int Y
		{
			get
			{
				return this.y;
			}
		}

		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x06002DD2 RID: 11730 RVA: 0x000D528D File Offset: 0x000D348D
		public int Delta
		{
			get
			{
				return this.delta;
			}
		}

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x06002DD3 RID: 11731 RVA: 0x000D5295 File Offset: 0x000D3495
		public Point Location
		{
			get
			{
				return new Point(this.x, this.y);
			}
		}

		// Token: 0x0400138C RID: 5004
		private readonly MouseButtons button;

		// Token: 0x0400138D RID: 5005
		private readonly int clicks;

		// Token: 0x0400138E RID: 5006
		private readonly int x;

		// Token: 0x0400138F RID: 5007
		private readonly int y;

		// Token: 0x04001390 RID: 5008
		private readonly int delta;
	}
}
