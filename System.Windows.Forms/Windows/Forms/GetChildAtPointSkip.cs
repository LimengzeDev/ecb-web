using System;

namespace System.Windows.Forms
{
	// Token: 0x0200025E RID: 606
	[Flags]
	public enum GetChildAtPointSkip
	{
		// Token: 0x04000FAF RID: 4015
		None = 0,
		// Token: 0x04000FB0 RID: 4016
		Invisible = 1,
		// Token: 0x04000FB1 RID: 4017
		Disabled = 2,
		// Token: 0x04000FB2 RID: 4018
		Transparent = 4
	}
}
