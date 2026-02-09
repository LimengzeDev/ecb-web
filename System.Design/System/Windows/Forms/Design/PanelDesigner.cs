using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200031C RID: 796
	internal class PanelDesigner : ScrollableControlDesigner
	{
		// Token: 0x06001F65 RID: 8037 RVA: 0x000BD49C File Offset: 0x000BB69C
		public PanelDesigner()
		{
			base.AutoResizeHandles = true;
		}

		// Token: 0x06001F66 RID: 8038 RVA: 0x000BD4AC File Offset: 0x000BB6AC
		protected virtual void DrawBorder(Graphics graphics)
		{
			Panel panel = (Panel)base.Component;
			if (panel == null || !panel.Visible)
			{
				return;
			}
			Pen borderPen = this.BorderPen;
			Rectangle clientRectangle = this.Control.ClientRectangle;
			int num = clientRectangle.Width;
			clientRectangle.Width = num - 1;
			num = clientRectangle.Height;
			clientRectangle.Height = num - 1;
			graphics.DrawRectangle(borderPen, clientRectangle);
			borderPen.Dispose();
		}

		// Token: 0x06001F67 RID: 8039 RVA: 0x000BD514 File Offset: 0x000BB714
		protected override void OnPaintAdornments(PaintEventArgs pe)
		{
			Panel panel = (Panel)base.Component;
			if (panel.BorderStyle == BorderStyle.None)
			{
				this.DrawBorder(pe.Graphics);
			}
			base.OnPaintAdornments(pe);
		}

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06001F68 RID: 8040 RVA: 0x000BD548 File Offset: 0x000BB748
		protected Pen BorderPen
		{
			get
			{
				Color color = ((double)this.Control.BackColor.GetBrightness() < 0.5) ? ControlPaint.Light(this.Control.BackColor) : ControlPaint.Dark(this.Control.BackColor);
				return new Pen(color)
				{
					DashStyle = DashStyle.Dash
				};
			}
		}
	}
}
