using System;

namespace System.IO.Compression
{
	// Token: 0x0200042B RID: 1067
	internal interface IFileFormatReader
	{
		// Token: 0x06002803 RID: 10243
		bool ReadHeader(InputBuffer input);

		// Token: 0x06002804 RID: 10244
		bool ReadFooter(InputBuffer input);

		// Token: 0x06002805 RID: 10245
		void UpdateWithBytesRead(byte[] buffer, int offset, int bytesToCopy);

		// Token: 0x06002806 RID: 10246
		void Validate();
	}
}
