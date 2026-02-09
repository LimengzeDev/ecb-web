using System;
using System.Drawing;

namespace System.Windows.Forms.ButtonInternal
{
	// Token: 0x020004CF RID: 1231
	internal class CheckBoxPopupAdapter : CheckBoxBaseAdapter
	{
		// Token: 0x060051DB RID: 20955 RVA: 0x00155537 File Offset: 0x00153737
		internal CheckBoxPopupAdapter(ButtonBase control) : base(control)
		{
		}

		// Token: 0x060051DC RID: 20956 RVA: 0x001557A4 File Offset: 0x001539A4
		internal override void PaintUp(PaintEventArgs e, CheckState state)
		{
			if (base.Control.Appearance == Appearance.Button)
			{
				ButtonPopupAdapter buttonPopupAdapter = new ButtonPopupAdapter(base.Control);
				buttonPopupAdapter.PaintUp(e, base.Control.CheckState);
				return;
			}
			Graphics graphics = e.Graphics;
			ButtonBaseAdapter.ColorData colorData = base.PaintPopupRender(e.Graphics).Calculate();
			ButtonBaseAdapter.LayoutData layoutData = this.PaintPopupLayout(e, false).Layout();
			Region clip = e.Graphics.Clip;
			base.PaintButtonBackground(e, base.Control.ClientRectangle, null);
			base.PaintImage(e, layoutData);
			base.DrawCheckBackground(e, layoutData.checkBounds, colorData.windowText, colorData.options.highContrast ? colorData.buttonFace : colorData.highlight, true, colorData);
			ButtonBaseAdapter.DrawFlatBorder(e.Graphics, layoutData.checkBounds, (colorData.options.highContrast && !base.Control.Enabled && AccessibilityImprovements.Level1) ? colorData.windowFrame : colorData.buttonShadow);
			base.DrawCheckOnly(e, layoutData, colorData, colorData.windowText, colorData.highlight);
			base.AdjustFocusRectangle(layoutData);
			base.PaintField(e, layoutData, colorData, colorData.windowText, true);
		}

		// Token: 0x060051DD RID: 20957 RVA: 0x001558CC File Offset: 0x00153ACC
		internal override void PaintOver(PaintEventArgs e, CheckState state)
		{
			Graphics graphics = e.Graphics;
			if (base.Control.Appearance == Appearance.Button)
			{
				ButtonPopupAdapter buttonPopupAdapter = new ButtonPopupAdapter(base.Control);
				buttonPopupAdapter.PaintOver(e, base.Control.CheckState);
				return;
			}
			ButtonBaseAdapter.ColorData colorData = base.PaintPopupRender(e.Graphics).Calculate();
			ButtonBaseAdapter.LayoutData layoutData = this.PaintPopupLayout(e, true).Layout();
			Region clip = e.Graphics.Clip;
			base.PaintButtonBackground(e, base.Control.ClientRectangle, null);
			base.PaintImage(e, layoutData);
			base.DrawCheckBackground(e, layoutData.checkBounds, colorData.windowText, colorData.options.highContrast ? colorData.buttonFace : colorData.highlight, true, colorData);
			CheckBoxBaseAdapter.DrawPopupBorder(graphics, layoutData.checkBounds, colorData);
			base.DrawCheckOnly(e, layoutData, colorData, colorData.windowText, colorData.highlight);
			if (!AccessibilityImprovements.Level2 || !string.IsNullOrEmpty(base.Control.Text))
			{
				e.Graphics.Clip = clip;
				e.Graphics.ExcludeClip(layoutData.checkArea);
			}
			base.AdjustFocusRectangle(layoutData);
			base.PaintField(e, layoutData, colorData, colorData.windowText, true);
		}

		// Token: 0x060051DE RID: 20958 RVA: 0x001559F8 File Offset: 0x00153BF8
		internal override void PaintDown(PaintEventArgs e, CheckState state)
		{
			if (base.Control.Appearance == Appearance.Button)
			{
				ButtonPopupAdapter buttonPopupAdapter = new ButtonPopupAdapter(base.Control);
				buttonPopupAdapter.PaintDown(e, base.Control.CheckState);
				return;
			}
			Graphics graphics = e.Graphics;
			ButtonBaseAdapter.ColorData colorData = base.PaintPopupRender(e.Graphics).Calculate();
			ButtonBaseAdapter.LayoutData layoutData = this.PaintPopupLayout(e, true).Layout();
			Region clip = e.Graphics.Clip;
			base.PaintButtonBackground(e, base.Control.ClientRectangle, null);
			base.PaintImage(e, layoutData);
			base.DrawCheckBackground(e, layoutData.checkBounds, colorData.windowText, colorData.buttonFace, true, colorData);
			CheckBoxBaseAdapter.DrawPopupBorder(graphics, layoutData.checkBounds, colorData);
			base.DrawCheckOnly(e, layoutData, colorData, colorData.windowText, colorData.buttonFace);
			base.AdjustFocusRectangle(layoutData);
			base.PaintField(e, layoutData, colorData, colorData.windowText, true);
		}

		// Token: 0x060051DF RID: 20959 RVA: 0x00155AD6 File Offset: 0x00153CD6
		protected override ButtonBaseAdapter CreateButtonAdapter()
		{
			return new ButtonPopupAdapter(base.Control);
		}

		// Token: 0x060051E0 RID: 20960 RVA: 0x00155AE4 File Offset: 0x00153CE4
		protected override ButtonBaseAdapter.LayoutOptions Layout(PaintEventArgs e)
		{
			return this.PaintPopupLayout(e, true);
		}

		// Token: 0x060051E1 RID: 20961 RVA: 0x00155AFC File Offset: 0x00153CFC
		internal static ButtonBaseAdapter.LayoutOptions PaintPopupLayout(Graphics g, bool show3D, int checkSize, Rectangle clientRectangle, Padding padding, bool isDefault, Font font, string text, bool enabled, ContentAlignment textAlign, RightToLeft rtl, Control control = null)
		{
			ButtonBaseAdapter.LayoutOptions layoutOptions = ButtonBaseAdapter.CommonLayout(clientRectangle, padding, isDefault, font, text, enabled, textAlign, rtl);
			layoutOptions.shadowedText = false;
			if (show3D)
			{
				layoutOptions.checkSize = (int)((double)checkSize * CheckableControlBaseAdapter.GetDpiScaleRatio(g, control) + 1.0);
			}
			else
			{
				layoutOptions.checkSize = (int)((double)checkSize * CheckableControlBaseAdapter.GetDpiScaleRatio(g, control));
				layoutOptions.checkPaddingSize = 1;
			}
			return layoutOptions;
		}

		// Token: 0x060051E2 RID: 20962 RVA: 0x00155B60 File Offset: 0x00153D60
		private ButtonBaseAdapter.LayoutOptions PaintPopupLayout(PaintEventArgs e, bool show3D)
		{
			ButtonBaseAdapter.LayoutOptions layoutOptions = this.CommonLayout();
			layoutOptions.shadowedText = false;
			if (show3D)
			{
				layoutOptions.checkSize = (int)(11.0 * base.GetDpiScaleRatio(e.Graphics) + 1.0);
			}
			else
			{
				layoutOptions.checkSize = (int)(11.0 * base.GetDpiScaleRatio(e.Graphics));
				layoutOptions.checkPaddingSize = 1;
			}
			return layoutOptions;
		}
	}
}
