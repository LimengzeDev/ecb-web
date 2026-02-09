using System;
using System.Collections;
using System.ComponentModel;

namespace System.Web.UI
{
	// Token: 0x0200027B RID: 635
	internal sealed class DataSourceHelper
	{
		// Token: 0x06001E1D RID: 7709 RVA: 0x000031C1 File Offset: 0x000013C1
		private DataSourceHelper()
		{
		}

		// Token: 0x06001E1E RID: 7710 RVA: 0x000610F8 File Offset: 0x0005F2F8
		internal static IEnumerable GetResolvedDataSource(object dataSource, string dataMember)
		{
			if (dataSource == null)
			{
				return null;
			}
			IListSource listSource = dataSource as IListSource;
			if (listSource != null)
			{
				IList list = listSource.GetList();
				if (!listSource.ContainsListCollection)
				{
					return list;
				}
				if (list != null && list is ITypedList)
				{
					ITypedList typedList = (ITypedList)list;
					PropertyDescriptorCollection itemProperties = typedList.GetItemProperties(new PropertyDescriptor[0]);
					if (itemProperties != null && itemProperties.Count != 0)
					{
						PropertyDescriptor propertyDescriptor;
						if (string.IsNullOrEmpty(dataMember))
						{
							propertyDescriptor = itemProperties[0];
						}
						else
						{
							propertyDescriptor = itemProperties.Find(dataMember, true);
						}
						if (propertyDescriptor != null)
						{
							object component = list[0];
							object value = propertyDescriptor.GetValue(component);
							if (value != null && value is IEnumerable)
							{
								return (IEnumerable)value;
							}
						}
						throw new HttpException(SR.GetString("ListSource_Missing_DataMember", new object[]
						{
							dataMember
						}));
					}
					throw new HttpException(SR.GetString("ListSource_Without_DataMembers"));
				}
			}
			if (dataSource is IEnumerable)
			{
				return (IEnumerable)dataSource;
			}
			return null;
		}
	}
}
