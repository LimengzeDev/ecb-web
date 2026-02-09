using System;
using System.ComponentModel;

namespace Ionic
{
	// Token: 0x0200000E RID: 14
	internal enum ComparisonOperator
	{
		// Token: 0x0400005D RID: 93
		[Description(">")]
		GreaterThan,
		// Token: 0x0400005E RID: 94
		[Description(">=")]
		GreaterThanOrEqualTo,
		// Token: 0x0400005F RID: 95
		[Description("<")]
		LesserThan,
		// Token: 0x04000060 RID: 96
		[Description("<=")]
		LesserThanOrEqualTo,
		// Token: 0x04000061 RID: 97
		[Description("=")]
		EqualTo,
		// Token: 0x04000062 RID: 98
		[Description("!=")]
		NotEqualTo
	}
}
