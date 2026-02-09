using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms.PropertyGridInternal
{
	// Token: 0x02000480 RID: 1152
	[ComVisible(true)]
	internal class DropDownButtonAccessibleObject : Control.ControlAccessibleObject
	{
		// Token: 0x06004D71 RID: 19825 RVA: 0x0013D88D File Offset: 0x0013BA8D
		public DropDownButtonAccessibleObject(DropDownButton owningDropDownButton) : base(owningDropDownButton)
		{
			this._owningDropDownButton = owningDropDownButton;
			this._owningPropertyGrid = (owningDropDownButton.Parent as PropertyGridView);
			base.UseStdAccessibleObjects(owningDropDownButton.Handle);
		}

		// Token: 0x06004D72 RID: 19826 RVA: 0x0013D8BA File Offset: 0x0013BABA
		public override void DoDefaultAction()
		{
			this._owningDropDownButton.PerformButtonClick();
		}

		// Token: 0x06004D73 RID: 19827 RVA: 0x0013D8C8 File Offset: 0x0013BAC8
		internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
		{
			if (direction == UnsafeNativeMethods.NavigateDirection.Parent && this._owningPropertyGrid.SelectedGridEntry != null && this._owningDropDownButton.Visible)
			{
				GridEntry selectedGridEntry = this._owningPropertyGrid.SelectedGridEntry;
				if (selectedGridEntry == null)
				{
					return null;
				}
				return selectedGridEntry.AccessibilityObject;
			}
			else
			{
				if (direction == UnsafeNativeMethods.NavigateDirection.PreviousSibling)
				{
					return this._owningPropertyGrid.EditAccessibleObject;
				}
				return base.FragmentNavigate(direction);
			}
		}

		// Token: 0x1700131E RID: 4894
		// (get) Token: 0x06004D74 RID: 19828 RVA: 0x0013D920 File Offset: 0x0013BB20
		internal override UnsafeNativeMethods.IRawElementProviderFragmentRoot FragmentRoot
		{
			get
			{
				return this._owningPropertyGrid.AccessibilityObject;
			}
		}

		// Token: 0x06004D75 RID: 19829 RVA: 0x0013D930 File Offset: 0x0013BB30
		internal override object GetPropertyValue(int propertyID)
		{
			if (propertyID <= 30005)
			{
				if (propertyID == 30003)
				{
					return 50000;
				}
				if (propertyID == 30005)
				{
					return this.Name;
				}
			}
			else
			{
				if (propertyID == 30090)
				{
					return true;
				}
				if (propertyID == 30095)
				{
					return this.Role;
				}
			}
			return base.GetPropertyValue(propertyID);
		}

		// Token: 0x06004D76 RID: 19830 RVA: 0x000E913F File Offset: 0x000E733F
		internal override bool IsPatternSupported(int patternId)
		{
			return patternId == 10018 || base.IsPatternSupported(patternId);
		}

		// Token: 0x1700131F RID: 4895
		// (get) Token: 0x06004D77 RID: 19831 RVA: 0x0013D995 File Offset: 0x0013BB95
		public override AccessibleRole Role
		{
			get
			{
				return AccessibleRole.PushButton;
			}
		}

		// Token: 0x06004D78 RID: 19832 RVA: 0x0013D999 File Offset: 0x0013BB99
		internal override void SetFocus()
		{
			base.RaiseAutomationEvent(20005);
			base.SetFocus();
		}

		// Token: 0x040032FA RID: 13050
		private DropDownButton _owningDropDownButton;

		// Token: 0x040032FB RID: 13051
		private PropertyGridView _owningPropertyGrid;
	}
}
