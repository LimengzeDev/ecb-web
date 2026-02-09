using System;
using System.Web.UI.WebControls;

namespace System.Web.UI
{
	// Token: 0x0200029F RID: 671
	public interface IDataKeysControl
	{
		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06001F82 RID: 8066
		string[] ClientIDRowSuffix { get; }

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06001F83 RID: 8067
		DataKeyArray ClientIDRowSuffixDataKeys { get; }
	}
}
