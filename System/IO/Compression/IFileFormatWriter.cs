using System;

namespace System.IO.Compression
{
	// Token: 0x0200042A RID: 1066
	internal interface IFileFormatWriter
	{
		// Token: 0x06002800 RID: 10240
		byte[] GetHeader();

		// Token: 0x06002801 RID: 10241
		void UpdateWithBytesRead(byte[] buffer, int offset, int bytesToCopy);

		// Token: 0x06002802 RID: 10242
		byte[] GetFooter();
	}
}
