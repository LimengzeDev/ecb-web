using System;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x020003E1 RID: 993
	public class ToolStripContentPanelRenderEventArgs : EventArgs
	{
		// Token: 0x06004275 RID: 17013 RVA: 0x0011C8CB File Offset: 0x0011AACB
		public ToolStripContentPanelRenderEventArgs(Graphics g, ToolStripContentPanel contentPanel)
		{
			this.contentPanel = contentPanel;
			this.graphics = g;
		}

		// Token: 0x170010B0 RID: 4272
		// (get) Token: 0x06004276 RID: 17014 RVA: 0x0011C8E1 File Offset: 0x0011AAE1
		public Graphics Graphics
		{
			get
			{
				return this.graphics;
			}
		}

		// Token: 0x170010B1 RID: 4273
		// (get) Token: 0x06004277 RID: 17015 RVA: 0x0011C8E9 File Offset: 0x0011AAE9
		// (set) Token: 0x06004278 RID: 17016 RVA: 0x0011C8F1 File Offset: 0x0011AAF1
		public bool Handled
		{
			get
			{
				return this.handled;
			}
			set
			{
				this.handled = value;
			}
		}

		// Token: 0x170010B2 RID: 4274
		// (get) Token: 0x06004279 RID: 17017 RVA: 0x0011C8FA File Offset: 0x0011AAFA
		public ToolStripContentPanel ToolStripContentPanel
		{
			get
			{
				return this.contentPanel;
			}
		}

		// Token: 0x0400254A RID: 9546
		private ToolStripContentPanel contentPanel;

		// Token: 0x0400254B RID: 9547
		private Graphics graphics;

		// Token: 0x0400254C RID: 9548
		private bool handled;
	}
}
