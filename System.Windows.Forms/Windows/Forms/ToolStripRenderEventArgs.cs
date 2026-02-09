using System;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x020003EA RID: 1002
	public class ToolStripRenderEventArgs : EventArgs
	{
		// Token: 0x06004393 RID: 17299 RVA: 0x00121D64 File Offset: 0x0011FF64
		public ToolStripRenderEventArgs(Graphics g, ToolStrip toolStrip)
		{
			this.toolStrip = toolStrip;
			this.graphics = g;
			this.affectedBounds = new Rectangle(Point.Empty, toolStrip.Size);
		}

		// Token: 0x06004394 RID: 17300 RVA: 0x00121DB1 File Offset: 0x0011FFB1
		public ToolStripRenderEventArgs(Graphics g, ToolStrip toolStrip, Rectangle affectedBounds, Color backColor)
		{
			this.toolStrip = toolStrip;
			this.affectedBounds = affectedBounds;
			this.graphics = g;
			this.backColor = backColor;
		}

		// Token: 0x170010E6 RID: 4326
		// (get) Token: 0x06004395 RID: 17301 RVA: 0x00121DEC File Offset: 0x0011FFEC
		public Rectangle AffectedBounds
		{
			get
			{
				return this.affectedBounds;
			}
		}

		// Token: 0x170010E7 RID: 4327
		// (get) Token: 0x06004396 RID: 17302 RVA: 0x00121DF4 File Offset: 0x0011FFF4
		public Color BackColor
		{
			get
			{
				if (this.backColor == Color.Empty)
				{
					this.backColor = this.toolStrip.RawBackColor;
					if (this.backColor == Color.Empty)
					{
						if (this.toolStrip is ToolStripDropDown)
						{
							this.backColor = SystemColors.Menu;
						}
						else if (this.toolStrip is MenuStrip)
						{
							this.backColor = SystemColors.MenuBar;
						}
						else
						{
							this.backColor = SystemColors.Control;
						}
					}
				}
				return this.backColor;
			}
		}

		// Token: 0x170010E8 RID: 4328
		// (get) Token: 0x06004397 RID: 17303 RVA: 0x00121E7B File Offset: 0x0012007B
		public Graphics Graphics
		{
			get
			{
				return this.graphics;
			}
		}

		// Token: 0x170010E9 RID: 4329
		// (get) Token: 0x06004398 RID: 17304 RVA: 0x00121E83 File Offset: 0x00120083
		public ToolStrip ToolStrip
		{
			get
			{
				return this.toolStrip;
			}
		}

		// Token: 0x170010EA RID: 4330
		// (get) Token: 0x06004399 RID: 17305 RVA: 0x00121E8C File Offset: 0x0012008C
		public Rectangle ConnectedArea
		{
			get
			{
				ToolStripDropDown toolStripDropDown = this.toolStrip as ToolStripDropDown;
				if (toolStripDropDown != null)
				{
					ToolStripDropDownItem toolStripDropDownItem = toolStripDropDown.OwnerItem as ToolStripDropDownItem;
					if (toolStripDropDownItem is MdiControlStrip.SystemMenuItem)
					{
						return Rectangle.Empty;
					}
					if (toolStripDropDownItem != null && toolStripDropDownItem.ParentInternal != null && !toolStripDropDownItem.IsOnDropDown)
					{
						Rectangle rect = new Rectangle(this.toolStrip.PointToClient(toolStripDropDownItem.TranslatePoint(Point.Empty, ToolStripPointType.ToolStripItemCoords, ToolStripPointType.ScreenCoords)), toolStripDropDownItem.Size);
						Rectangle bounds = this.ToolStrip.Bounds;
						Rectangle clientRectangle = this.ToolStrip.ClientRectangle;
						clientRectangle.Inflate(1, 1);
						if (clientRectangle.IntersectsWith(rect))
						{
							switch (toolStripDropDownItem.DropDownDirection)
							{
							case ToolStripDropDownDirection.AboveLeft:
							case ToolStripDropDownDirection.AboveRight:
								return Rectangle.Empty;
							case ToolStripDropDownDirection.BelowLeft:
							case ToolStripDropDownDirection.BelowRight:
								clientRectangle.Intersect(rect);
								if (clientRectangle.Height == 2)
								{
									return new Rectangle(rect.X + 1, 0, rect.Width - 2, 2);
								}
								return Rectangle.Empty;
							case ToolStripDropDownDirection.Left:
							case ToolStripDropDownDirection.Right:
								return Rectangle.Empty;
							}
						}
					}
				}
				return Rectangle.Empty;
			}
		}

		// Token: 0x040025A3 RID: 9635
		private ToolStrip toolStrip;

		// Token: 0x040025A4 RID: 9636
		private Graphics graphics;

		// Token: 0x040025A5 RID: 9637
		private Rectangle affectedBounds = Rectangle.Empty;

		// Token: 0x040025A6 RID: 9638
		private Color backColor = Color.Empty;
	}
}
