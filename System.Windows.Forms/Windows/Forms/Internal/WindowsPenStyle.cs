using System;

namespace System.Windows.Forms.Internal
{
	// Token: 0x020004FD RID: 1277
	[Flags]
	internal enum WindowsPenStyle
	{
		// Token: 0x0400361C RID: 13852
		Solid = 0,
		// Token: 0x0400361D RID: 13853
		Dash = 1,
		// Token: 0x0400361E RID: 13854
		Dot = 2,
		// Token: 0x0400361F RID: 13855
		DashDot = 3,
		// Token: 0x04003620 RID: 13856
		DashDotDot = 4,
		// Token: 0x04003621 RID: 13857
		Null = 5,
		// Token: 0x04003622 RID: 13858
		InsideFrame = 6,
		// Token: 0x04003623 RID: 13859
		UserStyle = 7,
		// Token: 0x04003624 RID: 13860
		Alternate = 8,
		// Token: 0x04003625 RID: 13861
		EndcapRound = 0,
		// Token: 0x04003626 RID: 13862
		EndcapSquare = 256,
		// Token: 0x04003627 RID: 13863
		EndcapFlat = 512,
		// Token: 0x04003628 RID: 13864
		JoinRound = 0,
		// Token: 0x04003629 RID: 13865
		JoinBevel = 4096,
		// Token: 0x0400362A RID: 13866
		JoinMiter = 8192,
		// Token: 0x0400362B RID: 13867
		Cosmetic = 0,
		// Token: 0x0400362C RID: 13868
		Geometric = 65536,
		// Token: 0x0400362D RID: 13869
		Default = 0
	}
}
