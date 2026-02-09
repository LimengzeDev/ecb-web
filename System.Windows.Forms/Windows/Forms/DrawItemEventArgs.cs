using System;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x02000229 RID: 553
	public class DrawItemEventArgs : EventArgs
	{
		// Token: 0x0600215E RID: 8542 RVA: 0x000A4920 File Offset: 0x000A2B20
		public DrawItemEventArgs(Graphics graphics, Font font, Rectangle rect, int index, DrawItemState state)
		{
			this.graphics = graphics;
			this.font = font;
			this.rect = rect;
			this.index = index;
			this.state = state;
			this.foreColor = SystemColors.WindowText;
			this.backColor = SystemColors.Window;
		}

		// Token: 0x0600215F RID: 8543 RVA: 0x000A496E File Offset: 0x000A2B6E
		public DrawItemEventArgs(Graphics graphics, Font font, Rectangle rect, int index, DrawItemState state, Color foreColor, Color backColor)
		{
			this.graphics = graphics;
			this.font = font;
			this.rect = rect;
			this.index = index;
			this.state = state;
			this.foreColor = foreColor;
			this.backColor = backColor;
		}

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x06002160 RID: 8544 RVA: 0x000A49AB File Offset: 0x000A2BAB
		public Color BackColor
		{
			get
			{
				if ((this.state & DrawItemState.Selected) == DrawItemState.Selected)
				{
					return SystemColors.Highlight;
				}
				return this.backColor;
			}
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06002161 RID: 8545 RVA: 0x000A49C4 File Offset: 0x000A2BC4
		public Rectangle Bounds
		{
			get
			{
				return this.rect;
			}
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06002162 RID: 8546 RVA: 0x000A49CC File Offset: 0x000A2BCC
		public Font Font
		{
			get
			{
				return this.font;
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06002163 RID: 8547 RVA: 0x000A49D4 File Offset: 0x000A2BD4
		public Color ForeColor
		{
			get
			{
				if ((this.state & DrawItemState.Selected) == DrawItemState.Selected)
				{
					return SystemColors.HighlightText;
				}
				return this.foreColor;
			}
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06002164 RID: 8548 RVA: 0x000A49ED File Offset: 0x000A2BED
		public Graphics Graphics
		{
			get
			{
				return this.graphics;
			}
		}

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06002165 RID: 8549 RVA: 0x000A49F5 File Offset: 0x000A2BF5
		public int Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06002166 RID: 8550 RVA: 0x000A49FD File Offset: 0x000A2BFD
		public DrawItemState State
		{
			get
			{
				return this.state;
			}
		}

		// Token: 0x06002167 RID: 8551 RVA: 0x000A4A08 File Offset: 0x000A2C08
		public virtual void DrawBackground()
		{
			Brush brush = new SolidBrush(this.BackColor);
			this.Graphics.FillRectangle(brush, this.rect);
			brush.Dispose();
		}

		// Token: 0x06002168 RID: 8552 RVA: 0x000A4A39 File Offset: 0x000A2C39
		public virtual void DrawFocusRectangle()
		{
			if ((this.state & DrawItemState.Focus) == DrawItemState.Focus && (this.state & DrawItemState.NoFocusRect) != DrawItemState.NoFocusRect)
			{
				ControlPaint.DrawFocusRectangle(this.Graphics, this.rect, this.ForeColor, this.BackColor);
			}
		}

		// Token: 0x04000E6E RID: 3694
		private Color backColor;

		// Token: 0x04000E6F RID: 3695
		private Color foreColor;

		// Token: 0x04000E70 RID: 3696
		private Font font;

		// Token: 0x04000E71 RID: 3697
		private readonly Graphics graphics;

		// Token: 0x04000E72 RID: 3698
		private readonly int index;

		// Token: 0x04000E73 RID: 3699
		private readonly Rectangle rect;

		// Token: 0x04000E74 RID: 3700
		private readonly DrawItemState state;
	}
}
