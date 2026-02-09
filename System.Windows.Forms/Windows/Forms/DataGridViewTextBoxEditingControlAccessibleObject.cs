using System;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x0200020F RID: 527
	internal class DataGridViewTextBoxEditingControlAccessibleObject : Control.ControlAccessibleObject
	{
		// Token: 0x06002015 RID: 8213 RVA: 0x000A0711 File Offset: 0x0009E911
		public DataGridViewTextBoxEditingControlAccessibleObject(DataGridViewTextBoxEditingControl ownerControl) : base(ownerControl)
		{
			this.ownerControl = ownerControl;
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06002016 RID: 8214 RVA: 0x000A0721 File Offset: 0x0009E921
		public override AccessibleObject Parent
		{
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				return this._parentAccessibleObject;
			}
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06002017 RID: 8215 RVA: 0x000A072C File Offset: 0x0009E92C
		// (set) Token: 0x06002018 RID: 8216 RVA: 0x000A0754 File Offset: 0x0009E954
		public override string Name
		{
			get
			{
				string accessibleName = base.Owner.AccessibleName;
				if (accessibleName != null)
				{
					return accessibleName;
				}
				return SR.GetString("DataGridView_AccEditingControlAccName");
			}
			set
			{
				base.Name = value;
			}
		}

		// Token: 0x06002019 RID: 8217 RVA: 0x000A0760 File Offset: 0x0009E960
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

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x0600201A RID: 8218 RVA: 0x000936ED File Offset: 0x000918ED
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

		// Token: 0x0600201B RID: 8219 RVA: 0x000A079D File Offset: 0x0009E99D
		internal override object GetPropertyValue(int propertyID)
		{
			if (propertyID == 30003)
			{
				return 50004;
			}
			if (propertyID == 30005)
			{
				return this.Name;
			}
			if (propertyID != 30043)
			{
				return base.GetPropertyValue(propertyID);
			}
			return true;
		}

		// Token: 0x0600201C RID: 8220 RVA: 0x000A07D9 File Offset: 0x0009E9D9
		internal override bool IsPatternSupported(int patternId)
		{
			return patternId == 10002 || base.IsPatternSupported(patternId);
		}

		// Token: 0x0600201D RID: 8221 RVA: 0x000A07EC File Offset: 0x0009E9EC
		internal override void SetParent(AccessibleObject parent)
		{
			this._parentAccessibleObject = parent;
		}

		// Token: 0x04000DD9 RID: 3545
		private DataGridViewTextBoxEditingControl ownerControl;

		// Token: 0x04000DDA RID: 3546
		private AccessibleObject _parentAccessibleObject;
	}
}
