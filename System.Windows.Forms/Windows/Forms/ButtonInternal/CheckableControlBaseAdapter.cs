using System;
using System.Drawing;

namespace System.Windows.Forms.ButtonInternal
{
	// Token: 0x020004CC RID: 1228
	internal abstract class CheckableControlBaseAdapter : ButtonBaseAdapter
	{
		// Token: 0x060051BD RID: 20925 RVA: 0x00153650 File Offset: 0x00151850
		internal CheckableControlBaseAdapter(ButtonBase control) : base(control)
		{
		}

		// Token: 0x1700140F RID: 5135
		// (get) Token: 0x060051BE RID: 20926 RVA: 0x00154AD1 File Offset: 0x00152CD1
		protected ButtonBaseAdapter ButtonAdapter
		{
			get
			{
				if (this.buttonAdapter == null)
				{
					this.buttonAdapter = this.CreateButtonAdapter();
				}
				return this.buttonAdapter;
			}
		}

		// Token: 0x060051BF RID: 20927 RVA: 0x00154AF0 File Offset: 0x00152CF0
		internal override Size GetPreferredSizeCore(Size proposedSize)
		{
			if (this.Appearance == Appearance.Button)
			{
				return this.ButtonAdapter.GetPreferredSizeCore(proposedSize);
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

		// Token: 0x060051C0 RID: 20928
		protected abstract ButtonBaseAdapter CreateButtonAdapter();

		// Token: 0x17001410 RID: 5136
		// (get) Token: 0x060051C1 RID: 20929 RVA: 0x00154B70 File Offset: 0x00152D70
		private Appearance Appearance
		{
			get
			{
				CheckBox checkBox = base.Control as CheckBox;
				if (checkBox != null)
				{
					return checkBox.Appearance;
				}
				RadioButton radioButton = base.Control as RadioButton;
				if (radioButton != null)
				{
					return radioButton.Appearance;
				}
				return Appearance.Normal;
			}
		}

		// Token: 0x060051C2 RID: 20930 RVA: 0x00154BAC File Offset: 0x00152DAC
		internal override ButtonBaseAdapter.LayoutOptions CommonLayout()
		{
			ButtonBaseAdapter.LayoutOptions layoutOptions = base.CommonLayout();
			layoutOptions.growBorderBy1PxWhenDefault = false;
			layoutOptions.borderSize = 0;
			layoutOptions.paddingSize = 0;
			layoutOptions.maxFocus = false;
			layoutOptions.focusOddEvenFixup = true;
			layoutOptions.checkSize = 13;
			return layoutOptions;
		}

		// Token: 0x060051C3 RID: 20931 RVA: 0x00154BEC File Offset: 0x00152DEC
		internal double GetDpiScaleRatio(Graphics g)
		{
			return CheckableControlBaseAdapter.GetDpiScaleRatio(g, base.Control);
		}

		// Token: 0x060051C4 RID: 20932 RVA: 0x00154BFA File Offset: 0x00152DFA
		internal static double GetDpiScaleRatio(Graphics g, Control control)
		{
			if (DpiHelper.EnableDpiChangedMessageHandling && control != null && control.IsHandleCreated)
			{
				return (double)control.deviceDpi / 96.0;
			}
			if (g == null)
			{
				return 1.0;
			}
			return (double)(g.DpiX / 96f);
		}

		// Token: 0x04003479 RID: 13433
		private const int standardCheckSize = 13;

		// Token: 0x0400347A RID: 13434
		private ButtonBaseAdapter buttonAdapter;
	}
}
