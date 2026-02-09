using System;

namespace System.Net
{
	// Token: 0x020001A1 RID: 417
	internal struct TunnelStateObject
	{
		// Token: 0x06000FEA RID: 4074 RVA: 0x000535BF File Offset: 0x000517BF
		internal TunnelStateObject(HttpWebRequest r, Connection c)
		{
			this.Connection = c;
			this.OriginalRequest = r;
		}

		// Token: 0x04001318 RID: 4888
		internal Connection Connection;

		// Token: 0x04001319 RID: 4889
		internal HttpWebRequest OriginalRequest;
	}
}
