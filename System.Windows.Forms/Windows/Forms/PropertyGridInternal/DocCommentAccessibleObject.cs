using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms.PropertyGridInternal
{
	// Token: 0x0200047D RID: 1149
	[ComVisible(true)]
	internal class DocCommentAccessibleObject : Control.ControlAccessibleObject
	{
		// Token: 0x06004D5D RID: 19805 RVA: 0x0013D488 File Offset: 0x0013B688
		public DocCommentAccessibleObject(DocComment owningDocComment, PropertyGrid parentPropertyGrid) : base(owningDocComment)
		{
			this._parentPropertyGrid = parentPropertyGrid;
		}

		// Token: 0x06004D5E RID: 19806 RVA: 0x0013D498 File Offset: 0x0013B698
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

		// Token: 0x06004D5F RID: 19807 RVA: 0x0013D4CE File Offset: 0x0013B6CE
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

		// Token: 0x040032F7 RID: 13047
		private PropertyGrid _parentPropertyGrid;
	}
}
