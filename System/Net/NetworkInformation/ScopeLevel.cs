using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002A3 RID: 675
	[__DynamicallyInvokable]
	public enum ScopeLevel
	{
		// Token: 0x040018B1 RID: 6321
		[__DynamicallyInvokable]
		None,
		// Token: 0x040018B2 RID: 6322
		[__DynamicallyInvokable]
		Interface,
		// Token: 0x040018B3 RID: 6323
		[__DynamicallyInvokable]
		Link,
		// Token: 0x040018B4 RID: 6324
		[__DynamicallyInvokable]
		Subnet,
		// Token: 0x040018B5 RID: 6325
		[__DynamicallyInvokable]
		Admin,
		// Token: 0x040018B6 RID: 6326
		[__DynamicallyInvokable]
		Site,
		// Token: 0x040018B7 RID: 6327
		[__DynamicallyInvokable]
		Organization = 8,
		// Token: 0x040018B8 RID: 6328
		[__DynamicallyInvokable]
		Global = 14
	}
}
