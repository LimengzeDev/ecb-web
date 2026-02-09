using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000469 RID: 1129
	internal class BinarySearchIndexes
	{
		// Token: 0x06002948 RID: 10568 RVA: 0x00085D6D File Offset: 0x00083F6D
		public BinarySearchIndexes(int highIx)
		{
			this._lowIx = -1;
			this._highIx = highIx;
		}

		// Token: 0x06002949 RID: 10569 RVA: 0x00085D84 File Offset: 0x00083F84
		public int GetMidIx()
		{
			int num = this._highIx - this._lowIx;
			if (num < 2)
			{
				return -1;
			}
			return this._lowIx + num / 2;
		}

		// Token: 0x0600294A RID: 10570 RVA: 0x00085DAF File Offset: 0x00083FAF
		public int GetLowIx()
		{
			return this._lowIx;
		}

		// Token: 0x0600294B RID: 10571 RVA: 0x00085DB7 File Offset: 0x00083FB7
		public int GetHighIx()
		{
			return this._highIx;
		}

		// Token: 0x0600294C RID: 10572 RVA: 0x00085DBF File Offset: 0x00083FBF
		public void NarrowSearch(int midIx, bool isLessThan)
		{
			if (isLessThan)
			{
				this._highIx = midIx;
				return;
			}
			this._lowIx = midIx;
		}

		// Token: 0x040013A3 RID: 5027
		private int _lowIx;

		// Token: 0x040013A4 RID: 5028
		private int _highIx;
	}
}
