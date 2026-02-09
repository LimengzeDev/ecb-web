using System;
using System.Collections;
using System.ComponentModel;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002C1 RID: 705
	internal class DataGridViewComboBoxColumnDesigner : DataGridViewColumnDesigner
	{
		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06001BFC RID: 7164 RVA: 0x000A8DD4 File Offset: 0x000A6FD4
		// (set) Token: 0x06001BFD RID: 7165 RVA: 0x000A8DF4 File Offset: 0x000A6FF4
		private string ValueMember
		{
			get
			{
				DataGridViewComboBoxColumn dataGridViewComboBoxColumn = (DataGridViewComboBoxColumn)base.Component;
				return dataGridViewComboBoxColumn.ValueMember;
			}
			set
			{
				DataGridViewComboBoxColumn dataGridViewComboBoxColumn = (DataGridViewComboBoxColumn)base.Component;
				if (dataGridViewComboBoxColumn.DataSource == null)
				{
					return;
				}
				if (DataGridViewComboBoxColumnDesigner.ValidDataMember(dataGridViewComboBoxColumn.DataSource, value))
				{
					dataGridViewComboBoxColumn.ValueMember = value;
				}
			}
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06001BFE RID: 7166 RVA: 0x000A8E2C File Offset: 0x000A702C
		// (set) Token: 0x06001BFF RID: 7167 RVA: 0x000A8E4C File Offset: 0x000A704C
		private string DisplayMember
		{
			get
			{
				DataGridViewComboBoxColumn dataGridViewComboBoxColumn = (DataGridViewComboBoxColumn)base.Component;
				return dataGridViewComboBoxColumn.DisplayMember;
			}
			set
			{
				DataGridViewComboBoxColumn dataGridViewComboBoxColumn = (DataGridViewComboBoxColumn)base.Component;
				if (dataGridViewComboBoxColumn.DataSource == null)
				{
					return;
				}
				if (DataGridViewComboBoxColumnDesigner.ValidDataMember(dataGridViewComboBoxColumn.DataSource, value))
				{
					dataGridViewComboBoxColumn.DisplayMember = value;
				}
			}
		}

		// Token: 0x06001C00 RID: 7168 RVA: 0x000A8E84 File Offset: 0x000A7084
		private bool ShouldSerializeDisplayMember()
		{
			DataGridViewComboBoxColumn dataGridViewComboBoxColumn = (DataGridViewComboBoxColumn)base.Component;
			return !string.IsNullOrEmpty(dataGridViewComboBoxColumn.DisplayMember);
		}

		// Token: 0x06001C01 RID: 7169 RVA: 0x000A8EAC File Offset: 0x000A70AC
		private bool ShouldSerializeValueMember()
		{
			DataGridViewComboBoxColumn dataGridViewComboBoxColumn = (DataGridViewComboBoxColumn)base.Component;
			return !string.IsNullOrEmpty(dataGridViewComboBoxColumn.ValueMember);
		}

		// Token: 0x06001C02 RID: 7170 RVA: 0x000A8ED4 File Offset: 0x000A70D4
		private static bool ValidDataMember(object dataSource, string dataMember)
		{
			if (string.IsNullOrEmpty(dataMember))
			{
				return true;
			}
			if (DataGridViewComboBoxColumnDesigner.bc == null)
			{
				DataGridViewComboBoxColumnDesigner.bc = new BindingContext();
			}
			BindingMemberInfo bindingMemberInfo = new BindingMemberInfo(dataMember);
			BindingManagerBase bindingManagerBase;
			try
			{
				bindingManagerBase = DataGridViewComboBoxColumnDesigner.bc[dataSource, bindingMemberInfo.BindingPath];
			}
			catch (ArgumentException)
			{
				return false;
			}
			if (bindingManagerBase == null)
			{
				return false;
			}
			PropertyDescriptorCollection itemProperties = bindingManagerBase.GetItemProperties();
			return itemProperties != null && itemProperties[bindingMemberInfo.BindingField] != null;
		}

		// Token: 0x06001C03 RID: 7171 RVA: 0x000A8F58 File Offset: 0x000A7158
		protected override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			PropertyDescriptor propertyDescriptor = (PropertyDescriptor)properties["ValueMember"];
			if (propertyDescriptor != null)
			{
				properties["ValueMember"] = TypeDescriptor.CreateProperty(typeof(DataGridViewComboBoxColumnDesigner), propertyDescriptor, new Attribute[0]);
			}
			propertyDescriptor = (PropertyDescriptor)properties["DisplayMember"];
			if (propertyDescriptor != null)
			{
				properties["DisplayMember"] = TypeDescriptor.CreateProperty(typeof(DataGridViewComboBoxColumnDesigner), propertyDescriptor, new Attribute[0]);
			}
		}

		// Token: 0x040016BE RID: 5822
		private static BindingContext bc;
	}
}
