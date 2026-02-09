using System;

namespace NPOI.SS.Formula
{
	// Token: 0x020003D3 RID: 979
	public class ExternalSheet
	{
		// Token: 0x060026DF RID: 9951 RVA: 0x0007CEB5 File Offset: 0x0007B0B5
		public ExternalSheet(string workbookName, string sheetName)
		{
			this._workbookName = workbookName;
			this._sheetName = sheetName;
		}

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x060026E0 RID: 9952 RVA: 0x0007CECB File Offset: 0x0007B0CB
		public string WorkbookName
		{
			get
			{
				return this._workbookName;
			}
		}

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x060026E1 RID: 9953 RVA: 0x0007CED3 File Offset: 0x0007B0D3
		public string SheetName
		{
			get
			{
				return this._sheetName;
			}
		}

		// Token: 0x040012CC RID: 4812
		private string _workbookName;

		// Token: 0x040012CD RID: 4813
		private string _sheetName;
	}
}
