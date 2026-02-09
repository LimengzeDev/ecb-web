using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004AD RID: 1197
	internal sealed class ReadOnlyHierarchicalDataSourceView : HierarchicalDataSourceView
	{
		// Token: 0x06003BE3 RID: 15331 RVA: 0x000C26C4 File Offset: 0x000C08C4
		public ReadOnlyHierarchicalDataSourceView(IHierarchicalEnumerable dataSource)
		{
			this._dataSource = dataSource;
		}

		// Token: 0x06003BE4 RID: 15332 RVA: 0x000C26D3 File Offset: 0x000C08D3
		public override IHierarchicalEnumerable Select()
		{
			return this._dataSource;
		}

		// Token: 0x04002350 RID: 9040
		private IHierarchicalEnumerable _dataSource;
	}
}
