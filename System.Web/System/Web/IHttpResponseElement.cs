using System;

namespace System.Web
{
	// Token: 0x020000C1 RID: 193
	internal interface IHttpResponseElement
	{
		// Token: 0x06000D5B RID: 3419
		long GetSize();

		// Token: 0x06000D5C RID: 3420
		byte[] GetBytes();

		// Token: 0x06000D5D RID: 3421
		void Send(HttpWorkerRequest wr);
	}
}
