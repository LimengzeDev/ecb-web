using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x02000261 RID: 609
	[ComVisible(true)]
	public class HelpEventArgs : EventArgs
	{
		// Token: 0x060024BE RID: 9406 RVA: 0x000B2724 File Offset: 0x000B0924
		public HelpEventArgs(Point mousePos)
		{
			this.mousePos = mousePos;
		}

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x060024BF RID: 9407 RVA: 0x000B2733 File Offset: 0x000B0933
		public Point MousePos
		{
			get
			{
				return this.mousePos;
			}
		}

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x060024C0 RID: 9408 RVA: 0x000B273B File Offset: 0x000B093B
		// (set) Token: 0x060024C1 RID: 9409 RVA: 0x000B2743 File Offset: 0x000B0943
		public bool Handled
		{
			get
			{
				return this.handled;
			}
			set
			{
				this.handled = value;
			}
		}

		// Token: 0x04000FD3 RID: 4051
		private readonly Point mousePos;

		// Token: 0x04000FD4 RID: 4052
		private bool handled;
	}
}
