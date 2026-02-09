using System;

namespace System.Net
{
	// Token: 0x0200019C RID: 412
	internal enum DataParseStatus
	{
		// Token: 0x040012FF RID: 4863
		NeedMoreData,
		// Token: 0x04001300 RID: 4864
		ContinueParsing,
		// Token: 0x04001301 RID: 4865
		Done,
		// Token: 0x04001302 RID: 4866
		Invalid,
		// Token: 0x04001303 RID: 4867
		DataTooBig
	}
}
