using System;
using System.Runtime.InteropServices;

namespace System.ComponentModel.Design
{
	// Token: 0x02000600 RID: 1536
	[ComVisible(true)]
	public enum ViewTechnology
	{
		// Token: 0x04002B4D RID: 11085
		[Obsolete("This value has been deprecated. Use ViewTechnology.Default instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		Passthrough,
		// Token: 0x04002B4E RID: 11086
		[Obsolete("This value has been deprecated. Use ViewTechnology.Default instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		WindowsForms,
		// Token: 0x04002B4F RID: 11087
		Default
	}
}
