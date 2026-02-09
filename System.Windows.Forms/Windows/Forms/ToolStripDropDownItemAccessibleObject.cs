using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x020003B1 RID: 945
	[ComVisible(true)]
	public class ToolStripDropDownItemAccessibleObject : ToolStripItem.ToolStripItemAccessibleObject
	{
		// Token: 0x06003E44 RID: 15940 RVA: 0x0010F1B8 File Offset: 0x0010D3B8
		public ToolStripDropDownItemAccessibleObject(ToolStripDropDownItem item) : base(item)
		{
			this.owner = item;
		}

		// Token: 0x17000F88 RID: 3976
		// (get) Token: 0x06003E45 RID: 15941 RVA: 0x0010F1C8 File Offset: 0x0010D3C8
		public override AccessibleRole Role
		{
			get
			{
				AccessibleRole accessibleRole = base.Owner.AccessibleRole;
				if (accessibleRole != AccessibleRole.Default)
				{
					return accessibleRole;
				}
				return AccessibleRole.MenuItem;
			}
		}

		// Token: 0x06003E46 RID: 15942 RVA: 0x0010F1EC File Offset: 0x0010D3EC
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public override void DoDefaultAction()
		{
			ToolStripDropDownItem toolStripDropDownItem = base.Owner as ToolStripDropDownItem;
			if (toolStripDropDownItem != null && toolStripDropDownItem.HasDropDownItems)
			{
				toolStripDropDownItem.ShowDropDown();
				return;
			}
			base.DoDefaultAction();
		}

		// Token: 0x06003E47 RID: 15943 RVA: 0x0010F220 File Offset: 0x0010D420
		internal override bool IsIAccessibleExSupported()
		{
			return (!AccessibilityImprovements.Level3 || this.owner.Parent == null || (!this.owner.Parent.IsInDesignMode && !this.owner.Parent.IsTopInDesignMode)) && ((this.owner != null && AccessibilityImprovements.Level1) || base.IsIAccessibleExSupported());
		}

		// Token: 0x06003E48 RID: 15944 RVA: 0x0010F27E File Offset: 0x0010D47E
		internal override bool IsPatternSupported(int patternId)
		{
			return (patternId == 10005 && this.owner.HasDropDownItems) || base.IsPatternSupported(patternId);
		}

		// Token: 0x06003E49 RID: 15945 RVA: 0x0010F2A0 File Offset: 0x0010D4A0
		internal override object GetPropertyValue(int propertyID)
		{
			if (AccessibilityImprovements.Level3 && propertyID == 30022 && this.owner != null && this.owner.Owner is ToolStripDropDown)
			{
				return !((ToolStripDropDown)this.owner.Owner).Visible;
			}
			return base.GetPropertyValue(propertyID);
		}

		// Token: 0x06003E4A RID: 15946 RVA: 0x0000E247 File Offset: 0x0000C447
		internal override void Expand()
		{
			this.DoDefaultAction();
		}

		// Token: 0x06003E4B RID: 15947 RVA: 0x0010F2FB File Offset: 0x0010D4FB
		internal override void Collapse()
		{
			if (this.owner != null && this.owner.DropDown != null && this.owner.DropDown.Visible)
			{
				this.owner.DropDown.Close();
			}
		}

		// Token: 0x17000F89 RID: 3977
		// (get) Token: 0x06003E4C RID: 15948 RVA: 0x0010F334 File Offset: 0x0010D534
		internal override UnsafeNativeMethods.ExpandCollapseState ExpandCollapseState
		{
			get
			{
				if (!this.owner.DropDown.Visible)
				{
					return UnsafeNativeMethods.ExpandCollapseState.Collapsed;
				}
				return UnsafeNativeMethods.ExpandCollapseState.Expanded;
			}
		}

		// Token: 0x06003E4D RID: 15949 RVA: 0x0010F34B File Offset: 0x0010D54B
		public override AccessibleObject GetChild(int index)
		{
			if (this.owner == null || !this.owner.HasDropDownItems)
			{
				return null;
			}
			return this.owner.DropDown.AccessibilityObject.GetChild(index);
		}

		// Token: 0x06003E4E RID: 15950 RVA: 0x0010F37C File Offset: 0x0010D57C
		public override int GetChildCount()
		{
			if (this.owner == null || !this.owner.HasDropDownItems)
			{
				return -1;
			}
			if (AccessibilityImprovements.Level3 && this.ExpandCollapseState == UnsafeNativeMethods.ExpandCollapseState.Collapsed)
			{
				return 0;
			}
			if (this.owner.DropDown.LayoutRequired)
			{
				LayoutTransaction.DoLayout(this.owner.DropDown, this.owner.DropDown, PropertyNames.Items);
			}
			return this.owner.DropDown.AccessibilityObject.GetChildCount();
		}

		// Token: 0x06003E4F RID: 15951 RVA: 0x0010F3F8 File Offset: 0x0010D5F8
		internal int GetChildFragmentIndex(ToolStripItem.ToolStripItemAccessibleObject child)
		{
			if (this.owner == null || this.owner.DropDownItems == null)
			{
				return -1;
			}
			for (int i = 0; i < this.owner.DropDownItems.Count; i++)
			{
				if (this.owner.DropDownItems[i].Available && child.Owner == this.owner.DropDownItems[i])
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06003E50 RID: 15952 RVA: 0x0010F46C File Offset: 0x0010D66C
		internal int GetChildFragmentCount()
		{
			if (this.owner == null || this.owner.DropDownItems == null)
			{
				return -1;
			}
			int num = 0;
			for (int i = 0; i < this.owner.DropDownItems.Count; i++)
			{
				if (this.owner.DropDownItems[i].Available)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06003E51 RID: 15953 RVA: 0x0010F4CC File Offset: 0x0010D6CC
		internal AccessibleObject GetChildFragment(int index, UnsafeNativeMethods.NavigateDirection direction = UnsafeNativeMethods.NavigateDirection.NextSibling)
		{
			ToolStrip.ToolStripAccessibleObject toolStripAccessibleObject = this.owner.DropDown.AccessibilityObject as ToolStrip.ToolStripAccessibleObject;
			if (toolStripAccessibleObject != null)
			{
				return toolStripAccessibleObject.GetChildFragment(index, false, direction);
			}
			return null;
		}

		// Token: 0x06003E52 RID: 15954 RVA: 0x0010F500 File Offset: 0x0010D700
		internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
		{
			if (this.owner == null || this.owner.DropDown == null)
			{
				return null;
			}
			switch (direction)
			{
			case UnsafeNativeMethods.NavigateDirection.NextSibling:
			case UnsafeNativeMethods.NavigateDirection.PreviousSibling:
			{
				ToolStripDropDown toolStripDropDown = this.owner.Owner as ToolStripDropDown;
				if (toolStripDropDown != null)
				{
					int num = toolStripDropDown.Items.IndexOf(this.owner);
					if (num == -1)
					{
						return null;
					}
					num += ((direction == UnsafeNativeMethods.NavigateDirection.NextSibling) ? 1 : -1);
					if (num < 0 || num >= toolStripDropDown.Items.Count)
					{
						return null;
					}
					ToolStripItem toolStripItem = toolStripDropDown.Items[num];
					ToolStripControlHost toolStripControlHost = toolStripItem as ToolStripControlHost;
					if (toolStripControlHost != null)
					{
						return toolStripControlHost.ControlAccessibilityObject;
					}
					return toolStripItem.AccessibilityObject;
				}
				break;
			}
			case UnsafeNativeMethods.NavigateDirection.FirstChild:
			{
				int childCount = this.GetChildCount();
				if (childCount > 0)
				{
					return this.GetChildFragment(0, direction);
				}
				return null;
			}
			case UnsafeNativeMethods.NavigateDirection.LastChild:
			{
				int childCount = this.GetChildCount();
				if (childCount > 0)
				{
					return this.GetChildFragment(childCount - 1, direction);
				}
				return null;
			}
			}
			return base.FragmentNavigate(direction);
		}

		// Token: 0x040023EC RID: 9196
		private ToolStripDropDownItem owner;
	}
}
