using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x0200034B RID: 843
	[ComVisible(true)]
	public enum ScrollEventType
	{
		// Token: 0x0400207F RID: 8319
		SmallDecrement,
		// Token: 0x04002080 RID: 8320
		SmallIncrement,
		// Token: 0x04002081 RID: 8321
		LargeDecrement,
		// Token: 0x04002082 RID: 8322
		LargeIncrement,
		// Token: 0x04002083 RID: 8323
		ThumbPosition,
		// Token: 0x04002084 RID: 8324
		ThumbTrack,
		// Token: 0x04002085 RID: 8325
		First,
		// Token: 0x04002086 RID: 8326
		Last,
		// Token: 0x04002087 RID: 8327
		EndScroll
	}
}
