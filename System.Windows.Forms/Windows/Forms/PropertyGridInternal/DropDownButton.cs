using System;
using System.Drawing;
using System.Windows.Forms.ButtonInternal;
using System.Windows.Forms.VisualStyles;

namespace System.Windows.Forms.PropertyGridInternal
{
	// Token: 0x0200047E RID: 1150
	internal sealed class DropDownButton : Button
	{
		// Token: 0x06004D60 RID: 19808 RVA: 0x0013D4F9 File Offset: 0x0013B6F9
		public DropDownButton()
		{
			base.SetStyle(ControlStyles.Selectable, true);
			this.SetAccessibleName();
		}

		// Token: 0x1700131B RID: 4891
		// (get) Token: 0x06004D61 RID: 19809 RVA: 0x0013D513 File Offset: 0x0013B713
		// (set) Token: 0x06004D62 RID: 19810 RVA: 0x0013D51B File Offset: 0x0013B71B
		public bool IgnoreMouse
		{
			get
			{
				return this.ignoreMouse;
			}
			set
			{
				this.ignoreMouse = value;
			}
		}

		// Token: 0x1700131C RID: 4892
		// (get) Token: 0x06004D63 RID: 19811 RVA: 0x000A035F File Offset: 0x0009E55F
		internal override bool SupportsUiaProviders
		{
			get
			{
				return AccessibilityImprovements.Level3;
			}
		}

		// Token: 0x1700131D RID: 4893
		// (set) Token: 0x06004D64 RID: 19812 RVA: 0x0013D524 File Offset: 0x0013B724
		public bool UseComboBoxTheme
		{
			set
			{
				if (this.useComboBoxTheme != value)
				{
					this.useComboBoxTheme = value;
					if (AccessibilityImprovements.Level1)
					{
						this.SetAccessibleName();
					}
					base.Invalidate();
				}
			}
		}

		// Token: 0x06004D65 RID: 19813 RVA: 0x0013D549 File Offset: 0x0013B749
		protected override void OnClick(EventArgs e)
		{
			if (!this.IgnoreMouse)
			{
				base.OnClick(e);
			}
		}

		// Token: 0x06004D66 RID: 19814 RVA: 0x0013D55A File Offset: 0x0013B75A
		protected override void OnMouseUp(MouseEventArgs e)
		{
			if (!this.IgnoreMouse)
			{
				base.OnMouseUp(e);
			}
		}

		// Token: 0x06004D67 RID: 19815 RVA: 0x0013D56B File Offset: 0x0013B76B
		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (!this.IgnoreMouse)
			{
				base.OnMouseDown(e);
			}
		}

		// Token: 0x06004D68 RID: 19816 RVA: 0x0013D57C File Offset: 0x0013B77C
		protected override void OnPaint(PaintEventArgs pevent)
		{
			base.OnPaint(pevent);
			if (Application.RenderWithVisualStyles & this.useComboBoxTheme)
			{
				ComboBoxState comboBoxState = ComboBoxState.Normal;
				if (base.MouseIsDown)
				{
					comboBoxState = ComboBoxState.Pressed;
				}
				else if (base.MouseIsOver)
				{
					comboBoxState = ComboBoxState.Hot;
				}
				Rectangle rectangle = new Rectangle(0, 0, base.Width, base.Height);
				if (comboBoxState == ComboBoxState.Normal)
				{
					pevent.Graphics.FillRectangle(SystemBrushes.Window, rectangle);
				}
				if (!DpiHelper.EnableDpiChangedHighDpiImprovements)
				{
					ComboBoxRenderer.DrawDropDownButton(pevent.Graphics, rectangle, comboBoxState);
				}
				else
				{
					ComboBoxRenderer.DrawDropDownButtonForHandle(pevent.Graphics, rectangle, comboBoxState, base.HandleInternal);
				}
				if (AccessibilityImprovements.Level1 && this.Focused)
				{
					rectangle.Inflate(-1, -1);
					ControlPaint.DrawFocusRectangle(pevent.Graphics, rectangle, this.ForeColor, this.BackColor);
				}
			}
		}

		// Token: 0x06004D69 RID: 19817 RVA: 0x0013D63C File Offset: 0x0013B83C
		internal void PerformButtonClick()
		{
			if (base.Visible && base.Enabled)
			{
				this.OnClick(EventArgs.Empty);
			}
		}

		// Token: 0x06004D6A RID: 19818 RVA: 0x0013D659 File Offset: 0x0013B859
		private void SetAccessibleName()
		{
			if (AccessibilityImprovements.Level1 && this.useComboBoxTheme)
			{
				base.AccessibleName = SR.GetString("PropertyGridDropDownButtonComboBoxAccessibleName");
				return;
			}
			base.AccessibleName = SR.GetString("PropertyGridDropDownButtonAccessibleName");
		}

		// Token: 0x06004D6B RID: 19819 RVA: 0x0013D68B File Offset: 0x0013B88B
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			if (AccessibilityImprovements.Level3)
			{
				return new DropDownButtonAccessibleObject(this);
			}
			return base.CreateAccessibilityInstance();
		}

		// Token: 0x06004D6C RID: 19820 RVA: 0x0013D6A1 File Offset: 0x0013B8A1
		internal override ButtonBaseAdapter CreateStandardAdapter()
		{
			return new DropDownButtonAdapter(this);
		}

		// Token: 0x040032F8 RID: 13048
		private bool useComboBoxTheme;

		// Token: 0x040032F9 RID: 13049
		private bool ignoreMouse;
	}
}
