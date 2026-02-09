using System;

namespace System.Windows.Forms
{
	// Token: 0x02000131 RID: 305
	[Flags]
	public enum BoundsSpecified
	{
		// Token: 0x0400066C RID: 1644
		X = 1,
		// Token: 0x0400066D RID: 1645
		Y = 2,
		// Token: 0x0400066E RID: 1646
		Width = 4,
		// Token: 0x0400066F RID: 1647
		Height = 8,
		// Token: 0x04000670 RID: 1648
		Location = 3,
		// Token: 0x04000671 RID: 1649
		Size = 12,
		// Token: 0x04000672 RID: 1650
		All = 15,
		// Token: 0x04000673 RID: 1651
		None = 0
	}
}
