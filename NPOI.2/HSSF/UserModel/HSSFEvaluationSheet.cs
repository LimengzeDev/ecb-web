using System;
using NPOI.SS.Formula;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020003E3 RID: 995
	public class HSSFEvaluationSheet : EvaluationSheet
	{
		// Token: 0x06002409 RID: 9225 RVA: 0x0006C46D File Offset: 0x0006A66D
		public HSSFEvaluationSheet(HSSFSheet hs)
		{
			this._hs = hs;
		}

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x0600240A RID: 9226 RVA: 0x0006C47C File Offset: 0x0006A67C
		public HSSFSheet HSSFSheet
		{
			get
			{
				return this._hs;
			}
		}

		// Token: 0x0600240B RID: 9227 RVA: 0x0006C484 File Offset: 0x0006A684
		public EvaluationCell GetCell(int rowIndex, int columnIndex)
		{
			HSSFRow hssfrow = (HSSFRow)this._hs.GetRow(rowIndex);
			if (hssfrow == null)
			{
				return null;
			}
			Cell cell = (HSSFCell)hssfrow.GetCell(columnIndex);
			if (cell == null)
			{
				return null;
			}
			return new HSSFEvaluationCell(cell, this);
		}

		// Token: 0x04001100 RID: 4352
		private HSSFSheet _hs;
	}
}
