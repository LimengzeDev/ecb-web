using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Web.Http;

namespace System.Net.Http.Formatting
{
	// Token: 0x02000041 RID: 65
	public class RequestHeaderMapping : MediaTypeMapping
	{
		// Token: 0x0600021E RID: 542 RVA: 0x00009590 File Offset: 0x00007790
		public RequestHeaderMapping(string headerName, string headerValue, StringComparison valueComparison, bool isValueSubstring, string mediaType) : base(mediaType)
		{
			this.Initialize(headerName, headerValue, valueComparison, isValueSubstring);
		}

		// Token: 0x0600021F RID: 543 RVA: 0x000095A5 File Offset: 0x000077A5
		public RequestHeaderMapping(string headerName, string headerValue, StringComparison valueComparison, bool isValueSubstring, MediaTypeHeaderValue mediaType) : base(mediaType)
		{
			this.Initialize(headerName, headerValue, valueComparison, isValueSubstring);
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000220 RID: 544 RVA: 0x000095BA File Offset: 0x000077BA
		// (set) Token: 0x06000221 RID: 545 RVA: 0x000095C2 File Offset: 0x000077C2
		public string HeaderName { get; private set; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000222 RID: 546 RVA: 0x000095CB File Offset: 0x000077CB
		// (set) Token: 0x06000223 RID: 547 RVA: 0x000095D3 File Offset: 0x000077D3
		public string HeaderValue { get; private set; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000224 RID: 548 RVA: 0x000095DC File Offset: 0x000077DC
		// (set) Token: 0x06000225 RID: 549 RVA: 0x000095E4 File Offset: 0x000077E4
		public StringComparison HeaderValueComparison { get; private set; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000226 RID: 550 RVA: 0x000095ED File Offset: 0x000077ED
		// (set) Token: 0x06000227 RID: 551 RVA: 0x000095F5 File Offset: 0x000077F5
		public bool IsValueSubstring { get; private set; }

		// Token: 0x06000228 RID: 552 RVA: 0x000095FE File Offset: 0x000077FE
		public override double TryMatchMediaType(HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			return RequestHeaderMapping.MatchHeaderValue(request, this.HeaderName, this.HeaderValue, this.HeaderValueComparison, this.IsValueSubstring);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000962C File Offset: 0x0000782C
		private static double MatchHeaderValue(HttpRequestMessage request, string headerName, string headerValue, StringComparison valueComparison, bool isValueSubstring)
		{
			IEnumerable<string> enumerable;
			if (request.Headers.TryGetValues(headerName, out enumerable))
			{
				foreach (string text in enumerable)
				{
					if (isValueSubstring)
					{
						if (text.IndexOf(headerValue, valueComparison) != -1)
						{
							return 1.0;
						}
					}
					else if (text.Equals(headerValue, valueComparison))
					{
						return 1.0;
					}
				}
			}
			return 0.0;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x000096BC File Offset: 0x000078BC
		private void Initialize(string headerName, string headerValue, StringComparison valueComparison, bool isValueSubstring)
		{
			if (string.IsNullOrWhiteSpace(headerName))
			{
				throw Error.ArgumentNull("headerName");
			}
			if (string.IsNullOrWhiteSpace(headerValue))
			{
				throw Error.ArgumentNull("headerValue");
			}
			StringComparisonHelper.Validate(valueComparison, "valueComparison");
			this.HeaderName = headerName;
			this.HeaderValue = headerValue;
			this.HeaderValueComparison = valueComparison;
			this.IsValueSubstring = isValueSubstring;
		}
	}
}
