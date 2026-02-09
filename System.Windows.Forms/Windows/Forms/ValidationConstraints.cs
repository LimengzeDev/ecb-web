using System;

namespace System.Windows.Forms
{
	// Token: 0x0200041F RID: 1055
	[Flags]
	public enum ValidationConstraints
	{
		// Token: 0x040026E4 RID: 9956
		None = 0,
		// Token: 0x040026E5 RID: 9957
		Selectable = 1,
		// Token: 0x040026E6 RID: 9958
		Enabled = 2,
		// Token: 0x040026E7 RID: 9959
		Visible = 4,
		// Token: 0x040026E8 RID: 9960
		TabStop = 8,
		// Token: 0x040026E9 RID: 9961
		ImmediateChildren = 16
	}
}
