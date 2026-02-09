using System;
using System.Drawing;

namespace System.Windows.Forms.ButtonInternal
{
	// Token: 0x020004D4 RID: 1236
	internal class RadioButtonStandardAdapter : RadioButtonBaseAdapter
	{
		// Token: 0x06005204 RID: 20996 RVA: 0x001566EE File Offset: 0x001548EE
		internal RadioButtonStandardAdapter(ButtonBase control) : base(control)
		{
		}

		// Token: 0x06005205 RID: 20997 RVA: 0x00156C4C File Offset: 0x00154E4C
		internal override void PaintUp(PaintEventArgs e, CheckState state)
		{
			if (base.Control.Appearance == Appearance.Button)
			{
				this.ButtonAdapter.PaintUp(e, base.Control.Checked ? CheckState.Checked : CheckState.Unchecked);
				return;
			}
			ButtonBaseAdapter.ColorData colorData = base.PaintRender(e.Graphics).Calculate();
			ButtonBaseAdapter.LayoutData layout = this.Layout(e).Layout();
			base.PaintButtonBackground(e, base.Control.ClientRectangle, null);
			base.PaintImage(e, layout);
			base.DrawCheckBox(e, layout);
			base.AdjustFocusRectangle(layout);
			base.PaintField(e, layout, colorData, colorData.windowText, true);
		}

		// Token: 0x06005206 RID: 20998 RVA: 0x00156CDE File Offset: 0x00154EDE
		internal override void PaintDown(PaintEventArgs e, CheckState state)
		{
			if (base.Control.Appearance == Appearance.Button)
			{
				this.ButtonAdapter.PaintDown(e, base.Control.Checked ? CheckState.Checked : CheckState.Unchecked);
				return;
			}
			this.PaintUp(e, state);
		}

		// Token: 0x06005207 RID: 20999 RVA: 0x00156D14 File Offset: 0x00154F14
		internal override void PaintOver(PaintEventArgs e, CheckState state)
		{
			if (base.Control.Appearance == Appearance.Button)
			{
				this.ButtonAdapter.PaintOver(e, base.Control.Checked ? CheckState.Checked : CheckState.Unchecked);
				return;
			}
			this.PaintUp(e, state);
		}

		// Token: 0x17001415 RID: 5141
		// (get) Token: 0x06005208 RID: 21000 RVA: 0x00155E2C File Offset: 0x0015402C
		private new ButtonStandardAdapter ButtonAdapter
		{
			get
			{
				return (ButtonStandardAdapter)base.ButtonAdapter;
			}
		}

		// Token: 0x06005209 RID: 21001 RVA: 0x00156D4A File Offset: 0x00154F4A
		protected override ButtonBaseAdapter CreateButtonAdapter()
		{
			return new ButtonStandardAdapter(base.Control);
		}

		// Token: 0x0600520A RID: 21002 RVA: 0x00156D58 File Offset: 0x00154F58
		protected override ButtonBaseAdapter.LayoutOptions Layout(PaintEventArgs e)
		{
			ButtonBaseAdapter.LayoutOptions layoutOptions = this.CommonLayout();
			layoutOptions.hintTextUp = false;
			layoutOptions.everettButtonCompat = !Application.RenderWithVisualStyles;
			if (Application.RenderWithVisualStyles)
			{
				ButtonBase control = base.Control;
				using (Graphics graphics = WindowsFormsUtils.CreateMeasurementGraphics())
				{
					layoutOptions.checkSize = RadioButtonRenderer.GetGlyphSize(graphics, RadioButtonRenderer.ConvertFromButtonState(base.GetState(), control.MouseIsOver), control.HandleInternal).Width;
					return layoutOptions;
				}
			}
			layoutOptions.checkSize = (int)((double)layoutOptions.checkSize * base.GetDpiScaleRatio(e.Graphics));
			return layoutOptions;
		}
	}
}
