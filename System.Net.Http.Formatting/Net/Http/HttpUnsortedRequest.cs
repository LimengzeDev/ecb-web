using System;
using System.Net.Http.Headers;

namespace System.Net.Http
{
	// Token: 0x02000059 RID: 89
	internal class HttpUnsortedRequest
	{
		// Token: 0x060002B4 RID: 692 RVA: 0x0000C751 File Offset: 0x0000A951
		public HttpUnsortedRequest()
		{
			this.HttpHeaders = new HttpUnsortedHeaders();
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x0000C764 File Offset: 0x0000A964
		// (set) Token: 0x060002B6 RID: 694 RVA: 0x0000C76C File Offset: 0x0000A96C
		public HttpMethod Method { get; set; }

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0000C775 File Offset: 0x0000A975
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x0000C77D File Offset: 0x0000A97D
		public string RequestUri { get; set; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x0000C786 File Offset: 0x0000A986
		// (set) Token: 0x060002BA RID: 698 RVA: 0x0000C78E File Offset: 0x0000A98E
		public Version Version { get; set; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060002BB RID: 699 RVA: 0x0000C797 File Offset: 0x0000A997
		// (set) Token: 0x060002BC RID: 700 RVA: 0x0000C79F File Offset: 0x0000A99F
		public HttpHeaders HttpHeaders { get; private set; }
	}
}
