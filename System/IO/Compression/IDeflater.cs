using System;

namespace System.IO.Compression
{
	// Token: 0x0200041E RID: 1054
	internal interface IDeflater : IDisposable
	{
		// Token: 0x06002769 RID: 10089
		bool NeedsInput();

		// Token: 0x0600276A RID: 10090
		void SetInput(byte[] inputBuffer, int startIndex, int count);

		// Token: 0x0600276B RID: 10091
		int GetDeflateOutput(byte[] outputBuffer);

		// Token: 0x0600276C RID: 10092
		bool Finish(byte[] outputBuffer, out int bytesRead);
	}
}
