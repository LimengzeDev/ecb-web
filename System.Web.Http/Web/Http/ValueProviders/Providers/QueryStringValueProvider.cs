using System;
using System.Globalization;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http.ValueProviders.Providers
{
	// Token: 0x02000117 RID: 279
	public class QueryStringValueProvider : NameValuePairsValueProvider
	{
		// Token: 0x060006D2 RID: 1746 RVA: 0x00019150 File Offset: 0x00017350
		public QueryStringValueProvider(HttpActionContext actionContext, CultureInfo culture) : base(() => actionContext.ControllerContext.Request.GetQueryNameValuePairs(), culture)
		{
		}
	}
}
