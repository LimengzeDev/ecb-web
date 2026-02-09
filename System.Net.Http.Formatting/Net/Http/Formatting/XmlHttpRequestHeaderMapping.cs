using System;
using System.Linq;
using System.Net.Http.Headers;
using System.Web.Http;

namespace System.Net.Http.Formatting
{
	// Token: 0x02000045 RID: 69
	public class XmlHttpRequestHeaderMapping : RequestHeaderMapping
	{
		// Token: 0x06000237 RID: 567 RVA: 0x0000980C File Offset: 0x00007A0C
		public XmlHttpRequestHeaderMapping()
		{
			bool isValueSubstring = true;
			MediaTypeHeaderValue applicationJsonMediaType = MediaTypeConstants.ApplicationJsonMediaType;
			base..ctor("x-requested-with", "XMLHttpRequest", StringComparison.OrdinalIgnoreCase, isValueSubstring, applicationJsonMediaType);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00009834 File Offset: 0x00007A34
		public override double TryMatchMediaType(HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			if (request.Headers.Accept.Count == 0 || (request.Headers.Accept.Count == 1 && request.Headers.Accept.First<MediaTypeWithQualityHeaderValue>().MediaType.Equals("*/*", StringComparison.Ordinal)))
			{
				return base.TryMatchMediaType(request);
			}
			return 0.0;
		}
	}
}
