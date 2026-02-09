using System;
using System.Collections.Specialized;
using System.Web;

namespace Microsoft.Web.Infrastructure.DynamicValidationHelper
{
	// Token: 0x02000013 RID: 19
	// (Invoke) Token: 0x06000054 RID: 84
	internal delegate void GetUnvalidatedCollectionsCallback(HttpContext context, out Func<NameValueCollection> formGetter, out Func<NameValueCollection> queryStringGetter);
}
