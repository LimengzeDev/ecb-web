using System;

namespace NPOI.SS.Formula
{
	// Token: 0x020003D4 RID: 980
	public class ExternalSheetRange : ExternalSheet
	{
		// Token: 0x060026E2 RID: 9954 RVA: 0x0007CEDB File Offset: 0x0007B0DB
		public ExternalSheetRange(string workbookName, string firstSheetName, string lastSheetName) : base(workbookName, firstSheetName)
		{
			this._lastSheetName = lastSheetName;
		}

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x060026E3 RID: 9955 RVA: 0x0007CEEC File Offset: 0x0007B0EC
		public string FirstSheetName
		{
			get
			{
				return base.SheetName;
			}
		}

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x060026E4 RID: 9956 RVA: 0x0007CEF4 File Offset: 0x0007B0F4
		public string LastSheetName
		{
			get
			{
				return this._lastSheetName;
			}
		}

		// Token: 0x040012CE RID: 4814
		private string _lastSheetName;
	}
}
