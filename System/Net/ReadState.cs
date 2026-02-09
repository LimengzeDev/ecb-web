using System;

namespace System.Net
{
	// Token: 0x0200019B RID: 411
	internal enum ReadState
	{
		// Token: 0x040012FA RID: 4858
		Start,
		// Token: 0x040012FB RID: 4859
		StatusLine,
		// Token: 0x040012FC RID: 4860
		Headers,
		// Token: 0x040012FD RID: 4861
		Data
	}
}
