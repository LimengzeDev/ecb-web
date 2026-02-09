using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Http.Controllers;

namespace System.Web.Http.ValueProviders.Providers
{
	// Token: 0x02000118 RID: 280
	public class QueryStringValueProviderFactory : ValueProviderFactory, IUriValueProviderFactory
	{
		// Token: 0x060006D3 RID: 1747 RVA: 0x00019184 File Offset: 0x00017384
		public override IValueProvider GetValueProvider(HttpActionContext actionContext)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			IDictionary<string, object> properties = actionContext.Request.Properties;
			QueryStringValueProvider queryStringValueProvider;
			if (!properties.TryGetValue("{8572540D-3BD9-46DA-B112-A1E6C9086003}", out queryStringValueProvider))
			{
				queryStringValueProvider = new QueryStringValueProvider(actionContext, CultureInfo.InvariantCulture);
				properties["{8572540D-3BD9-46DA-B112-A1E6C9086003}"] = queryStringValueProvider;
			}
			return queryStringValueProvider;
		}

		// Token: 0x0400020B RID: 523
		private const string RequestLocalStorageKey = "{8572540D-3BD9-46DA-B112-A1E6C9086003}";
	}
}
