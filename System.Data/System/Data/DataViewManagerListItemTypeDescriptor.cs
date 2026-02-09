using System;
using System.ComponentModel;

namespace System.Data
{
	// Token: 0x020000DB RID: 219
	internal sealed class DataViewManagerListItemTypeDescriptor : ICustomTypeDescriptor
	{
		// Token: 0x06000EDC RID: 3804 RVA: 0x00079CC4 File Offset: 0x000790C4
		internal DataViewManagerListItemTypeDescriptor(DataViewManager dataViewManager)
		{
			this.dataViewManager = dataViewManager;
		}

		// Token: 0x06000EDD RID: 3805 RVA: 0x00079CE0 File Offset: 0x000790E0
		internal void Reset()
		{
			this.propsCollection = null;
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x00079CF4 File Offset: 0x000790F4
		internal DataView GetDataView(DataTable table)
		{
			DataView dataView = new DataView(table);
			dataView.SetDataViewManager(this.dataViewManager);
			return dataView;
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x00079D18 File Offset: 0x00079118
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return new AttributeCollection(null);
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x00079D2C File Offset: 0x0007912C
		string ICustomTypeDescriptor.GetClassName()
		{
			return null;
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x00079D3C File Offset: 0x0007913C
		string ICustomTypeDescriptor.GetComponentName()
		{
			return null;
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x00079D4C File Offset: 0x0007914C
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return null;
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x00079D5C File Offset: 0x0007915C
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return null;
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x00079D6C File Offset: 0x0007916C
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return null;
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x00079D7C File Offset: 0x0007917C
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return null;
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x00079D8C File Offset: 0x0007918C
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return new EventDescriptorCollection(null);
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x00079DA0 File Offset: 0x000791A0
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
		{
			return new EventDescriptorCollection(null);
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x00079DB4 File Offset: 0x000791B4
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x00079DC8 File Offset: 0x000791C8
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
		{
			if (this.propsCollection == null)
			{
				PropertyDescriptor[] array = null;
				DataSet dataSet = this.dataViewManager.DataSet;
				if (dataSet != null)
				{
					int count = dataSet.Tables.Count;
					array = new PropertyDescriptor[count];
					for (int i = 0; i < count; i++)
					{
						array[i] = new DataTablePropertyDescriptor(dataSet.Tables[i]);
					}
				}
				this.propsCollection = new PropertyDescriptorCollection(array);
			}
			return this.propsCollection;
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x00079E34 File Offset: 0x00079234
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			return this;
		}

		// Token: 0x04000442 RID: 1090
		private DataViewManager dataViewManager;

		// Token: 0x04000443 RID: 1091
		private PropertyDescriptorCollection propsCollection;
	}
}
