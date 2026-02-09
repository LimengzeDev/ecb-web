using System;

namespace NPOI.SS.Formula
{
	// Token: 0x02000408 RID: 1032
	public class BookSheetKey
	{
		// Token: 0x06002806 RID: 10246 RVA: 0x000820F0 File Offset: 0x000802F0
		public BookSheetKey(int bookIndex, int sheetIndex)
		{
			this._bookIndex = bookIndex;
			this._sheetIndex = sheetIndex;
		}

		// Token: 0x06002807 RID: 10247 RVA: 0x00082106 File Offset: 0x00080306
		public override int GetHashCode()
		{
			return this._bookIndex * 17 + this._sheetIndex;
		}

		// Token: 0x06002808 RID: 10248 RVA: 0x00082118 File Offset: 0x00080318
		public override bool Equals(object obj)
		{
			BookSheetKey bookSheetKey = (BookSheetKey)obj;
			return this._bookIndex == bookSheetKey._bookIndex && this._sheetIndex == bookSheetKey._sheetIndex;
		}

		// Token: 0x04001335 RID: 4917
		private int _bookIndex;

		// Token: 0x04001336 RID: 4918
		private int _sheetIndex;
	}
}
