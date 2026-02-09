using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002C7 RID: 711
	internal struct MibIcmpStats
	{
		// Token: 0x040019CF RID: 6607
		internal uint messages;

		// Token: 0x040019D0 RID: 6608
		internal uint errors;

		// Token: 0x040019D1 RID: 6609
		internal uint destinationUnreachables;

		// Token: 0x040019D2 RID: 6610
		internal uint timeExceeds;

		// Token: 0x040019D3 RID: 6611
		internal uint parameterProblems;

		// Token: 0x040019D4 RID: 6612
		internal uint sourceQuenches;

		// Token: 0x040019D5 RID: 6613
		internal uint redirects;

		// Token: 0x040019D6 RID: 6614
		internal uint echoRequests;

		// Token: 0x040019D7 RID: 6615
		internal uint echoReplies;

		// Token: 0x040019D8 RID: 6616
		internal uint timestampRequests;

		// Token: 0x040019D9 RID: 6617
		internal uint timestampReplies;

		// Token: 0x040019DA RID: 6618
		internal uint addressMaskRequests;

		// Token: 0x040019DB RID: 6619
		internal uint addressMaskReplies;
	}
}
