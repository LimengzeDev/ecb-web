using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net.Http.Headers;
using System.Net.Http.Properties;
using System.Web.Http;

namespace System.Net.Http
{
	// Token: 0x02000020 RID: 32
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class HttpResponseHeadersExtensions
	{
		// Token: 0x060000D2 RID: 210 RVA: 0x000051A0 File Offset: 0x000033A0
		public static void AddCookies(this HttpResponseHeaders headers, IEnumerable<CookieHeaderValue> cookies)
		{
			if (headers == null)
			{
				throw Error.ArgumentNull("headers");
			}
			if (cookies == null)
			{
				throw Error.ArgumentNull("cookies");
			}
			foreach (CookieHeaderValue cookieHeaderValue in cookies)
			{
				if (cookieHeaderValue == null)
				{
					throw Error.Argument("cookies", Resources.CookieNull, new object[0]);
				}
				headers.TryAddWithoutValidation("Set-Cookie", cookieHeaderValue.ToString());
			}
		}

		// Token: 0x04000039 RID: 57
		private const string SetCookie = "Set-Cookie";
	}
}
