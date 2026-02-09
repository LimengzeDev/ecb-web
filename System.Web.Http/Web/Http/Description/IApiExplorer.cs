using System;
using System.Collections.ObjectModel;

namespace System.Web.Http.Description
{
	// Token: 0x02000029 RID: 41
	public interface IApiExplorer
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000D1 RID: 209
		Collection<ApiDescription> ApiDescriptions { get; }
	}
}
