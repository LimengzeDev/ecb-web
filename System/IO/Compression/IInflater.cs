using System;

namespace System.IO.Compression
{
	// Token: 0x0200041F RID: 1055
	internal interface IInflater : IDisposable
	{
		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x0600276D RID: 10093
		int AvailableOutput { get; }

		// Token: 0x0600276E RID: 10094
		int Inflate(byte[] bytes, int offset, int length);

		// Token: 0x0600276F RID: 10095
		bool Finished();

		// Token: 0x06002770 RID: 10096
		bool NeedsInput();

		// Token: 0x06002771 RID: 10097
		void SetInput(byte[] inputBytes, int offset, int length);
	}
}
