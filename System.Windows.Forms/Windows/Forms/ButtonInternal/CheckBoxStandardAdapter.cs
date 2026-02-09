using System;
using System.Drawing;

namespace System.Windows.Forms.ButtonInternal
{
	// Token: 0x020004D0 RID: 1232
	internal sealed class CheckBoxStandardAdapter : CheckBoxBaseAdapter
	{
		// Token: 0x060051E3 RID: 20963 RVA: 0x00155537 File Offset: 0x00153737
		internal CheckBoxStandardAdapter(ButtonBase control) : base(control)
		{
		}

		// Token: 0x060051E4 RID: 20964 RVA: 0x00155BCC File Offset: 0x00153DCC
		internal override void PaintUp(PaintEventArgs e, CheckState state)
		{
			if (base.Control.Appearance == Appearance.Button)
			{
				this.ButtonAdapter.PaintUp(e, base.Control.CheckState);
				return;
			}
			ButtonBaseAdapter.ColorData colorData = base.PaintRender(e.Graphics).Calculate();
			ButtonBaseAdapter.LayoutData layoutData = this.Layout(e).Layout();
			base.PaintButtonBackground(e, base.Control.ClientRectangle, null);
			if (!layoutData.options.everettButtonCompat)
			{
				layoutData.textBounds.Offset(-1, -1);
			}
			layoutData.imageBounds.Offset(-1, -1);
			base.AdjustFocusRectangle(layoutData);
			if (!AccessibilityImprovements.Level2 || !string.IsNullOrEmpty(base.Control.Text))
			{
				int num = layoutData.focus.X & 1;
				if (!Application.RenderWithVisualStyles)
				{
					num = 1 - num;
				}
				layoutData.focus.Offset(-(num + 1), -2);
				layoutData.focus.Width = layoutData.textBounds.Width + layoutData.imageBounds.Width - 1;
				layoutData.focus.Intersect(layoutData.textBounds);
				if (layoutData.options.textAlign != (ContentAlignment)273 && layoutData.options.useCompatibleTextRendering && layoutData.options.font.Italic)
				{
					ButtonBaseAdapter.LayoutData layoutData2 = layoutData;
					layoutData2.focus.Width = layoutData2.focus.Width + 2;
				}
			}
			base.PaintImage(e, layoutData);
			base.DrawCheckBox(e, layoutData);
			base.PaintField(e, layoutData, colorData, colorData.windowText, true);
		}

		// Token: 0x060051E5 RID: 20965 RVA: 0x00155D3E File Offset: 0x00153F3E
		internal override void PaintDown(PaintEventArgs e, CheckState state)
		{
			if (base.Control.Appearance == Appearance.Button)
			{
				this.ButtonAdapter.PaintDown(e, base.Control.CheckState);
				return;
			}
			this.PaintUp(e, state);
		}

		// Token: 0x060051E6 RID: 20966 RVA: 0x00155D6E File Offset: 0x00153F6E
		internal override void PaintOver(PaintEventArgs e, CheckState state)
		{
			if (base.Control.Appearance == Appearance.Button)
			{
				this.ButtonAdapter.PaintOver(e, base.Control.CheckState);
				return;
			}
			this.PaintUp(e, state);
		}

		// Token: 0x060051E7 RID: 20967 RVA: 0x00155DA0 File Offset: 0x00153FA0
		internal override Size GetPreferredSizeCore(Size proposedSize)
		{
			if (base.Control.Appearance == Appearance.Button)
			{
				ButtonStandardAdapter buttonStandardAdapter = new ButtonStandardAdapter(base.Control);
				return buttonStandardAdapter.GetPreferredSizeCore(proposedSize);
			}
			Size preferredSizeCore;
			using (Graphics graphics = WindowsFormsUtils.CreateMeasurementGraphics())
			{
				using (PaintEventArgs paintEventArgs = new PaintEventArgs(graphics, default(Rectangle)))
				{
					ButtonBaseAdapter.LayoutOptions layoutOptions = this.Layout(paintEventArgs);
					preferredSizeCore = layoutOptions.GetPreferredSizeCore(proposedSize);
				}
			}
			return preferredSizeCore;
		}

		// Token: 0x17001413 RID: 5139
		// (get) Token: 0x060051E8 RID: 20968 RVA: 0x00155E2C File Offset: 0x0015402C
		private new ButtonStandardAdapter ButtonAdapter
		{
			get
			{
				return (ButtonStandardAdapter)base.ButtonAdapter;
			}
		}

		// Token: 0x060051E9 RID: 20969 RVA: 0x00155E39 File Offset: 0x00154039
		protected override ButtonBaseAdapter CreateButtonAdapter()
		{
			return new ButtonStandardAdapter(base.Control);
		}

		// Token: 0x060051EA RID: 20970 RVA: 0x00155E48 File Offset: 0x00154048
		protected override ButtonBaseAdapter.LayoutOptions Layout(PaintEventArgs e)
		{
			ButtonBaseAdapter.LayoutOptions layoutOptions = this.CommonLayout();
			layoutOptions.checkPaddingSize = 1;
			layoutOptions.everettButtonCompat = !Application.RenderWithVisualStyles;
			if (Application.RenderWithVisualStyles)
			{
				using (Graphics graphics = WindowsFormsUtils.CreateMeasurementGraphics())
				{
					layoutOptions.checkSize = CheckBoxRenderer.GetGlyphSize(graphics, CheckBoxRenderer.ConvertFromButtonState(base.GetState(), true, base.Control.MouseIsOver), base.Control.HandleInternal).Width;
					return layoutOptions;
				}
			}
			if (DpiHelper.EnableDpiChangedMessageHandling)
			{
				layoutOptions.checkSize = base.Control.LogicalToDeviceUnits(layoutOptions.checkSize);
			}
			else
			{
				layoutOptions.checkSize = (int)((double)layoutOptions.checkSize * base.GetDpiScaleRatio(e.Graphics));
			}
			return layoutOptions;
		}
	}
}
