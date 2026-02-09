using System;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x020003EF RID: 1007
	public class ToolStripSeparatorRenderEventArgs : ToolStripItemRenderEventArgs
	{
		// Token: 0x060043E7 RID: 17383 RVA: 0x00122499 File Offset: 0x00120699
		public ToolStripSeparatorRenderEventArgs(Graphics g, ToolStripSeparator separator, bool vertical) : base(g, separator)
		{
			this.vertical = vertical;
		}

		// Token: 0x17001108 RID: 4360
		// (get) Token: 0x060043E8 RID: 17384 RVA: 0x001224AA File Offset: 0x001206AA
		public bool Vertical
		{
			get
			{
				return this.vertical;
			}
		}

		// Token: 0x040025B4 RID: 9652
		private bool vertical;
	}
}
