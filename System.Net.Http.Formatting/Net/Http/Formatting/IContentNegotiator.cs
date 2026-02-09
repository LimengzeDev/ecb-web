using System;
using System.Collections.Generic;

namespace System.Net.Http.Formatting
{
	// Token: 0x02000036 RID: 54
	public interface IContentNegotiator
	{
		// Token: 0x060001BF RID: 447
		ContentNegotiationResult Negotiate(Type type, HttpRequestMessage request, IEnumerable<MediaTypeFormatter> formatters);
	}
}
