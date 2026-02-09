using System;
using System.ComponentModel;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x020003FA RID: 1018
	internal class ToolStripLocationCancelEventArgs : CancelEventArgs
	{
		// Token: 0x060044F5 RID: 17653 RVA: 0x00125F3C File Offset: 0x0012413C
		public ToolStripLocationCancelEventArgs(Point newLocation, bool value) : base(value)
		{
			this.newLocation = newLocation;
		}

		// Token: 0x1700114A RID: 4426
		// (get) Token: 0x060044F6 RID: 17654 RVA: 0x00125F4C File Offset: 0x0012414C
		public Point NewLocation
		{
			get
			{
				return this.newLocation;
			}
		}

		// Token: 0x040025EF RID: 9711
		private Point newLocation;
	}
}
