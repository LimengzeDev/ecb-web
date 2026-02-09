using System;
using System.Collections.Generic;
using System.Web.Http.Controllers;

namespace System.Web.Http.Filters
{
	// Token: 0x02000061 RID: 97
	public interface IFilterProvider
	{
		// Token: 0x0600022C RID: 556
		IEnumerable<FilterInfo> GetFilters(HttpConfiguration configuration, HttpActionDescriptor actionDescriptor);
	}
}
