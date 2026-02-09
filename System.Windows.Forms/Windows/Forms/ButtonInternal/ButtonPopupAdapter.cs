using System;
using System.Drawing;

namespace System.Windows.Forms.ButtonInternal
{
	// Token: 0x020004CA RID: 1226
	internal class ButtonPopupAdapter : ButtonBaseAdapter
	{
		// Token: 0x060051AB RID: 20907 RVA: 0x00153650 File Offset: 0x00151850
		internal ButtonPopupAdapter(ButtonBase control) : base(control)
		{
		}

		// Token: 0x060051AC RID: 20908 RVA: 0x00153FF0 File Offset: 0x001521F0
		internal override void PaintUp(PaintEventArgs e, CheckState state)
		{
			ButtonBaseAdapter.ColorData colorData = base.PaintPopupRender(e.Graphics).Calculate();
			ButtonBaseAdapter.LayoutData layout = this.PaintPopupLayout(e, state == CheckState.Unchecked, 1).Layout();
			Graphics graphics = e.Graphics;
			Rectangle clientRectangle = base.Control.ClientRectangle;
			if (state == CheckState.Indeterminate)
			{
				Brush brush = ButtonBaseAdapter.CreateDitherBrush(colorData.highlight, colorData.buttonFace);
				try
				{
					base.PaintButtonBackground(e, clientRectangle, brush);
					goto IL_93;
				}
				finally
				{
					brush.Dispose();
					brush = null;
				}
			}
			base.Control.PaintBackground(e, clientRectangle, base.IsHighContrastHighlighted2() ? SystemColors.Highlight : base.Control.BackColor, clientRectangle.Location);
			IL_93:
			if (base.Control.IsDefault)
			{
				clientRectangle.Inflate(-1, -1);
			}
			base.PaintImage(e, layout);
			base.PaintField(e, layout, colorData, (state != CheckState.Indeterminate && base.IsHighContrastHighlighted2()) ? SystemColors.HighlightText : colorData.windowText, true);
			ButtonBaseAdapter.DrawDefaultBorder(graphics, clientRectangle, colorData.options.highContrast ? colorData.windowText : colorData.buttonShadow, base.Control.IsDefault);
			if (state == CheckState.Unchecked)
			{
				ButtonBaseAdapter.DrawFlatBorder(graphics, clientRectangle, colorData.options.highContrast ? colorData.windowText : colorData.buttonShadow);
				return;
			}
			ButtonBaseAdapter.Draw3DLiteBorder(graphics, clientRectangle, colorData, false);
		}

		// Token: 0x060051AD RID: 20909 RVA: 0x00154140 File Offset: 0x00152340
		internal override void PaintOver(PaintEventArgs e, CheckState state)
		{
			ButtonBaseAdapter.ColorData colorData = base.PaintPopupRender(e.Graphics).Calculate();
			ButtonBaseAdapter.LayoutData layout = this.PaintPopupLayout(e, state == CheckState.Unchecked, SystemInformation.HighContrast ? 2 : 1).Layout();
			Graphics graphics = e.Graphics;
			Rectangle clientRectangle = base.Control.ClientRectangle;
			if (state == CheckState.Indeterminate)
			{
				Brush brush = ButtonBaseAdapter.CreateDitherBrush(colorData.highlight, colorData.buttonFace);
				try
				{
					base.PaintButtonBackground(e, clientRectangle, brush);
					goto IL_9D;
				}
				finally
				{
					brush.Dispose();
					brush = null;
				}
			}
			base.Control.PaintBackground(e, clientRectangle, base.IsHighContrastHighlighted2() ? SystemColors.Highlight : base.Control.BackColor, clientRectangle.Location);
			IL_9D:
			if (base.Control.IsDefault)
			{
				clientRectangle.Inflate(-1, -1);
			}
			base.PaintImage(e, layout);
			base.PaintField(e, layout, colorData, base.IsHighContrastHighlighted2() ? SystemColors.HighlightText : colorData.windowText, true);
			ButtonBaseAdapter.DrawDefaultBorder(graphics, clientRectangle, colorData.options.highContrast ? colorData.windowText : colorData.buttonShadow, base.Control.IsDefault);
			if (SystemInformation.HighContrast)
			{
				using (Pen pen = new Pen(colorData.windowFrame))
				{
					using (Pen pen2 = new Pen(colorData.highlight))
					{
						using (Pen pen3 = new Pen(colorData.buttonShadow))
						{
							graphics.DrawLine(pen, clientRectangle.Left + 1, clientRectangle.Top + 1, clientRectangle.Right - 2, clientRectangle.Top + 1);
							graphics.DrawLine(pen, clientRectangle.Left + 1, clientRectangle.Top + 1, clientRectangle.Left + 1, clientRectangle.Bottom - 2);
							graphics.DrawLine(pen, clientRectangle.Left, clientRectangle.Bottom - 1, clientRectangle.Right, clientRectangle.Bottom - 1);
							graphics.DrawLine(pen, clientRectangle.Right - 1, clientRectangle.Top, clientRectangle.Right - 1, clientRectangle.Bottom);
							graphics.DrawLine(pen2, clientRectangle.Left, clientRectangle.Top, clientRectangle.Right, clientRectangle.Top);
							graphics.DrawLine(pen2, clientRectangle.Left, clientRectangle.Top, clientRectangle.Left, clientRectangle.Bottom);
							graphics.DrawLine(pen3, clientRectangle.Left + 1, clientRectangle.Bottom - 2, clientRectangle.Right - 2, clientRectangle.Bottom - 2);
							graphics.DrawLine(pen3, clientRectangle.Right - 2, clientRectangle.Top + 1, clientRectangle.Right - 2, clientRectangle.Bottom - 2);
						}
					}
				}
				clientRectangle.Inflate(-2, -2);
				return;
			}
			ButtonBaseAdapter.Draw3DLiteBorder(graphics, clientRectangle, colorData, true);
		}

