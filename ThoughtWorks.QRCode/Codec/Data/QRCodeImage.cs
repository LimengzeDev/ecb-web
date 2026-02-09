using System;

namespace ThoughtWorks.QRCode.Codec.Data
{
	// Token: 0x0200000A RID: 10
	public interface QRCodeImage
	{
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600004B RID: 75
		int Width { get; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600004C RID: 76
		int Height { get; }

		// Token: 0x0600004D RID: 77
		int getPixel(int x, int y);
	}
}
