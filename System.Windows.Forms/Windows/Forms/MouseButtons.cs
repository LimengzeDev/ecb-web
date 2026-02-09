using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x020002F1 RID: 753
	[Flags]
	[ComVisible(true)]
	public enum MouseButtons
	{
		// Token: 0x04001386 RID: 4998
		Left = 1048576,
		// Token: 0x04001387 RID: 4999
		None = 0,
		// Token: 0x04001388 RID: 5000
		Right = 2097152,
		// Token: 0x04001389 RID: 5001
		Middle = 4194304,
		// Token: 0x0400138A RID: 5002
		XButton1 = 8388608,
		// Token: 0x0400138B RID: 5003
		XButton2 = 16777216
	}
}
