using System;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x02000235 RID: 565
	public class DrawTreeNodeEventArgs : EventArgs
	{
		// Token: 0x060021B2 RID: 8626 RVA: 0x000A5261 File Offset: 0x000A3461
		public DrawTreeNodeEventArgs(Graphics graphics, TreeNode node, Rectangle bounds, TreeNodeStates state)
		{
			this.graphics = graphics;
			this.node = node;
			this.bounds = bounds;
			this.state = state;
			this.drawDefault = false;
		}

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x060021B3 RID: 8627 RVA: 0x000A528D File Offset: 0x000A348D
		// (set) Token: 0x060021B4 RID: 8628 RVA: 0x000A5295 File Offset: 0x000A3495
		public bool DrawDefault
		{
			get
			{
				return this.drawDefault;
			}
			set
			{
				this.drawDefault = value;
			}
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x060021B5 RID: 8629 RVA: 0x000A529E File Offset: 0x000A349E
		public Graphics Graphics
		{
			get
			{
				return this.graphics;
			}
		}

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x060021B6 RID: 8630 RVA: 0x000A52A6 File Offset: 0x000A34A6
		public TreeNode Node
		{
			get
			{
				return this.node;
			}
		}

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x060021B7 RID: 8631 RVA: 0x000A52AE File Offset: 0x000A34AE
		public Rectangle Bounds
		{
			get
			{
				return this.bounds;
			}
		}

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x060021B8 RID: 8632 RVA: 0x000A52B6 File Offset: 0x000A34B6
		public TreeNodeStates State
		{
			get
			{
				return this.state;
			}
		}

		// Token: 0x04000EA6 RID: 3750
		private readonly Graphics graphics;

		// Token: 0x04000EA7 RID: 3751
		private readonly TreeNode node;

		// Token: 0x04000EA8 RID: 3752
		private readonly Rectangle bounds;

		// Token: 0x04000EA9 RID: 3753
		private readonly TreeNodeStates state;

		// Token: 0x04000EAA RID: 3754
		private bool drawDefault;
	}
}
