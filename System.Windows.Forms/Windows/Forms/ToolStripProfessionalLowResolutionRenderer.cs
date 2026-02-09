using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace System.Windows.Forms
{
	// Token: 0x020003E6 RID: 998
	internal class ToolStripProfessionalLowResolutionRenderer : ToolStripProfessionalRenderer
	{
		// Token: 0x170010D2 RID: 4306
		// (get) Token: 0x060042E9 RID: 17129 RVA: 0x0000DE8C File Offset: 0x0000C08C
		internal override ToolStripRenderer RendererOverride
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060042EA RID: 17130 RVA: 0x00120147 File Offset: 0x0011E347
		protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
		{
			if (e.ToolStrip is ToolStripDropDown)
			{
				base.OnRenderToolStripBackground(e);
			}
		}

		// Token: 0x060042EB RID: 17131 RVA: 0x0012015D File Offset: 0x0011E35D
		protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
		{
			if (e.ToolStrip is MenuStrip)
			{
				return;
			}
			if (e.ToolStrip is StatusStrip)
			{
				return;
			}
			if (e.ToolStrip is ToolStripDropDown)
			{
				base.OnRenderToolStripBorder(e);
				return;
			}
			this.RenderToolStripBorderInternal(e);
		}

		// Token: 0x060042EC RID: 17132 RVA: 0x00120198 File Offset: 0x0011E398
		private void RenderToolStripBorderInternal(ToolStripRenderEventArgs e)
		{
			Rectangle rectangle = new Rectangle(Point.Empty, e.ToolStrip.Size);
			Graphics graphics = e.Graphics;
			using (Pen pen = new Pen(SystemColors.ButtonShadow))
			{
				pen.DashStyle = DashStyle.Dot;
				bool flag = (rectangle.Width & 1) == 1;
				bool flag2 = (rectangle.Height & 1) == 1;
				int num = 2;
				graphics.DrawLine(pen, rectangle.X + num, rectangle.Y, rectangle.Width - 1, rectangle.Y);
				graphics.DrawLine(pen, rectangle.X + num, rectangle.Height - 1, rectangle.Width - 1, rectangle.Height - 1);
				graphics.DrawLine(pen, rectangle.X, rectangle.Y + num, rectangle.X, rectangle.Height - 1);
				graphics.DrawLine(pen, rectangle.Width - 1, rectangle.Y + num, rectangle.Width - 1, rectangle.Height - 1);
				graphics.FillRectangle(SystemBrushes.ButtonShadow, new Rectangle(1, 1, 1, 1));
				if (flag)
				{
					graphics.FillRectangle(SystemBrushes.ButtonShadow, new Rectangle(rectangle.Width - 2, 1, 1, 1));
				}
				if (flag2)
				{
					graphics.FillRectangle(SystemBrushes.ButtonShadow, new Rectangle(1, rectangle.Height - 2, 1, 1));
				}
				if (flag2 && flag)
				{
					graphics.FillRectangle(SystemBrushes.ButtonShadow, new Rectangle(rectangle.Width - 2, rectangle.Height - 2, 1, 1));
				}
			}
		}
	}
}
