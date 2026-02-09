using System;

namespace System.Windows.Forms
{
	// Token: 0x02000379 RID: 889
	public class TabControlEventArgs : EventArgs
	{
		// Token: 0x06003849 RID: 14409 RVA: 0x000FD0B0 File Offset: 0x000FB2B0
		public TabControlEventArgs(TabPage tabPage, int tabPageIndex, TabControlAction action)
		{
			this.tabPage = tabPage;
			this.tabPageIndex = tabPageIndex;
			this.action = action;
		}

		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x0600384A RID: 14410 RVA: 0x000FD0CD File Offset: 0x000FB2CD
		public TabPage TabPage
		{
			get
			{
				return this.tabPage;
			}
		}

		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x0600384B RID: 14411 RVA: 0x000FD0D5 File Offset: 0x000FB2D5
		public int TabPageIndex
		{
			get
			{
				return this.tabPageIndex;
			}
		}

		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x0600384C RID: 14412 RVA: 0x000FD0DD File Offset: 0x000FB2DD
		public TabControlAction Action
		{
			get
			{
				return this.action;
			}
		}

		// Token: 0x0400225A RID: 8794
		private TabPage tabPage;

		// Token: 0x0400225B RID: 8795
		private int tabPageIndex;

		// Token: 0x0400225C RID: 8796
		private TabControlAction action;
	}
}
