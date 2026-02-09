using System;
using System.ComponentModel;

namespace System.Diagnostics
{
	// Token: 0x020004A2 RID: 1186
	[Flags]
	public enum SourceLevels
	{
		// Token: 0x04002688 RID: 9864
		Off = 0,
		// Token: 0x04002689 RID: 9865
		Critical = 1,
		// Token: 0x0400268A RID: 9866
		Error = 3,
		// Token: 0x0400268B RID: 9867
		Warning = 7,
		// Token: 0x0400268C RID: 9868
		Information = 15,
		// Token: 0x0400268D RID: 9869
		Verbose = 31,
		// Token: 0x0400268E RID: 9870
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		ActivityTracing = 65280,
		// Token: 0x0400268F RID: 9871
		All = -1
	}
}
