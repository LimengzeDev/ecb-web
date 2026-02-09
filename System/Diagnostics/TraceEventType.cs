using System;
using System.ComponentModel;

namespace System.Diagnostics
{
	// Token: 0x020004AD RID: 1197
	public enum TraceEventType
	{
		// Token: 0x040026B3 RID: 9907
		Critical = 1,
		// Token: 0x040026B4 RID: 9908
		Error,
		// Token: 0x040026B5 RID: 9909
		Warning = 4,
		// Token: 0x040026B6 RID: 9910
		Information = 8,
		// Token: 0x040026B7 RID: 9911
		Verbose = 16,
		// Token: 0x040026B8 RID: 9912
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		Start = 256,
		// Token: 0x040026B9 RID: 9913
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		Stop = 512,
		// Token: 0x040026BA RID: 9914
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		Suspend = 1024,
		// Token: 0x040026BB RID: 9915
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		Resume = 2048,
		// Token: 0x040026BC RID: 9916
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		Transfer = 4096
	}
}
