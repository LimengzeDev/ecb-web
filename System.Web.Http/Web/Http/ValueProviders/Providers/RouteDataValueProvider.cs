using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Http.Controllers;
using System.Web.Http.Routing;

namespace System.Web.Http.ValueProviders.Providers
{
	// Token: 0x02000115 RID: 277
	public class RouteDataValueProvider : NameValuePairsValueProvider
	{
		// Token: 0x060006CE RID: 1742 RVA: 0x00018ECC File Offset: 0x000170CC
		public RouteDataValueProvider(HttpActionContext actionContext, CultureInfo culture) : base(() => RouteDataValueProvider.GetRoutes(actionContext.ControllerContext.RouteData), culture)
		{
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x000190B8 File Offset: 0x000172B8
		internal static IEnumerable<KeyValuePair<string, string>> GetRoutes(IHttpRouteData routeData)
		{
			foreach (KeyValuePair<string, object> pair in routeData.Values)
			{
				KeyValuePair<string, object> keyValuePair = pair;
				string key = keyValuePair.Key;
				KeyValuePair<string, object> keyValuePair2 = pair;
				yield return new KeyValuePair<string, string>(key, keyValuePair2.Value.ToString());
			}
			yield break;
		}
	}
}
