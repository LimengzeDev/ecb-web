using System;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x020003DF RID: 991
	public class ToolStripPanelRenderEventArgs : EventArgs
	{
		// Token: 0x0600426C RID: 17004 RVA: 0x0011C894 File Offset: 0x0011AA94
		public ToolStripPanelRenderEventArgs(Graphics g, ToolStripPanel toolStripPanel)
		{
			this.toolStripPanel = toolStripPanel;
			this.graphics = g;
		}

		// Token: 0x170010AD RID: 4269
		// (get) Token: 0x0600426D RID: 17005 RVA: 0x0011C8AA File Offset: 0x0011AAAA
		public Graphics Graphics
		{
			get
			{
				return this.graphics;
			}
		}

		// Token: 0x170010AE RID: 4270
		// (get) Token: 0x0600426E RID: 17006 RVA: 0x0011C8B2 File Offset: 0x0011AAB2
		public ToolStripPanel ToolStripPanel
		{
			get
			{
				return this.toolStripPanel;
			}
		}

		// Token: 0x170010AF RID: 4271
		// (get) Token: 0x0600426F RID: 17007 RVA: 0x0011C8BA File Offset: 0x0011AABA
		// (set) Token: 0x06004270 RID: 17008 RVA: 0x0011C8C2 File Offset: 0x0011AAC2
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

		// Token: 0x04002547 RID: 9543
		private ToolStripPanel toolStripPanel;

		// Token: 0x04002548 RID: 9544
		private Graphics graphics;

		// Token: 0x04002549 RID: 9545
		private bool handled;
	}
}
