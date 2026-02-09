using System;
using System.Collections.Generic;
using System.Web.Http.Controllers;

namespace System.Web.Http.Filters
{
	// Token: 0x02000066 RID: 102
	public class ConfigurationFilterProvider : IFilterProvider
	{
		// Token: 0x0600023A RID: 570 RVA: 0x00009966 File Offset: 0x00007B66
		public IEnumerable<FilterInfo> GetFilters(HttpConfiguration configuration, HttpActionDescriptor actionDescriptor)
		{
			if (configuration == null)
			{
				throw Error.ArgumentNull("configuration");
			}
			return configuration.Filters;
		}
	}
}
