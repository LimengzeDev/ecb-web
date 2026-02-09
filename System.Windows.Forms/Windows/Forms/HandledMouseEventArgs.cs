using System;

namespace System.Windows.Forms
{
	// Token: 0x0200025F RID: 607
	public class HandledMouseEventArgs : MouseEventArgs
	{
		// Token: 0x060024AE RID: 9390 RVA: 0x000B20CE File Offset: 0x000B02CE
		public HandledMouseEventArgs(MouseButtons button, int clicks, int x, int y, int delta) : this(button, clicks, x, y, delta, false)
		{
		}

		// Token: 0x060024AF RID: 9391 RVA: 0x000B20DE File Offset: 0x000B02DE
		public HandledMouseEventArgs(MouseButtons button, int clicks, int x, int y, int delta, bool defaultHandledValue) : base(button, clicks, x, y, delta)
		{
			this.handled = defaultHandledValue;
		}

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x060024B0 RID: 9392 RVA: 0x000B20F5 File Offset: 0x000B02F5
		// (set) Token: 0x060024B1 RID: 9393 RVA: 0x000B20FD File Offset: 0x000B02FD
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

		// Token: 0x04000FB3 RID: 4019
		private bool handled;
	}
}
