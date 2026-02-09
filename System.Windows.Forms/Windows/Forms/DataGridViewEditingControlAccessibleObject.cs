using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x020001C1 RID: 449
	[ComVisible(true)]
	internal class DataGridViewEditingControlAccessibleObject : Control.ControlAccessibleObject
	{
		// Token: 0x06001D24 RID: 7460 RVA: 0x000937C2 File Offset: 0x000919C2
		public DataGridViewEditingControlAccessibleObject(Control ownerControl) : base(ownerControl)
		{
		}

		// Token: 0x06001D25 RID: 7461 RVA: 0x000937CB File Offset: 0x000919CB
		internal override bool IsIAccessibleExSupported()
		{
			return AccessibilityImprovements.Level3 || base.IsIAccessibleExSupported();
		}

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x06001D26 RID: 7462 RVA: 0x000937DC File Offset: 0x000919DC
		public override AccessibleObject Parent
		{
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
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
				DataGridViewCell currentCell = editingControlDataGridView.CurrentCell;
				if (currentCell == null)
				{
					return null;
				}
				return currentCell.AccessibilityObject;
			}
		}

		// Token: 0x06001D27 RID: 7463 RVA: 0x0009380C File Offset: 0x00091A0C
		internal override bool IsPatternSupported(int patternId)
		{
			if (AccessibilityImprovements.Level3 && patternId == 10005)
			{
				ComboBox comboBox = base.Owner as ComboBox;
				if (comboBox != null)
				{
					return comboBox.DropDownStyle > ComboBoxStyle.Simple;
				}
			}
			return base.IsPatternSupported(patternId);
		}

		// Token: 0x06001D28 RID: 7464 RVA: 0x00093848 File Offset: 0x00091A48
		internal override object GetPropertyValue(int propertyID)
		{
			if (AccessibilityImprovements.Level3 && propertyID == 30028)
			{
				return this.IsPatternSupported(10005);
			}
			return base.GetPropertyValue(propertyID);
		}

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06001D29 RID: 7465 RVA: 0x00093874 File Offset: 0x00091A74
		internal override UnsafeNativeMethods.ExpandCollapseState ExpandCollapseState
		{
			get
			{
				ComboBox comboBox = base.Owner as ComboBox;
				if (comboBox == null)
				{
					return base.ExpandCollapseState;
				}
				if (!comboBox.DroppedDown)
				{
					return UnsafeNativeMethods.ExpandCollapseState.Collapsed;
				}
				return UnsafeNativeMethods.ExpandCollapseState.Expanded;
			}
		}
	}
}
