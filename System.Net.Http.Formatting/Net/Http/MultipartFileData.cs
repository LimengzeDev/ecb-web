using System;
using System.Net.Http.Headers;
using System.Web.Http;

namespace System.Net.Http
{
	// Token: 0x02000014 RID: 20
	public class MultipartFileData
	{
		// Token: 0x0600007A RID: 122 RVA: 0x00004368 File Offset: 0x00002568
		public MultipartFileData(HttpContentHeaders headers, string localFileName)
		{
			if (headers == null)
			{
				throw Error.ArgumentNull("headers");
			}
			if (localFileName == null)
			{
				throw Error.ArgumentNull("localFileName");
			}
			this.Headers = headers;
			this.LocalFileName = localFileName;
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600007B RID: 123 RVA: 0x0000439A File Offset: 0x0000259A
		// (set) Token: 0x0600007C RID: 124 RVA: 0x000043A2 File Offset: 0x000025A2
		public HttpContentHeaders Headers { get; private set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600007D RID: 125 RVA: 0x000043AB File Offset: 0x000025AB
		// (set) Token: 0x0600007E RID: 126 RVA: 0x000043B3 File Offset: 0x000025B3
		public string LocalFileName { get; private set; }
	}
}
