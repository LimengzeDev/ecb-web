using System;
using NPOI.SS.Formula;
using NPOI.SS.UserModel;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x0200005B RID: 91
	public class XSSFEvaluationSheet : IEvaluationSheet
	{
		// Token: 0x060005D1 RID: 1489 RVA: 0x00017132 File Offset: 0x00015332
		public XSSFEvaluationSheet(ISheet sheet)
		{
			this._xs = (XSSFSheet)sheet;
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00017146 File Offset: 0x00015346
		public XSSFSheet GetXSSFSheet()
		{
			return this._xs;
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00017150 File Offset: 0x00015350
		public IEvaluationCell GetCell(int rowIndex, int columnIndex)
		{
			IRow row = this._xs.GetRow(rowIndex);
			if (row == null)
			{
				return null;
			}
			ICell cell = row.GetCell(columnIndex);
			if (cell == null)
			{
				return null;
			}
			return new XSSFEvaluationCell(cell, this);
		}

		// Token: 0x04000154 RID: 340
		private XSSFSheet _xs;
	}
}
