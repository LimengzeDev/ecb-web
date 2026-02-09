using System;

namespace System.Windows.Forms
{
	// Token: 0x020003BE RID: 958
	public class ToolStripItemClickedEventArgs : EventArgs
	{
		// Token: 0x06004032 RID: 16434 RVA: 0x00115DD9 File Offset: 0x00113FD9
		public ToolStripItemClickedEventArgs(ToolStripItem clickedItem)
		{
			this.clickedItem = clickedItem;
		}

		// Token: 0x1700100B RID: 4107
		// (get) Token: 0x06004033 RID: 16435 RVA: 0x00115DE8 File Offset: 0x00113FE8
		public ToolStripItem ClickedItem
		{
			get
			{
				return this.clickedItem;
			}
		}

		// Token: 0x04002498 RID: 9368
		private ToolStripItem clickedItem;
	}
}
