using System;
using System.ComponentModel;
using System.Net.Http.Headers;
using System.Web.Http;

namespace System.Net.Http.Formatting
{
	// Token: 0x0200003C RID: 60
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class MediaTypeFormatterExtensions
	{
		// Token: 0x06000200 RID: 512 RVA: 0x000090E4 File Offset: 0x000072E4
		public static void AddQueryStringMapping(this MediaTypeFormatter formatter, string queryStringParameterName, string queryStringParameterValue, MediaTypeHeaderValue mediaType)
		{
			if (formatter == null)
			{
				throw Error.ArgumentNull("formatter");
			}
			QueryStringMapping item = new QueryStringMapping(queryStringParameterName, queryStringParameterValue, mediaType);
			formatter.MediaTypeMappings.Add(item);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00009114 File Offset: 0x00007314
		public static void AddQueryStringMapping(this MediaTypeFormatter formatter, string queryStringParameterName, string queryStringParameterValue, string mediaType)
		{
			if (formatter == null)
			{
				throw Error.ArgumentNull("formatter");
			}
			QueryStringMapping item = new QueryStringMapping(queryStringParameterName, queryStringParameterValue, mediaType);
			formatter.MediaTypeMappings.Add(item);
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00009144 File Offset: 0x00007344
		public static void AddRequestHeaderMapping(this MediaTypeFormatter formatter, string headerName, string headerValue, StringComparison valueComparison, bool isValueSubstring, MediaTypeHeaderValue mediaType)
		{
			if (formatter == null)
			{
				throw Error.ArgumentNull("formatter");
			}
			RequestHeaderMapping item = new RequestHeaderMapping(headerName, headerValue, valueComparison, isValueSubstring, mediaType);
			formatter.MediaTypeMappings.Add(item);
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00009178 File Offset: 0x00007378
		public static void AddRequestHeaderMapping(this MediaTypeFormatter formatter, string headerName, string headerValue, StringComparison valueComparison, bool isValueSubstring, string mediaType)
		{
			if (formatter == null)
			{
				throw Error.ArgumentNull("formatter");
			}
			RequestHeaderMapping item = new RequestHeaderMapping(headerName, headerValue, valueComparison, isValueSubstring, mediaType);
			formatter.MediaTypeMappings.Add(item);
		}
	}
}
