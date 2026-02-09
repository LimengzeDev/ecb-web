using System;
using System.Net.Http.Headers;

namespace System.Net.Http
{
	// Token: 0x0200005A RID: 90
	internal class HttpUnsortedResponse
	{
		// Token: 0x060002BD RID: 701 RVA: 0x0000C7A8 File Offset: 0x0000A9A8
		public HttpUnsortedResponse()
		{
			this.HttpHeaders = new HttpUnsortedHeaders();
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060002BE RID: 702 RVA: 0x0000C7BB File Offset: 0x0000A9BB
		// (set) Token: 0x060002BF RID: 703 RVA: 0x0000C7C3 File Offset: 0x0000A9C3
		public Version Version { get; set; }

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x0000C7CC File Offset: 0x0000A9CC
		// (set) Token: 0x060002C1 RID: 705 RVA: 0x0000C7D4 File Offset: 0x0000A9D4
		public HttpStatusCode StatusCode { get; set; }

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x0000C7DD File Offset: 0x0000A9DD
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x0000C7E5 File Offset: 0x0000A9E5
		public string ReasonPhrase { get; set; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x0000C7EE File Offset: 0x0000A9EE
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x0000C7F6 File Offset: 0x0000A9F6
		public HttpHeaders HttpHeaders { get; private set; }
	}
}
