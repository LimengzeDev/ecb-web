using System;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x02000233 RID: 563
	public class DrawToolTipEventArgs : EventArgs
	{
		// Token: 0x060021A3 RID: 8611 RVA: 0x000A5164 File Offset: 0x000A3364
		public DrawToolTipEventArgs(Graphics graphics, IWin32Window associatedWindow, Control associatedControl, Rectangle bounds, string toolTipText, Color backColor, Color foreColor, Font font)
		{
			this.graphics = graphics;
			this.associatedWindow = associatedWindow;
			this.associatedControl = associatedControl;
			this.bounds = bounds;
			this.toolTipText = toolTipText;
			this.backColor = backColor;
			this.foreColor = foreColor;
			this.font = font;
		}

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x060021A4 RID: 8612 RVA: 0x000A51B4 File Offset: 0x000A33B4
		public Graphics Graphics
		{
			get
			{
				return this.graphics;
			}
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x060021A5 RID: 8613 RVA: 0x000A51BC File Offset: 0x000A33BC
		public IWin32Window AssociatedWindow
		{
			get
			{
				return this.associatedWindow;
			}
		}

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x060021A6 RID: 8614 RVA: 0x000A51C4 File Offset: 0x000A33C4
		public Control AssociatedControl
		{
			get
			{
				return this.associatedControl;
			}
		}

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x060021A7 RID: 8615 RVA: 0x000A51CC File Offset: 0x000A33CC
		public Rectangle Bounds
		{
			get
			{
				return this.bounds;
			}
		}

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x060021A8 RID: 8616 RVA: 0x000A51D4 File Offset: 0x000A33D4
		public string ToolTipText
		{
			get
			{
				return this.toolTipText;
			}
		}

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x060021A9 RID: 8617 RVA: 0x000A51DC File Offset: 0x000A33DC
		public Font Font
		{
			get
			{
				return this.font;
			}
		}

		// Token: 0x060021AA RID: 8618 RVA: 0x000A51E4 File Offset: 0x000A33E4
		public void DrawBackground()
		{
			Brush brush = new SolidBrush(this.backColor);
			this.Graphics.FillRectangle(brush, this.bounds);
			brush.Dispose();
		}

		// Token: 0x060021AB RID: 8619 RVA: 0x000A5215 File Offset: 0x000A3415
		public void DrawText()
		{
			this.DrawText(TextFormatFlags.HidePrefix | TextFormatFlags.HorizontalCenter | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
		}

		// Token: 0x060021AC RID: 8620 RVA: 0x000A5222 File Offset: 0x000A3422
		public void DrawText(TextFormatFlags flags)
		{
			TextRenderer.DrawText(this.graphics, this.toolTipText, this.font, this.bounds, this.foreColor, flags);
		}

		// Token: 0x060021AD RID: 8621 RVA: 0x000A5248 File Offset: 0x000A3448
		public void DrawBorder()
		{
			ControlPaint.DrawBorder(this.graphics, this.bounds, SystemColors.WindowFrame, ButtonBorderStyle.Solid);
		}

		// Token: 0x04000E9E RID: 3742
		private readonly Graphics graphics;

		// Token: 0x04000E9F RID: 3743
		private readonly IWin32Window associatedWindow;

		// Token: 0x04000EA0 RID: 3744
		private readonly Control associatedControl;

		// Token: 0x04000EA1 RID: 3745
		private readonly Rectangle bounds;

		// Token: 0x04000EA2 RID: 3746
		private readonly string toolTipText;

		// Token: 0x04000EA3 RID: 3747
		private readonly Color backColor;

		// Token: 0x04000EA4 RID: 3748
		private readonly Color foreColor;

		// Token: 0x04000EA5 RID: 3749
		private readonly Font font;
	}
}
