using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x0200031E RID: 798
	[ComVisible(true)]
	internal class PropertyGridToolStripAccessibleObject : ToolStrip.ToolStripAccessibleObject
	{
		// Token: 0x060031C6 RID: 12742 RVA: 0x000E916F File Offset: 0x000E736F
		public PropertyGridToolStripAccessibleObject(PropertyGridToolStrip owningPropertyGridToolStrip, PropertyGrid parentPropertyGrid) : base(owningPropertyGridToolStrip)
		{
			this._parentPropertyGrid = parentPropertyGrid;
		}

		// Token: 0x060031C7 RID: 12743 RVA: 0x000E9180 File Offset: 0x000E7380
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

		// Token: 0x060031C8 RID: 12744 RVA: 0x000E91B6 File Offset: 0x000E73B6
		internal override object GetPropertyValue(int propertyID)
		{
			if (propertyID == 30003)
			{
				return 50021;
			}
			if (propertyID == 30005)
			{
				return this.Name;
			}
			return base.GetPropertyValue(propertyID);
		}

		// Token: 0x04001E22 RID: 7714
		private PropertyGrid _parentPropertyGrid;
	}
}
