using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Http.Controllers;

namespace System.Web.Http.ValueProviders.Providers
{
	// Token: 0x02000116 RID: 278
	public class RouteDataValueProviderFactory : ValueProviderFactory, IUriValueProviderFactory
	{
		// Token: 0x060006D0 RID: 1744 RVA: 0x000190D8 File Offset: 0x000172D8
		public override IValueProvider GetValueProvider(HttpActionContext actionContext)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			IDictionary<string, object> properties = actionContext.Request.Properties;
			RouteDataValueProvider routeDataValueProvider;
			if (!properties.TryGetValue("{C0E50671-A1D4-429E-93C9-2AA63779924F}", out routeDataValueProvider))
			{
				routeDataValueProvider = new RouteDataValueProvider(actionContext, CultureInfo.InvariantCulture);
				properties["{C0E50671-A1D4-429E-93C9-2AA63779924F}"] = routeDataValueProvider;
			}
			return routeDataValueProvider;
		}

		// Token: 0x0400020A RID: 522
		private const string RequestLocalStorageKey = "{C0E50671-A1D4-429E-93C9-2AA63779924F}";
	}
}