		// Token: 0x060051AE RID: 20910 RVA: 0x0015446C File Offset: 0x0015266C
		internal override void PaintDown(PaintEventArgs e, CheckState state)
		{
			ButtonBaseAdapter.ColorData colorData = base.PaintPopupRender(e.Graphics).Calculate();
			ButtonBaseAdapter.LayoutData layout = this.PaintPopupLayout(e, false, SystemInformation.HighContrast ? 2 : 1).Layout();
			Graphics graphics = e.Graphics;
			Rectangle clientRectangle = base.Control.ClientRectangle;
			base.PaintButtonBackground(e, clientRectangle, null);
			if (base.Control.IsDefault)
			{
				clientRectangle.Inflate(-1, -1);
			}
			clientRectangle.Inflate(-1, -1);
			base.PaintImage(e, layout);
			base.PaintField(e, layout, colorData, colorData.windowText, true);
			clientRectangle.Inflate(1, 1);
			ButtonBaseAdapter.DrawDefaultBorder(graphics, clientRectangle, colorData.options.highContrast ? colorData.windowText : colorData.windowFrame, base.Control.IsDefault);
			ControlPaint.DrawBorder(graphics, clientRectangle, colorData.options.highContrast ? colorData.windowText : colorData.buttonShadow, ButtonBorderStyle.Solid);
		}

		// Token: 0x060051AF RID: 20911 RVA: 0x00154550 File Offset: 0x00152750
		protected override ButtonBaseAdapter.LayoutOptions Layout(PaintEventArgs e)
		{
			return this.PaintPopupLayout(e, false, 0);
		}

		// Token: 0x060051B0 RID: 20912 RVA: 0x00154568 File Offset: 0x00152768
		internal static ButtonBaseAdapter.LayoutOptions PaintPopupLayout(Graphics g, bool up, int paintedBorder, Rectangle clientRectangle, Padding padding, bool isDefault, Font font, string text, bool enabled, ContentAlignment textAlign, RightToLeft rtl)
		{
			ButtonBaseAdapter.LayoutOptions layoutOptions = ButtonBaseAdapter.CommonLayout(clientRectangle, padding, isDefault, font, text, enabled, textAlign, rtl);
			layoutOptions.borderSize = paintedBorder;
			layoutOptions.paddingSize = 2 - paintedBorder;
			layoutOptions.hintTextUp = false;
			layoutOptions.textOffset = !up;
			layoutOptions.shadowedText = SystemInformation.HighContrast;
			return layoutOptions;
		}

		// Token: 0x060051B1 RID: 20913 RVA: 0x001545B8 File Offset: 0x001527B8
		private ButtonBaseAdapter.LayoutOptions PaintPopupLayout(PaintEventArgs e, bool up, int paintedBorder)
		{
			ButtonBaseAdapter.LayoutOptions layoutOptions = this.CommonLayout();
			layoutOptions.borderSize = paintedBorder;
			layoutOptions.paddingSize = 2 - paintedBorder;
			layoutOptions.hintTextUp = false;
			layoutOptions.textOffset = !up;
			layoutOptions.shadowedText = SystemInformation.HighContrast;
			return layoutOptions;
		}
	}
}
