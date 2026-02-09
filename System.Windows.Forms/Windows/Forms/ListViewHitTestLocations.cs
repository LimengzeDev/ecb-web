using System;

namespace System.Windows.Forms
{
	// Token: 0x020002CA RID: 714
	[Flags]
	public enum ListViewHitTestLocations
	{
		// Token: 0x04001266 RID: 4710
		None = 1,
		// Token: 0x04001267 RID: 4711
		AboveClientArea = 256,
		// Token: 0x04001268 RID: 4712
		BelowClientArea = 16,
		// Token: 0x04001269 RID: 4713
		LeftOfClientArea = 64,
		// Token: 0x0400126A RID: 4714
		RightOfClientArea = 32,
		// Token: 0x0400126B RID: 4715
		Image = 2,
		// Token: 0x0400126C RID: 4716
		StateImage = 512,
		// Token: 0x0400126D RID: 4717
		Label = 4
	}
}
