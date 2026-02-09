using System;

namespace NPOI.POIFS.Common
{
	// Token: 0x020002D7 RID: 727
	public class POIFSBigBlockSize
	{
		// Token: 0x06001C23 RID: 7203 RVA: 0x000630AF File Offset: 0x000612AF
		internal POIFSBigBlockSize(int bigBlockSize, short headerValue)
		{
			this.bigBlockSize = bigBlockSize;
			this.headerValue = headerValue;
		}

		// Token: 0x06001C24 RID: 7204 RVA: 0x000630C5 File Offset: 0x000612C5
		public int GetBigBlockSize()
		{
			return this.bigBlockSize;
		}

		// Token: 0x06001C25 RID: 7205 RVA: 0x000630CD File Offset: 0x000612CD
		public short GetHeaderValue()
		{
			return this.headerValue;
		}

		// Token: 0x06001C26 RID: 7206 RVA: 0x000630D5 File Offset: 0x000612D5
		public int GetPropertiesPerBlock()
		{
			return this.bigBlockSize / 128;
		}

		// Token: 0x06001C27 RID: 7207 RVA: 0x000630E3 File Offset: 0x000612E3
		public int GetBATEntriesPerBlock()
		{
			return this.bigBlockSize / 4;
		}

		// Token: 0x06001C28 RID: 7208 RVA: 0x000630ED File Offset: 0x000612ED
		public int GetXBATEntriesPerBlock()
		{
			return this.GetBATEntriesPerBlock() - 1;
		}

		// Token: 0x06001C29 RID: 7209 RVA: 0x000630F7 File Offset: 0x000612F7
		public int GetNextXBATChainOffset()
		{
			return this.GetXBATEntriesPerBlock() * 4;
		}

		// Token: 0x04001023 RID: 4131
		private int bigBlockSize;

		// Token: 0x04001024 RID: 4132
		private short headerValue;
	}
}
