using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.SS.Formula
{
	// Token: 0x02000348 RID: 840
	public class SheetRefEvaluator
	{
		// Token: 0x06001F98 RID: 8088 RVA: 0x0005B8C8 File Offset: 0x00059AC8
		public SheetRefEvaluator(WorkbookEvaluator bookEvaluator, EvaluationTracker tracker, int sheetIndex)
		{
			if (sheetIndex < 0)
			{
				throw new ArgumentException("Invalid sheetIndex: " + sheetIndex + ".");
			}
			this._bookEvaluator = bookEvaluator;
			this._tracker = tracker;
			this._sheetIndex = sheetIndex;
		}

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x06001F99 RID: 8089 RVA: 0x0005B904 File Offset: 0x00059B04
		public string SheetName
		{
			get
			{
				return this._bookEvaluator.GetSheetName(this._sheetIndex);
			}
		}

		// Token: 0x06001F9A RID: 8090 RVA: 0x0005B917 File Offset: 0x00059B17
		public ValueEval GetEvalForCell(int rowIndex, int columnIndex)
		{
			return this._bookEvaluator.EvaluateReference(this.Sheet, this._sheetIndex, rowIndex, columnIndex, this._tracker);
		}

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x06001F9B RID: 8091 RVA: 0x0005B938 File Offset: 0x00059B38
		private EvaluationSheet Sheet
		{
			get
			{
				if (this._sheet == null)
				{
					this._sheet = this._bookEvaluator.GetSheet(this._sheetIndex);
				}
				return this._sheet;
			}
		}

		// Token: 0x04000F3F RID: 3903
		private WorkbookEvaluator _bookEvaluator;

		// Token: 0x04000F40 RID: 3904
		private EvaluationTracker _tracker;

		// Token: 0x04000F41 RID: 3905
		private EvaluationSheet _sheet;

		// Token: 0x04000F42 RID: 3906
		private int _sheetIndex;
	}
}
