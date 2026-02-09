using System;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x020001BB RID: 443
	internal class DataGridViewComboBoxEditingControlAccessibleObject : ComboBox.ComboBoxUiaProvider
	{
		// Token: 0x06001D03 RID: 7427 RVA: 0x00093695 File Offset: 0x00091895
		public DataGridViewComboBoxEditingControlAccessibleObject(DataGridViewComboBoxEditingControl ownerControl) : base(ownerControl)
		{
			this.ownerControl = ownerControl;
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x06001D04 RID: 7428 RVA: 0x000936A5 File Offset: 0x000918A5
		public override AccessibleObject Parent
		{
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				return this._parentAccessibleObject;
			}
		}

		// Token: 0x06001D05 RID: 7429 RVA: 0x000936B0 File Offset: 0x000918B0
		internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
		{
			if (direction != UnsafeNativeMethods.NavigateDirection.Parent)
			{
				return base.FragmentNavigate(direction);
			}
			IDataGridViewEditingControl dataGridViewEditingControl = base.Owner as IDataGridViewEditingControl;
			if (dataGridViewEditingControl != null && dataGridViewEditingControl.EditingControlDataGridView.EditingControl == dataGridViewEditingControl)
			{
				return this._parentAccessibleObject;
			}
			return null;
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06001D06 RID: 7430 RVA: 0x000936ED File Offset: 0x000918ED
		internal override UnsafeNativeMethods.IRawElementProviderFragmentRoot FragmentRoot
		{
			get
			{
				IDataGridViewEditingControl dataGridViewEditingControl = base.Owner as IDataGridViewEditingControl;
				if (dataGridViewEditingControl == null)
				{
					return null;
				}
				DataGridView editingControlDataGridView = dataGridViewEditingControl.EditingControlDataGridView;
				if (editingControlDataGridView == null)
				{
					return null;
				}
				return editingControlDataGridView.AccessibilityObject;
			}
		}

		// Token: 0x06001D07 RID: 7431 RVA: 0x00093710 File Offset: 0x00091910
		internal override bool IsPatternSupported(int patternId)
		{
			if (patternId == 10005)
			{
				return this.ownerControl.DropDownStyle > ComboBoxStyle.Simple;
			}
			return base.IsPatternSupported(patternId);
		}

		// Token: 0x06001D08 RID: 7432 RVA: 0x00093730 File Offset: 0x00091930
		internal override object GetPropertyValue(int propertyID)
		{
			if (propertyID == 30028)
			{
				return this.IsPatternSupported(10005);
			}
			return base.GetPropertyValue(propertyID);
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06001D09 RID: 7433 RVA: 0x00093752 File Offset: 0x00091952
		internal override UnsafeNativeMethods.ExpandCollapseState ExpandCollapseState
		{
			get
			{
				if (!this.ownerControl.DroppedDown)
				{
					return UnsafeNativeMethods.ExpandCollapseState.Collapsed;
				}
				return UnsafeNativeMethods.ExpandCollapseState.Expanded;
			}
		}

		// Token: 0x06001D0A RID: 7434 RVA: 0x00093764 File Offset: 0x00091964
		internal override void SetParent(AccessibleObject parent)
		{
			this._parentAccessibleObject = parent;
		}

		// Token: 0x04000CDF RID: 3295
		private DataGridViewComboBoxEditingControl ownerControl;

		// Token: 0x04000CE0 RID: 3296
		private AccessibleObject _parentAccessibleObject;
	}
}
