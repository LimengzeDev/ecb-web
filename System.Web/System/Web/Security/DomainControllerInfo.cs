using System;
using System.Runtime.InteropServices;

namespace System.Web.Security
{
	// Token: 0x020005C9 RID: 1481
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal sealed class DomainControllerInfo
	{
		// Token: 0x04002878 RID: 10360
		public string DomainControllerName;

		// Token: 0x04002879 RID: 10361
		public string DomainControllerAddress;

		// Token: 0x0400287A RID: 10362
		public int DomainControllerAddressType;

		// Token: 0x0400287B RID: 10363
		public Guid DomainGuid;

		// Token: 0x0400287C RID: 10364
		public string DomainName;

		// Token: 0x0400287D RID: 10365
		public string DnsForestName;

		// Token: 0x0400287E RID: 10366
		public int Flags;

		// Token: 0x0400287F RID: 10367
		public string DcSiteName;

		// Token: 0x04002880 RID: 10368
		public string ClientSiteName;
	}
}
