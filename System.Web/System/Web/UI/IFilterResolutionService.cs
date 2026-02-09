using System;

namespace System.Web.UI
{
	// Token: 0x020002A4 RID: 676
	public interface IFilterResolutionService
	{
		// Token: 0x06001F91 RID: 8081
		bool EvaluateFilter(string filterName);

		// Token: 0x06001F92 RID: 8082
		int CompareFilters(string filter1, string filter2);
	}
}
