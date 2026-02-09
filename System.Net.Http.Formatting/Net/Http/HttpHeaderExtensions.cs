using System;
using System.Collections.Generic;
using System.Net.Http.Headers;

namespace System.Net.Http
{
	// Token: 0x0200004E RID: 78
	internal static class HttpHeaderExtensions
	{
		// Token: 0x0600028F RID: 655 RVA: 0x0000B208 File Offset: 0x00009408
		public static void CopyTo(this HttpContentHeaders fromHeaders, HttpContentHeaders toHeaders)
		{
			foreach (KeyValuePair<string, IEnumerable<string>> keyValuePair in fromHeaders)
			{
				toHeaders.TryAddWithoutValidation(keyValuePair.Key, keyValuePair.Value);
			}
		}
	}
}
