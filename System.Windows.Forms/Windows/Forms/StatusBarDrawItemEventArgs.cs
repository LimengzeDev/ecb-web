using System;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x02000364 RID: 868
	public class StatusBarDrawItemEventArgs : DrawItemEventArgs
	{
		// Token: 0x060036C2 RID: 14018 RVA: 0x000F879B File Offset: 0x000F699B
		public StatusBarDrawItemEventArgs(Graphics g, Font font, Rectangle r, int itemId, DrawItemState itemState, StatusBarPanel panel) : base(g, font, r, itemId, itemState)
		{
			this.panel = panel;
		}

		// Token: 0x060036C3 RID: 14019 RVA: 0x000F87B2 File Offset: 0x000F69B2
		public StatusBarDrawItemEventArgs(Graphics g, Font font, Rectangle r, int itemId, DrawItemState itemState, StatusBarPanel panel, Color foreColor, Color backColor) : base(g, font, r, itemId, itemState, foreColor, backColor)
		{
			this.panel = panel;
		}

		// Token: 0x17000D63 RID: 3427
		// (get) Token: 0x060036C4 RID: 14020 RVA: 0x000F87CD File Offset: 0x000F69CD
		public StatusBarPanel Panel
		{
			get
			{
				return this.panel;
			}
		}

		// Token: 0x040021C8 RID: 8648
		private readonly StatusBarPanel panel;
	}
}
