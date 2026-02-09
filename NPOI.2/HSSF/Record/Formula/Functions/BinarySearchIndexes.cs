using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000267 RID: 615
	internal class BinarySearchIndexes
	{
		// Token: 0x06001661 RID: 5729 RVA: 0x0003CD75 File Offset: 0x0003AF75
		public BinarySearchIndexes(int highIx)
		{
			this._lowIx = -1;
			this._highIx = highIx;
		}

		// Token: 0x06001662 RID: 5730 RVA: 0x0003CD8C File Offset: 0x0003AF8C
		public int GetMidIx()
		{
			int num = this._highIx - this._lowIx;
			if (num < 2)
			{
				return -1;
			}
			return this._lowIx + num / 2;
		}

		// Token: 0x06001663 RID: 5731 RVA: 0x0003CDB7 File Offset: 0x0003AFB7
		public int GetLowIx()
		{
			return this._lowIx;
		}

		// Token: 0x06001664 RID: 5732 RVA: 0x0003CDBF File Offset: 0x0003AFBF
		public int GetHighIx()
		{
			return this._highIx;
		}

		// Token: 0x06001665 RID: 5733 RVA: 0x0003CDC7 File Offset: 0x0003AFC7
		public void narrowSearch(int midIx, bool IsLessThan)
		{
			if (IsLessThan)
			{
				this._highIx = midIx;
				return;
			}
			this._lowIx = midIx;
		}

		// Token: 0x040009ED RID: 2541
		private int _lowIx;

		// Token: 0x040009EE RID: 2542
		private int _highIx;
	}
}
