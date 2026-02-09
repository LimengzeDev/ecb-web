using System;

namespace System.Net
{
	// Token: 0x020001A5 RID: 421
	internal struct WriteHeadersCallbackState
	{
		// Token: 0x0600104A RID: 4170 RVA: 0x00057348 File Offset: 0x00055548
		internal WriteHeadersCallbackState(HttpWebRequest request, ConnectStream stream)
		{
			this.request = request;
			this.stream = stream;
		}

		// Token: 0x04001363 RID: 4963
		internal HttpWebRequest request;

		// Token: 0x04001364 RID: 4964
		internal ConnectStream stream;
	}
}
