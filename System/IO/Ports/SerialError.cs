using System;

namespace System.IO.Ports
{
	// Token: 0x0200040A RID: 1034
	public enum SerialError
	{
		// Token: 0x040020E1 RID: 8417
		TXFull = 256,
		// Token: 0x040020E2 RID: 8418
		RXOver = 1,
		// Token: 0x040020E3 RID: 8419
		Overrun,
		// Token: 0x040020E4 RID: 8420
		RXParity = 4,
		// Token: 0x040020E5 RID: 8421
		Frame = 8
	}
}
