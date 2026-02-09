using System;

namespace NPOI.SS.Formula
{
	// Token: 0x020003E0 RID: 992
	public class ExternalSheet
	{
		// Token: 0x060023EF RID: 9199 RVA: 0x0006C112 File Offset: 0x0006A312
		public ExternalSheet(string workbookName, string sheetName)
		{
			this._workbookName = workbookName;
			this._sheetName = sheetName;
		}

		// Token: 0x060023F0 RID: 9200 RVA: 0x0006C128 File Offset: 0x0006A328
		public string GetWorkbookName()
		{
			return this._workbookName;
		}

		// Token: 0x060023F1 RID: 9201 RVA: 0x0006C130 File Offset: 0x0006A330
		public string GetSheetName()
		{
			return this._sheetName;
		}

		// Token: 0x040010F7 RID: 4343
		private string _workbookName;

		// Token: 0x040010F8 RID: 4344
		private string _sheetName;
	}
}
