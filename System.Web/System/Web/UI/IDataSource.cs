using System;
using System.Collections;

namespace System.Web.UI
{
	// Token: 0x020002A0 RID: 672
	public interface IDataSource
	{
		// Token: 0x14000031 RID: 49
		// (add) Token: 0x06001F84 RID: 8068
		// (remove) Token: 0x06001F85 RID: 8069
		event EventHandler DataSourceChanged;

		// Token: 0x06001F86 RID: 8070
		DataSourceView GetView(string viewName);

		// Token: 0x06001F87 RID: 8071
		ICollection GetViewNames();
	}
}
