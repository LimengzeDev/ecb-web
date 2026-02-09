using System;
using System.ComponentModel;

namespace Microsoft.CSharp.RuntimeBinder
{
	// Token: 0x02000005 RID: 5
	[Flags]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public enum CSharpBinderFlags
	{
		// Token: 0x0400000A RID: 10
		None = 0,
		// Token: 0x0400000B RID: 11
		CheckedContext = 1,
		// Token: 0x0400000C RID: 12
		InvokeSimpleName = 2,
		// Token: 0x0400000D RID: 13
		InvokeSpecialName = 4,
		// Token: 0x0400000E RID: 14
		BinaryOperationLogical = 8,
		// Token: 0x0400000F RID: 15
		ConvertExplicit = 16,
		// Token: 0x04000010 RID: 16
		ConvertArrayIndex = 32,
		// Token: 0x04000011 RID: 17
		ResultIndexed = 64,
		// Token: 0x04000012 RID: 18
		ValueFromCompoundAssignment = 128,
		// Token: 0x04000013 RID: 19
		ResultDiscarded = 256
	}
}
