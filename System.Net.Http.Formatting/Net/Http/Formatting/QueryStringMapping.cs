using System;
using System.Collections.Specialized;
using System.Net.Http.Headers;
using System.Net.Http.Properties;
using System.Web.Http;

namespace System.Net.Http.Formatting
{
	// Token: 0x02000040 RID: 64
	public class QueryStringMapping : MediaTypeMapping
	{
		// Token: 0x06000213 RID: 531 RVA: 0x00009416 File Offset: 0x00007616
		public QueryStringMapping(string queryStringParameterName, string queryStringParameterValue, string mediaType) : base(mediaType)
		{
			this.Initialize(queryStringParameterName, queryStringParameterValue);
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00009427 File Offset: 0x00007627
		public QueryStringMapping(string queryStringParameterName, string queryStringParameterValue, MediaTypeHeaderValue mediaType) : base(mediaType)
		{
			this.Initialize(queryStringParameterName, queryStringParameterValue);
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000215 RID: 533 RVA: 0x00009438 File Offset: 0x00007638
		// (set) Token: 0x06000216 RID: 534 RVA: 0x00009440 File Offset: 0x00007640
		public string QueryStringParameterName { get; private set; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000217 RID: 535 RVA: 0x00009449 File Offset: 0x00007649
		// (set) Token: 0x06000218 RID: 536 RVA: 0x00009451 File Offset: 0x00007651
		public string QueryStringParameterValue { get; private set; }

		// Token: 0x06000219 RID: 537 RVA: 0x0000945C File Offset: 0x0000765C
		public override double TryMatchMediaType(HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			NameValueCollection queryString = QueryStringMapping.GetQueryString(request.RequestUri);
			if (!this.DoesQueryStringMatch(queryString))
			{
				return 0.0;
			}
			return 1.0;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x000094A0 File Offset: 0x000076A0
		private static NameValueCollection GetQueryString(Uri uri)
		{
			if (uri == null)
			{
				throw Error.InvalidOperation(Resources.NonNullUriRequiredForMediaTypeMapping, new object[]
				{
					QueryStringMapping._queryStringMappingType.Name
				});
			}
			return new FormDataCollection(uri).ReadAsNameValueCollection();
		}

		// Token: 0x0600021B RID: 539 RVA: 0x000094E1 File Offset: 0x000076E1
		private void Initialize(string queryStringParameterName, string queryStringParameterValue)
		{
			if (string.IsNullOrWhiteSpace(queryStringParameterName))
			{
				throw Error.ArgumentNull("queryStringParameterName");
			}
			if (string.IsNullOrWhiteSpace(queryStringParameterValue))
			{
				throw Error.ArgumentNull("queryStringParameterValue");
			}
			this.QueryStringParameterName = queryStringParameterName.Trim();
			this.QueryStringParameterValue = queryStringParameterValue.Trim();
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00009524 File Offset: 0x00007724
		private bool DoesQueryStringMatch(NameValueCollection queryString)
		{
			if (queryString != null)
			{
				foreach (string text in queryString.AllKeys)
				{
					if (string.Equals(text, this.QueryStringParameterName, StringComparison.OrdinalIgnoreCase))
					{
						string a = queryString[text];
						if (string.Equals(a, this.QueryStringParameterValue, StringComparison.OrdinalIgnoreCase))
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x0400009F RID: 159
		private static readonly Type _queryStringMappingType = typeof(QueryStringMapping);
	}
}
