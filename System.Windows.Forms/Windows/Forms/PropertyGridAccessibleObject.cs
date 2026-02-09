using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x0200031C RID: 796
	[ComVisible(true)]
	internal class PropertyGridAccessibleObject : Control.ControlAccessibleObject
	{
		// Token: 0x060031B8 RID: 12728 RVA: 0x000E8EDB File Offset: 0x000E70DB
		public PropertyGridAccessibleObject(PropertyGrid owningPropertyGrid) : base(owningPropertyGrid)
		{
			this._owningPropertyGrid = owningPropertyGrid;
		}

		// Token: 0x060031B9 RID: 12729 RVA: 0x000E8EEC File Offset: 0x000E70EC
		internal override UnsafeNativeMethods.IRawElementProviderFragment ElementProviderFromPoint(double x, double y)
		{
			Point point = this._owningPropertyGrid.PointToClient(new Point((int)x, (int)y));
			Control elementFromPoint = this._owningPropertyGrid.GetElementFromPoint(point);
			if (elementFromPoint != null)
			{
				return elementFromPoint.AccessibilityObject;
			}
			return base.ElementProviderFromPoint(x, y);
		}

		// Token: 0x060031BA RID: 12730 RVA: 0x000E8F30 File Offset: 0x000E7130
		internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
		{
			if (direction != UnsafeNativeMethods.NavigateDirection.FirstChild)
			{
				if (direction == UnsafeNativeMethods.NavigateDirection.LastChild)
				{
					int childFragmentCount = this.GetChildFragmentCount();
					if (childFragmentCount > 0)
					{
						return this.GetChildFragment(childFragmentCount - 1);
					}
				}
				return base.FragmentNavigate(direction);
			}
			return this.GetChildFragment(0);
		}

		// Token: 0x060031BB RID: 12731 RVA: 0x000E8F6C File Offset: 0x000E716C
		internal UnsafeNativeMethods.IRawElementProviderFragment ChildFragmentNavigate(AccessibleObject childFragment, UnsafeNativeMethods.NavigateDirection direction)
		{
			switch (direction)
			{
			case UnsafeNativeMethods.NavigateDirection.Parent:
				return this;
			case UnsafeNativeMethods.NavigateDirection.NextSibling:
			{
				int childFragmentCount = this.GetChildFragmentCount();
				int childFragmentIndex = this.GetChildFragmentIndex(childFragment);
				int num = childFragmentIndex + 1;
				if (childFragmentCount > num)
				{
					return this.GetChildFragment(num);
				}
				return null;
			}
			case UnsafeNativeMethods.NavigateDirection.PreviousSibling:
			{
				int childFragmentCount = this.GetChildFragmentCount();
				int childFragmentIndex = this.GetChildFragmentIndex(childFragment);
				if (childFragmentIndex > 0)
				{
					return this.GetChildFragment(childFragmentIndex - 1);
				}
				return null;
			}
			default:
				return null;
			}
		}

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x060031BC RID: 12732 RVA: 0x000E8FD0 File Offset: 0x000E71D0
		internal override UnsafeNativeMethods.IRawElementProviderFragmentRoot FragmentRoot
		{
			get
			{
				ToolStripControlHost toolStripControlHost = base.Owner.ToolStripControlHost;
				ToolStrip toolStrip = (toolStripControlHost != null) ? toolStripControlHost.Owner : null;
				if (toolStrip != null && toolStrip.IsHandleCreated)
				{
					return toolStrip.AccessibilityObject;
				}
				return this;
			}
		}

		// Token: 0x060031BD RID: 12733 RVA: 0x000E9008 File Offset: 0x000E7208
		internal AccessibleObject GetChildFragment(int index)
		{
			if (index < 0)
			{
				return null;
			}
			if (this._owningPropertyGrid.ToolbarVisible)
			{
				if (index == 0)
				{
					return this._owningPropertyGrid.ToolbarAccessibleObject;
				}
				index--;
			}
			if (this._owningPropertyGrid.GridViewVisible)
			{
				if (index == 0)
				{
					return this._owningPropertyGrid.GridViewAccessibleObject;
				}
				index--;
			}
			if (this._owningPropertyGrid.CommandsVisible)
			{
				if (index == 0)
				{
					return this._owningPropertyGrid.HotCommandsAccessibleObject;
				}
				index--;
			}
			if (this._owningPropertyGrid.HelpVisible && index == 0)
			{
				return this._owningPropertyGrid.HelpAccessibleObject;
			}
			return null;
		}

		// Token: 0x060031BE RID: 12734 RVA: 0x000E909C File Offset: 0x000E729C
		internal int GetChildFragmentCount()
		{
			int num = 0;
			if (this._owningPropertyGrid.ToolbarVisible)
			{
				num++;
			}
			if (this._owningPropertyGrid.GridViewVisible)
			{
				num++;
			}
			if (this._owningPropertyGrid.CommandsVisible)
			{
				num++;
			}
			if (this._owningPropertyGrid.HelpVisible)
			{
				num++;
			}
			return num;
		}

		// Token: 0x060031BF RID: 12735 RVA: 0x000E90F0 File Offset: 0x000E72F0
		internal override UnsafeNativeMethods.IRawElementProviderFragment GetFocus()
		{
			return this.GetFocused();
		}

		// Token: 0x060031C0 RID: 12736 RVA: 0x000E90F8 File Offset: 0x000E72F8
		internal int GetChildFragmentIndex(AccessibleObject controlAccessibleObject)
		{
			int childFragmentCount = this.GetChildFragmentCount();
			for (int i = 0; i < childFragmentCount; i++)
			{
				AccessibleObject childFragment = this.GetChildFragment(i);
				if (childFragment == controlAccessibleObject)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060031C1 RID: 12737 RVA: 0x000E9127 File Offset: 0x000E7327
		internal override object GetPropertyValue(int propertyID)
		{
			if (propertyID == 30005)
			{
				return this.Name;
			}
			return base.GetPropertyValue(propertyID);
		}

		// Token: 0x060031C2 RID: 12738 RVA: 0x000E913F File Offset: 0x000E733F
		internal override bool IsPatternSupported(int patternId)
		{
			return patternId == 10018 || base.IsPatternSupported(patternId);
		}

		// Token: 0x04001E20 RID: 7712
		private PropertyGrid _owningPropertyGrid;
	}
}
