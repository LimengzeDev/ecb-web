using System;

namespace System.Windows.Forms
{
	// Token: 0x02000369 RID: 873
	public class StatusBarPanelClickEventArgs : MouseEventArgs
	{
		// Token: 0x060036F0 RID: 14064 RVA: 0x000F8FFF File Offset: 0x000F71FF
		public StatusBarPanelClickEventArgs(StatusBarPanel statusBarPanel, MouseButtons button, int clicks, int x, int y) : base(button, clicks, x, y, 0)
		{
			this.statusBarPanel = statusBarPanel;
		}

		// Token: 0x17000D74 RID: 3444
		// (get) Token: 0x060036F1 RID: 14065 RVA: 0x000F9015 File Offset: 0x000F7215
		public StatusBarPanel StatusBarPanel
		{
			get
			{
				return this.statusBarPanel;
			}
		}

		// Token: 0x040021E4 RID: 8676
		private readonly StatusBarPanel statusBarPanel;
	}
}
