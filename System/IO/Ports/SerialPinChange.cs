using System;

namespace System.IO.Ports
{
	// Token: 0x0200040D RID: 1037
	public enum SerialPinChange
	{
		// Token: 0x040020E8 RID: 8424
		CtsChanged = 8,
		// Token: 0x040020E9 RID: 8425
		DsrChanged = 16,
		// Token: 0x040020EA RID: 8426
		CDChanged = 32,
		// Token: 0x040020EB RID: 8427
		Ring = 256,
		// Token: 0x040020EC RID: 8428
		Break = 64
	}
}
