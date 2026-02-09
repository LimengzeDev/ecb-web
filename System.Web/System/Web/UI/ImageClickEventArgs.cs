using System;

namespace System.Web.UI
{
	// Token: 0x020002A8 RID: 680
	public sealed class ImageClickEventArgs : EventArgs
	{
		// Token: 0x06001F9D RID: 8093 RVA: 0x0006553C File Offset: 0x0006373C
		public ImageClickEventArgs(int x, int y)
		{
			this.X = x;
			this.Y = y;
		}

		// Token: 0x06001F9E RID: 8094 RVA: 0x00065552 File Offset: 0x00063752
		public ImageClickEventArgs(int x, int y, double xRaw, double yRaw)
		{
			this.X = x;
			this.Y = y;
			this.XRaw = xRaw;
			this.YRaw = yRaw;
		}

		// Token: 0x04001AB1 RID: 6833
		public int X;

		// Token: 0x04001AB2 RID: 6834
		public int Y;

		// Token: 0x04001AB3 RID: 6835
		public double XRaw;

		// Token: 0x04001AB4 RID: 6836
		public double YRaw;
	}
}
