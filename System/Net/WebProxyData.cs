using System;
using System.Collections;

namespace System.Net
{
	// Token: 0x02000188 RID: 392
	internal class WebProxyData
	{
		// Token: 0x04001266 RID: 4710
		internal bool bypassOnLocal;

		// Token: 0x04001267 RID: 4711
		internal bool automaticallyDetectSettings;

		// Token: 0x04001268 RID: 4712
		internal Uri proxyAddress;

		// Token: 0x04001269 RID: 4713
		internal Hashtable proxyHostAddresses;

		// Token: 0x0400126A RID: 4714
		internal Uri scriptLocation;

		// Token: 0x0400126B RID: 4715
		internal ArrayList bypassList;
	}
}
