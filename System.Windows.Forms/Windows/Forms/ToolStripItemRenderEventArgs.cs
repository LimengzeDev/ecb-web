using System;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x020003CA RID: 970
	public class ToolStripItemRenderEventArgs : EventArgs
	{
		// Token: 0x06004073 RID: 16499 RVA: 0x00116752 File Offset: 0x00114952
		public ToolStripItemRenderEventArgs(Graphics g, ToolStripItem item)
		{
			this.item = item;
			this.graphics = g;
		}

		// Token: 0x17001016 RID: 4118
		// (get) Token: 0x06004074 RID: 16500 RVA: 0x00116768 File Offset: 0x00114968
		public Graphics Graphics
		{
			get
			{
				return this.graphics;
			}
		}

		// Token: 0x17001017 RID: 4119
		// (get) Token: 0x06004075 RID: 16501 RVA: 0x00116770 File Offset: 0x00114970
		public ToolStripItem Item
		{
			get
			{
				return this.item;
			}
		}

		// Token: 0x17001018 RID: 4120
		// (get) Token: 0x06004076 RID: 16502 RVA: 0x00116778 File Offset: 0x00114978
		public ToolStrip ToolStrip
		{
			get
			{
				return this.item.ParentInternal;
			}
		}

		// Token: 0x040024BD RID: 9405
		private ToolStripItem item;

		// Token: 0x040024BE RID: 9406
		private Graphics graphics;
	}
}
