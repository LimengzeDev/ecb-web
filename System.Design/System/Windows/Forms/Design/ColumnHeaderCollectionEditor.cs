using System;
using System.ComponentModel;
using System.ComponentModel.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002A2 RID: 674
	internal class ColumnHeaderCollectionEditor : CollectionEditor
	{
		// Token: 0x060019FA RID: 6650 RVA: 0x00023ACB File Offset: 0x00021CCB
		public ColumnHeaderCollectionEditor(Type type) : base(type)
		{
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x060019FB RID: 6651 RVA: 0x0009466D File Offset: 0x0009286D
		protected override string HelpTopic
		{
			get
			{
				return "net.ComponentModel.ColumnHeaderCollectionEditor";
			}
		}

		// Token: 0x060019FC RID: 6652 RVA: 0x00094674 File Offset: 0x00092874
		protected override object SetItems(object editValue, object[] value)
		{
			if (editValue != null)
			{
				ListView.ColumnHeaderCollection columnHeaderCollection = editValue as ListView.ColumnHeaderCollection;
				if (editValue != null)
				{
					columnHeaderCollection.Clear();
					ColumnHeader[] array = new ColumnHeader[value.Length];
					Array.Copy(value, 0, array, 0, value.Length);
					columnHeaderCollection.AddRange(array);
				}
			}
			return editValue;
		}

		// Token: 0x060019FD RID: 6653 RVA: 0x000946B4 File Offset: 0x000928B4
		internal override void OnItemRemoving(object item)
		{
			ListView listView = base.Context.Instance as ListView;
			if (listView == null)
			{
				return;
			}
			ColumnHeader columnHeader = item as ColumnHeader;
			if (columnHeader != null)
			{
				IComponentChangeService componentChangeService = base.GetService(typeof(IComponentChangeService)) as IComponentChangeService;
				PropertyDescriptor propertyDescriptor = null;
				if (componentChangeService != null)
				{
					propertyDescriptor = TypeDescriptor.GetProperties(base.Context.Instance)["Columns"];
					componentChangeService.OnComponentChanging(base.Context.Instance, propertyDescriptor);
				}
				listView.Columns.Remove(columnHeader);
				if (componentChangeService != null && propertyDescriptor != null)
				{
					componentChangeService.OnComponentChanged(base.Context.Instance, propertyDescriptor, null, null);
				}
			}
		}
	}
}
