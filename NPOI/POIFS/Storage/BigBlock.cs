using System;
using System.IO;
using NPOI.POIFS.Common;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000321 RID: 801
	public abstract class BigBlock : BlockWritable
	{
		// Token: 0x06001E4E RID: 7758 RVA: 0x0006948E File Offset: 0x0006768E
		protected BigBlock()
		{
		}

		// Token: 0x06001E4F RID: 7759 RVA: 0x00069496 File Offset: 0x00067696
		protected BigBlock(POIFSBigBlockSize bigBlockSize)
		{
			this.bigBlockSize = bigBlockSize;
		}

		// Token: 0x06001E50 RID: 7760 RVA: 0x000694A5 File Offset: 0x000676A5
		protected void WriteData(Stream stream, byte[] data)
		{
			stream.Write(data, 0, data.Length);
		}

		// Token: 0x06001E51 RID: 7761 RVA: 0x000694B2 File Offset: 0x000676B2
		public void WriteBlocks(Stream stream)
		{
			this.WriteData(stream);
		}

		// Token: 0x06001E52 RID: 7762
		public abstract void WriteData(Stream stream);

		// Token: 0x040010FC RID: 4348
		protected POIFSBigBlockSize bigBlockSize;
	}
}
