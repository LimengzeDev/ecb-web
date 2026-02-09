using System;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x02000290 RID: 656
	public class InvalidateEventArgs : EventArgs
	{
		// Token: 0x060026DA RID: 9946 RVA: 0x000B78DB File Offset: 0x000B5ADB
		public InvalidateEventArgs(Rectangle invalidRect)
		{
			this.invalidRect = invalidRect;
		}

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x060026DB RID: 9947 RVA: 0x000B78EA File Offset: 0x000B5AEA
		public Rectangle InvalidRect
		{
			get
			{
				return this.invalidRect;
			}
		}

		// Token: 0x04001069 RID: 4201
		private readonly Rectangle invalidRect;
	}
}
