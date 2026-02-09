using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms.PropertyGridInternal
{
	// Token: 0x0200048B RID: 1163
	[ComVisible(true)]
	internal class HotCommandsAccessibleObject : Control.ControlAccessibleObject
	{
		// Token: 0x06004E63 RID: 20067 RVA: 0x00141B8A File Offset: 0x0013FD8A
		public HotCommandsAccessibleObject(HotCommands owningHotCommands, PropertyGrid parentPropertyGrid) : base(owningHotCommands)
		{
			this._parentPropertyGrid = parentPropertyGrid;
		}

		// Token: 0x06004E64 RID: 20068 RVA: 0x00141B9C File Offset: 0x0013FD9C
		internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
		{
			PropertyGridAccessibleObject propertyGridAccessibleObject = this._parentPropertyGrid.AccessibilityObject as PropertyGridAccessibleObject;
			if (propertyGridAccessibleObject != null)
			{
				UnsafeNativeMethods.IRawElementProviderFragment rawElementProviderFragment = propertyGridAccessibleObject.ChildFragmentNavigate(this, direction);
				if (rawElementProviderFragment != null)
				{
					return rawElementProviderFragment;
				}
			}
			return base.FragmentNavigate(direction);
		}

		// Token: 0x06004E65 RID: 20069 RVA: 0x0013D4CE File Offset: 0x0013B6CE
		internal override object GetPropertyValue(int propertyID)
		{
			if (propertyID == 30003)
			{
				return 50033;
			}
			if (propertyID == 30005)
			{
				return this.Name;
			}
			return base.GetPropertyValue(propertyID);
		}

		// Token: 0x04003351 RID: 13137
		private PropertyGrid _parentPropertyGrid;
	}
}
