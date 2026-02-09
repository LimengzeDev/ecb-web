using System;

namespace System.Data.Common
{
	// Token: 0x02000326 RID: 806
	[Flags]
	public enum SupportedJoinOperators
	{
		// Token: 0x04001DBD RID: 7613
		None = 0,
		// Token: 0x04001DBE RID: 7614
		Inner = 1,
		// Token: 0x04001DBF RID: 7615
		LeftOuter = 2,
		// Token: 0x04001DC0 RID: 7616
		RightOuter = 4,
		// Token: 0x04001DC1 RID: 7617
		FullOuter = 8
	}
}
