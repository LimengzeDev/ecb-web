using System;
using System.Web.Http.Controllers;

namespace System.Web.Http.ValueProviders
{
	// Token: 0x02000111 RID: 273
	public abstract class ValueProviderFactory
	{
		// Token: 0x060006B7 RID: 1719
		public abstract IValueProvider GetValueProvider(HttpActionContext actionContext);
	}
}
