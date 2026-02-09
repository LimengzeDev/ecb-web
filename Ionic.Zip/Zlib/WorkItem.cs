using System;

namespace Ionic.Zlib
{
	// Token: 0x0200003D RID: 61
	internal class WorkItem
	{
		// Token: 0x06000330 RID: 816 RVA: 0x00012AE0 File Offset: 0x00010CE0
		public WorkItem(int size, CompressionLevel compressLevel, CompressionStrategy strategy)
		{
			this.buffer = new byte[size];
			int num = size + (size / 32768 + 1) * 5 * 2;
			this.compressed = new byte[num];
			this.status = 0;
			this.compressor = new ZlibCodec();
			this.compressor.InitializeDeflate(compressLevel, false);
			this.compressor.OutputBuffer = this.compressed;
			this.compressor.InputBuffer = this.buffer;
		}

		// Token: 0x04000186 RID: 390
		public byte[] buffer;

		// Token: 0x04000187 RID: 391
		public byte[] compressed;

		// Token: 0x04000188 RID: 392
		public int status;

		// Token: 0x04000189 RID: 393
		public int crc;

		// Token: 0x0400018A RID: 394
		public int index;

		// Token: 0x0400018B RID: 395
		public int inputBytesAvailable;

		// Token: 0x0400018C RID: 396
		public int compressedBytesAvailable;

		// Token: 0x0400018D RID: 397
		public ZlibCodec compressor;

		// Token: 0x0200005F RID: 95
		internal enum Status
		{
			// Token: 0x040002EC RID: 748
			None,
			// Token: 0x040002ED RID: 749
			Filling,
			// Token: 0x040002EE RID: 750
			Filled,
			// Token: 0x040002EF RID: 751
			Compressing,
			// Token: 0x040002F0 RID: 752
			Compressed,
			// Token: 0x040002F1 RID: 753
			Writing,
			// Token: 0x040002F2 RID: 754
			Done
		}
	}
}
