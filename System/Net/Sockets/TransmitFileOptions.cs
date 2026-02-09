using System;

namespace System.Net.Sockets
{
	// Token: 0x02000388 RID: 904
	[Flags]
	public enum TransmitFileOptions
	{
		// Token: 0x04001F2D RID: 7981
		UseDefaultWorkerThread = 0,
		// Token: 0x04001F2E RID: 7982
		Disconnect = 1,
		// Token: 0x04001F2F RID: 7983
		ReuseSocket = 2,
		// Token: 0x04001F30 RID: 7984
		WriteBehind = 4,
		// Token: 0x04001F31 RID: 7985
		UseSystemThread = 16,
		// Token: 0x04001F32 RID: 7986
		UseKernelApc = 32
	}
}
