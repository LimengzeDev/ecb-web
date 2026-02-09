using System;

namespace System.Web.UI
{
	// Token: 0x020002A5 RID: 677
	public interface IHierarchicalDataSource
	{
		// Token: 0x14000032 RID: 50
		// (add) Token: 0x06001F93 RID: 8083
		// (remove) Token: 0x06001F94 RID: 8084
		event EventHandler DataSourceChanged;

		// Token: 0x06001F95 RID: 8085
		HierarchicalDataSourceView GetHierarchicalView(string viewPath);
	}
}
