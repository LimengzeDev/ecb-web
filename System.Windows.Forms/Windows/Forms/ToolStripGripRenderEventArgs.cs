using System;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x020003B7 RID: 951
	public class ToolStripGripRenderEventArgs : ToolStripRenderEventArgs
	{
		// Token: 0x06003EB6 RID: 16054 RVA: 0x001121FB File Offset: 0x001103FB
		public ToolStripGripRenderEventArgs(Graphics g, ToolStrip toolStrip) : base(g, toolStrip)
		{
		}

		// Token: 0x17000FA4 RID: 4004
		// (get) Token: 0x06003EB7 RID: 16055 RVA: 0x00112205 File Offset: 0x00110405
		public Rectangle GripBounds
		{
			get
			{
				return base.ToolStrip.GripRectangle;
			}
		}

		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x06003EB8 RID: 16056 RVA: 0x00112212 File Offset: 0x00110412
		public ToolStripGripDisplayStyle GripDisplayStyle
		{
			get
			{
				return base.ToolStrip.GripDisplayStyle;
			}
		}

		// Token: 0x17000FA6 RID: 4006
		// (get) Token: 0x06003EB9 RID: 16057 RVA: 0x0011221F File Offset: 0x0011041F
		public ToolStripGripStyle GripStyle
		{
			get
			{
				return base.ToolStrip.GripStyle;
			}
		}
	}
}
