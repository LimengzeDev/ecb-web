using System;

namespace System.Windows.Forms
{
	// Token: 0x0200015D RID: 349
	public class ControlEventArgs : EventArgs
	{
		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000FCE RID: 4046 RVA: 0x0003528E File Offset: 0x0003348E
		public Control Control
		{
			get
			{
				return this.control;
			}
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x00035296 File Offset: 0x00033496
		public ControlEventArgs(Control control)
		{
			this.control = control;
		}

		// Token: 0x04000855 RID: 2133
		private Control control;
	}
}
