using System;
using System.Net.Http;
using System.Net.Http.Formatting;

namespace System.Web.Http.Tracing
{
	// Token: 0x020000C5 RID: 197
	internal interface IFormatterTracer
	{
		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060004F6 RID: 1270
		HttpRequestMessage Request { get; }

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060004F7 RID: 1271
		MediaTypeFormatter InnerFormatter { get; }
	}
}
