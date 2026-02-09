using System;
using System.Collections;
using System.ComponentModel;

namespace System.Web.UI
{
	// Token: 0x020002BE RID: 702
	public static class ListSourceHelper
	{
		// Token: 0x06001FDA RID: 8154 RVA: 0x000655AC File Offset: 0x000637AC
		public static bool ContainsListCollection(IDataSource dataSource)
		{
			ICollection viewNames = dataSource.GetViewNames();
			return viewNames != null && viewNames.Count > 0;
		}

		// Token: 0x06001FDB RID: 8155 RVA: 0x000655D0 File Offset: 0x000637D0
		public static IList GetList(IDataSource dataSource)
		{
			ICollection viewNames = dataSource.GetViewNames();
			if (viewNames != null && viewNames.Count > 0)
			{
				return new ListSourceHelper.ListSourceList(dataSource);
			}
			return null;
		}

		// Token: 0x02000970 RID: 2416
		internal sealed class ListSourceList : CollectionBase, ITypedList
		{
			// Token: 0x06006A01 RID: 27137 RVA: 0x001789FF File Offset: 0x00176BFF
			public ListSourceList(IDataSource dataSource)
			{
				this._dataSource = dataSource;
				((IList)this).Add(new ListSourceHelper.ListSourceRow(this._dataSource));
			}

			// Token: 0x06006A02 RID: 27138 RVA: 0x00028862 File Offset: 0x00026A62
			string ITypedList.GetListName(PropertyDescriptor[] listAccessors)
			{
				return string.Empty;
			}

			// Token: 0x06006A03 RID: 27139 RVA: 0x00178A20 File Offset: 0x00176C20
			PropertyDescriptorCollection ITypedList.GetItemProperties(PropertyDescriptor[] listAccessors)
			{
				if (this._dataSource != null)
				{
					ICollection viewNames = this._dataSource.GetViewNames();
					if (viewNames != null && viewNames.Count > 0)
					{
						string[] array = new string[viewNames.Count];
						viewNames.CopyTo(array, 0);
						PropertyDescriptor[] array2 = new PropertyDescriptor[viewNames.Count];
						for (int i = 0; i < array.Length; i++)
						{
							array2[i] = new ListSourceHelper.ListSourcePropertyDescriptor(array[i]);
						}
						return new PropertyDescriptorCollection(array2);
					}
				}
				return new PropertyDescriptorCollection(null);
			}

			// Token: 0x0400385C RID: 14428
			private IDataSource _dataSource;
		}

		// Token: 0x02000971 RID: 2417
		internal class ListSourceRow
		{
			// Token: 0x06006A04 RID: 27140 RVA: 0x00178A93 File Offset: 0x00176C93
			public ListSourceRow(IDataSource dataSource)
			{
				this._dataSource = dataSource;
			}

			// Token: 0x17001D33 RID: 7475
			// (get) Token: 0x06006A05 RID: 27141 RVA: 0x00178AA2 File Offset: 0x00176CA2
			public IDataSource DataSource
			{
				get
				{
					return this._dataSource;
				}
			}

			// Token: 0x0400385D RID: 14429
			private IDataSource _dataSource;
		}

		// Token: 0x02000972 RID: 2418
		internal class ListSourcePropertyDescriptor : PropertyDescriptor
		{
			// Token: 0x06006A06 RID: 27142 RVA: 0x00178AAA File Offset: 0x00176CAA
			public ListSourcePropertyDescriptor(string name) : base(name, null)
			{
				this._name = name;
			}

			// Token: 0x17001D34 RID: 7476
			// (get) Token: 0x06006A07 RID: 27143 RVA: 0x00178ABB File Offset: 0x00176CBB
			public override Type ComponentType
			{
				get
				{
					return typeof(ListSourceHelper.ListSourceRow);
				}
			}

			// Token: 0x17001D35 RID: 7477
			// (get) Token: 0x06006A08 RID: 27144 RVA: 0x000098C3 File Offset: 0x00007AC3
			public override bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17001D36 RID: 7478
			// (get) Token: 0x06006A09 RID: 27145 RVA: 0x00178AC7 File Offset: 0x00176CC7
			public override Type PropertyType
			{
				get
				{
					return typeof(IEnumerable);
				}
			}

			// Token: 0x06006A0A RID: 27146 RVA: 0x0000782E File Offset: 0x00005A2E
			public override bool CanResetValue(object value)
			{
				return false;
			}

			// Token: 0x06006A0B RID: 27147 RVA: 0x00178AD4 File Offset: 0x00176CD4
			public override object GetValue(object source)
			{
				if (source is ListSourceHelper.ListSourceRow)
				{
					ListSourceHelper.ListSourceRow listSourceRow = (ListSourceHelper.ListSourceRow)source;
					IDataSource dataSource = listSourceRow.DataSource;
					return dataSource.GetView(this._name).ExecuteSelect(DataSourceSelectArguments.Empty);
				}
				return null;
			}

			// Token: 0x06006A0C RID: 27148 RVA: 0x00010EB4 File Offset: 0x0000F0B4
			public override void ResetValue(object component)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06006A0D RID: 27149 RVA: 0x00010EB4 File Offset: 0x0000F0B4
			public override void SetValue(object component, object value)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06006A0E RID: 27150 RVA: 0x0000782E File Offset: 0x00005A2E
			public override bool ShouldSerializeValue(object component)
			{
				return false;
			}

			// Token: 0x0400385E RID: 14430
			private string _name;
		}
	}
}
