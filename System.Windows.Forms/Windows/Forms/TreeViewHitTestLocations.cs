using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x02000410 RID: 1040
	[Flags]
	[ComVisible(true)]
	public enum TreeViewHitTestLocations
	{
		// Token: 0x040026A8 RID: 9896
		None = 1,
		// Token: 0x040026A9 RID: 9897
		Image = 2,
		// Token: 0x040026AA RID: 9898
		Label = 4,
		// Token: 0x040026AB RID: 9899
		Indent = 8,
		// Token: 0x040026AC RID: 9900
		AboveClientArea = 256,
		// Token: 0x040026AD RID: 9901
		BelowClientArea = 512,
		// Token: 0x040026AE RID: 9902
		LeftOfClientArea = 2048,
		// Token: 0x040026AF RID: 9903
		RightOfClientArea = 1024,
		// Token: 0x040026B0 RID: 9904
		RightOfLabel = 32,
		// Token: 0x040026B1 RID: 9905
		StateImage = 64,
		// Token: 0x040026B2 RID: 9906
		PlusMinus = 16
	}
}
