using System;
using NPOI.SS.Formula;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200035B RID: 859
	public class HSSFEvaluationSheet : IEvaluationSheet
	{
		// Token: 0x06002186 RID: 8582 RVA: 0x000712BD File Offset: 0x0006F4BD
		public HSSFEvaluationSheet(HSSFSheet hs)
		{
			this._hs = hs;
		}

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x06002187 RID: 8583 RVA: 0x000712CC File Offset: 0x0006F4CC
		public HSSFSheet HSSFSheet
		{
			get
			{
				return this._hs;
			}
		}

		// Token: 0x06002188 RID: 8584 RVA: 0x000712D4 File Offset: 0x0006F4D4
		public IEvaluationCell GetCell(int rowIndex, int columnIndex)
		{
			HSSFRow hssfrow = (HSSFRow)this._hs.GetRow(rowIndex);
			if (hssfrow == null)
			{
				return null;
			}
			ICell cell = (HSSFCell)hssfrow.GetCell(columnIndex);
			if (cell == null)
			{
				return null;
			}
			return new HSSFEvaluationCell(cell, this);
		}

		// Token: 0x040011A0 RID: 4512
		private HSSFSheet _hs;
	}
}
