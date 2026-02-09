using System;

namespace System.Net
{
	// Token: 0x0200019F RID: 415
	internal enum WebParseErrorCode
	{
		// Token: 0x0400130F RID: 4879
		Generic,
		// Token: 0x04001310 RID: 4880
		InvalidHeaderName,
		// Token: 0x04001311 RID: 4881
		InvalidContentLength,
		// Token: 0x04001312 RID: 4882
		IncompleteHeaderLine,
		// Token: 0x04001313 RID: 4883
		CrLfError,
		// Token: 0x04001314 RID: 4884
		InvalidChunkFormat,
		// Token: 0x04001315 RID: 4885
		UnexpectedServerResponse
	}
}
