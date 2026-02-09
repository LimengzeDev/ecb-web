using System;

namespace NPOI.SS.Formula
{
	// Token: 0x02000317 RID: 791
	public class BookSheetKey
	{
		// Token: 0x06001D3B RID: 7483 RVA: 0x0005364D File Offset: 0x0005184D
		public BookSheetKey(int bookIndex, int sheetIndex)
		{
			this._bookIndex = bookIndex;
			this._sheetIndex = sheetIndex;
		}

		// Token: 0x06001D3C RID: 7484 RVA: 0x00053663 File Offset: 0x00051863
		public override int GetHashCode()
		{
			return this._bookIndex * 17 + this._sheetIndex;
		}

		// Token: 0x06001D3D RID: 7485 RVA: 0x00053678 File Offset: 0x00051878
		public override bool Equals(object obj)
		{
			BookSheetKey bookSheetKey = (BookSheetKey)obj;
			return this._bookIndex == bookSheetKey._bookIndex && this._sheetIndex == bookSheetKey._sheetIndex;
		}

		// Token: 0x04000DEB RID: 3563
		private int _bookIndex;

		// Token: 0x04000DEC RID: 3564
		private int _sheetIndex;
	}
}
