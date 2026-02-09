using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004AC RID: 1196
	internal sealed class ReadOnlyHierarchicalDataSource : IHierarchicalDataSource
	{
		// Token: 0x06003BDF RID: 15327 RVA: 0x000C265F File Offset: 0x000C085F
		public ReadOnlyHierarchicalDataSource(object dataSource)
		{
			this._dataSource = dataSource;
		}

		// Token: 0x140000E2 RID: 226
		// (add) Token: 0x06003BE0 RID: 15328 RVA: 0x00003A85 File Offset: 0x00001C85
		// (remove) Token: 0x06003BE1 RID: 15329 RVA: 0x00003A85 File Offset: 0x00001C85
		event EventHandler IHierarchicalDataSource.DataSourceChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x06003BE2 RID: 15330 RVA: 0x000C2670 File Offset: 0x000C0870
		HierarchicalDataSourceView IHierarchicalDataSource.GetHierarchicalView(string viewPath)
		{
			IHierarchicalDataSource hierarchicalDataSource = this._dataSource as IHierarchicalDataSource;
			if (hierarchicalDataSource != null)
			{
				return hierarchicalDataSource.GetHierarchicalView(viewPath);
			}
			IHierarchicalEnumerable hierarchicalEnumerable = this._dataSource as IHierarchicalEnumerable;
			if (hierarchicalEnumerable != null && viewPath != null && viewPath.Length != 0)
			{
				throw new InvalidOperationException(SR.GetString("ReadOnlyHierarchicalDataSourceView_CantAccessPathInEnumerable"));
			}
			return new ReadOnlyHierarchicalDataSourceView(hierarchicalEnumerable);
		}

		// Token: 0x0400234F RID: 9039
		private object _dataSource;
	}
}
