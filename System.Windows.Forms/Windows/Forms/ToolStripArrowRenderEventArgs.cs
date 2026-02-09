using System;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x020003A3 RID: 931
	public class ToolStripArrowRenderEventArgs : EventArgs
	{
		// Token: 0x06003C07 RID: 15367 RVA: 0x0010A5C0 File Offset: 0x001087C0
		public ToolStripArrowRenderEventArgs(Graphics g, ToolStripItem toolStripItem, Rectangle arrowRectangle, Color arrowColor, ArrowDirection arrowDirection)
		{
			this.item = toolStripItem;
			this.graphics = g;
			this.arrowRect = arrowRectangle;
			this.defaultArrowColor = arrowColor;
			this.arrowDirection = arrowDirection;
		}

		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x06003C08 RID: 15368 RVA: 0x0010A621 File Offset: 0x00108821
		// (set) Token: 0x06003C09 RID: 15369 RVA: 0x0010A629 File Offset: 0x00108829
		public Rectangle ArrowRectangle
		{
			get
			{
				return this.arrowRect;
			}
			set
			{
				this.arrowRect = value;
			}
		}

		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x06003C0A RID: 15370 RVA: 0x0010A632 File Offset: 0x00108832
		// (set) Token: 0x06003C0B RID: 15371 RVA: 0x0010A649 File Offset: 0x00108849
		public Color ArrowColor
		{
			get
			{
				if (this.arrowColorChanged)
				{
					return this.arrowColor;
				}
				return this.DefaultArrowColor;
			}
			set
			{
				this.arrowColor = value;
				this.arrowColorChanged = true;
			}
		}

		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x06003C0C RID: 15372 RVA: 0x0010A659 File Offset: 0x00108859
		// (set) Token: 0x06003C0D RID: 15373 RVA: 0x0010A661 File Offset: 0x00108861
		internal Color DefaultArrowColor
		{
			get
			{
				return this.defaultArrowColor;
			}
			set
			{
				this.defaultArrowColor = value;
			}
		}

		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x06003C0E RID: 15374 RVA: 0x0010A66A File Offset: 0x0010886A
		// (set) Token: 0x06003C0F RID: 15375 RVA: 0x0010A672 File Offset: 0x00108872
		public ArrowDirection Direction
		{
			get
			{
				return this.arrowDirection;
			}
			set
			{
				this.arrowDirection = value;
			}
		}

		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x06003C10 RID: 15376 RVA: 0x0010A67B File Offset: 0x0010887B
		public Graphics Graphics
		{
			get
			{
				return this.graphics;
			}
		}

		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x06003C11 RID: 15377 RVA: 0x0010A683 File Offset: 0x00108883
		public ToolStripItem Item
		{
			get
			{
				return this.item;
			}
		}

		// Token: 0x04002390 RID: 9104
		private Graphics graphics;

		// Token: 0x04002391 RID: 9105
		private Rectangle arrowRect = Rectangle.Empty;

		// Token: 0x04002392 RID: 9106
		private Color arrowColor = Color.Empty;

		// Token: 0x04002393 RID: 9107
		private Color defaultArrowColor = Color.Empty;

		// Token: 0x04002394 RID: 9108
		private ArrowDirection arrowDirection = ArrowDirection.Down;

		// Token: 0x04002395 RID: 9109
		private ToolStripItem item;

		// Token: 0x04002396 RID: 9110
		private bool arrowColorChanged;
	}
}
