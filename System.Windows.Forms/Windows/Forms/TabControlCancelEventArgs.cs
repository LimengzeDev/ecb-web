using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x02000377 RID: 887
	public class TabControlCancelEventArgs : CancelEventArgs
	{
		// Token: 0x06003841 RID: 14401 RVA: 0x000FD079 File Offset: 0x000FB279
		public TabControlCancelEventArgs(TabPage tabPage, int tabPageIndex, bool cancel, TabControlAction action) : base(cancel)
		{
			this.tabPage = tabPage;
			this.tabPageIndex = tabPageIndex;
			this.action = action;
		}

		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x06003842 RID: 14402 RVA: 0x000FD098 File Offset: 0x000FB298
		public TabPage TabPage
		{
			get
			{
				return this.tabPage;
			}
		}

		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x06003843 RID: 14403 RVA: 0x000FD0A0 File Offset: 0x000FB2A0
		public int TabPageIndex
		{
			get
			{
				return this.tabPageIndex;
			}
		}

		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x06003844 RID: 14404 RVA: 0x000FD0A8 File Offset: 0x000FB2A8
		public TabControlAction Action
		{
			get
			{
				return this.action;
			}
		}

		// Token: 0x04002257 RID: 8791
		private TabPage tabPage;

		// Token: 0x04002258 RID: 8792
		private int tabPageIndex;

		// Token: 0x04002259 RID: 8793
		private TabControlAction action;
	}
}
