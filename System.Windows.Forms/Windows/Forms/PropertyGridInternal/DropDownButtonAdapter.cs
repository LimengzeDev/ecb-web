using System;
using System.Drawing;
using System.Windows.Forms.ButtonInternal;

namespace System.Windows.Forms.PropertyGridInternal
{
	// Token: 0x0200047F RID: 1151
	internal class DropDownButtonAdapter : ButtonStandardAdapter
	{
		// Token: 0x06004D6D RID: 19821 RVA: 0x0013D6A9 File Offset: 0x0013B8A9
		internal DropDownButtonAdapter(ButtonBase control) : base(control)
		{
		}

		// Token: 0x06004D6E RID: 19822 RVA: 0x0013D6B4 File Offset: 0x0013B8B4
		private void DDB_Draw3DBorder(Graphics g, Rectangle r, bool raised)
		{
			if (base.Control.BackColor != SystemColors.Control && SystemInformation.HighContrast)
			{
				if (raised)
				{
					Color color = ControlPaint.LightLight(base.Control.BackColor);
					ControlPaint.DrawBorder(g, r, color, 1, ButtonBorderStyle.Outset, color, 1, ButtonBorderStyle.Outset, color, 2, ButtonBorderStyle.Inset, color, 2, ButtonBorderStyle.Inset);
					return;
				}
				ControlPaint.DrawBorder(g, r, ControlPaint.Dark(base.Control.BackColor), ButtonBorderStyle.Solid);
				return;
			}
			else
			{
				if (raised)
				{
					Color color2 = ControlPaint.Light(base.Control.BackColor);
					ControlPaint.DrawBorder(g, r, color2, 1, ButtonBorderStyle.Solid, color2, 1, ButtonBorderStyle.Solid, base.Control.BackColor, 2, ButtonBorderStyle.Outset, base.Control.BackColor, 2, ButtonBorderStyle.Outset);
					Rectangle bounds = r;
					bounds.Offset(1, 1);
					bounds.Width -= 3;
					bounds.Height -= 3;
					color2 = ControlPaint.LightLight(base.Control.BackColor);
					ControlPaint.DrawBorder(g, bounds, color2, 1, ButtonBorderStyle.Solid, color2, 1, ButtonBorderStyle.Solid, color2, 1, ButtonBorderStyle.None, color2, 1, ButtonBorderStyle.None);
					return;
				}
				ControlPaint.DrawBorder(g, r, ControlPaint.Dark(base.Control.BackColor), ButtonBorderStyle.Solid);
				return;
			}
		}

		// Token: 0x06004D6F RID: 19823 RVA: 0x0013D7C4 File Offset: 0x0013B9C4
		internal override void PaintUp(PaintEventArgs pevent, CheckState state)
		{
			base.PaintUp(pevent, state);
			if (!Application.RenderWithVisualStyles)
			{
				this.DDB_Draw3DBorder(pevent.Graphics, base.Control.ClientRectangle, true);
				return;
			}
			Color window = SystemColors.Window;
			Rectangle clientRectangle = base.Control.ClientRectangle;
			clientRectangle.Inflate(0, -1);
			ControlPaint.DrawBorder(pevent.Graphics, clientRectangle, window, 1, ButtonBorderStyle.None, window, 1, ButtonBorderStyle.None, window, 1, ButtonBorderStyle.Solid, window, 1, ButtonBorderStyle.None);
		}

		// Token: 0x06004D70 RID: 19824 RVA: 0x0013D82C File Offset: 0x0013BA2C
		internal override void DrawImageCore(Graphics graphics, Image image, Rectangle imageBounds, Point imageStart, ButtonBaseAdapter.LayoutData layout)
		{
			if (AccessibilityImprovements.Level3 && base.IsFilledWithHighlightColor && (base.Control.MouseIsOver || base.Control.Focused))
			{
				ControlPaint.DrawImageReplaceColor(graphics, image, imageBounds, Color.Black, SystemColors.HighlightText);
				return;
			}
			ControlPaint.DrawImageReplaceColor(graphics, image, imageBounds, Color.Black, base.Control.ForeColor);
		}
	}
}
