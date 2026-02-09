using System;

namespace System.Windows.Forms
{
	// Token: 0x020003C2 RID: 962
	public class ToolStripItemEventArgs : EventArgs
	{
		// Token: 0x06004061 RID: 16481 RVA: 0x00116699 File Offset: 0x00114899
		public ToolStripItemEventArgs(ToolStripItem item)
		{
			this.item = item;
		}

		// Token: 0x17001011 RID: 4113
		// (get) Token: 0x06004062 RID: 16482 RVA: 0x001166A8 File Offset: 0x001148A8
		public ToolStripItem Item
		{
			get
			{
				return this.item;
			}
		}

		// Token: 0x040024A2 RID: 9378
		private ToolStripItem item;
	}
}
