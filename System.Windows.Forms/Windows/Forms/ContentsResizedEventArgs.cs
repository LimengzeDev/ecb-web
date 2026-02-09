using System;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x02000331 RID: 817
	public class ContentsResizedEventArgs : EventArgs
	{
		// Token: 0x0600327E RID: 12926 RVA: 0x000EB203 File Offset: 0x000E9403
		public ContentsResizedEventArgs(Rectangle newRectangle)
		{
			this.newRectangle = newRectangle;
		}

		// Token: 0x17000C80 RID: 3200
		// (get) Token: 0x0600327F RID: 12927 RVA: 0x000EB212 File Offset: 0x000E9412
		public Rectangle NewRectangle
		{
			get
			{
				return this.newRectangle;
			}
		}

		// Token: 0x04001E51 RID: 7761
		private readonly Rectangle newRectangle;
	}
}
