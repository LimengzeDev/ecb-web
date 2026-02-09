using System;
using NPOI.HSSF.UserModel;
using NPOI.SS.Formula.Udf;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula.Eval.Forked
{
	// Token: 0x020002EA RID: 746
	public class ForkedEvaluator
	{
		// Token: 0x06001C9A RID: 7322 RVA: 0x00064129 File Offset: 0x00062329
		private ForkedEvaluator(IEvaluationWorkbook masterWorkbook, IStabilityClassifier stabilityClassifier, UDFFinder udfFinder)
		{
			this._sewb = new ForkedEvaluationWorkbook(masterWorkbook);
			this._evaluator = new WorkbookEvaluator(this._sewb, stabilityClassifier, udfFinder);
		}

		// Token: 0x06001C9B RID: 7323 RVA: 0x00064150 File Offset: 0x00062350
		private static IEvaluationWorkbook CreateEvaluationWorkbook(IWorkbook wb)
		{
			if (wb is HSSFWorkbook)
			{
				return HSSFEvaluationWorkbook.Create((HSSFWorkbook)wb);
			}
			throw new ArgumentException("Unexpected workbook type (" + wb.GetType().Name + ")");
		}

		// Token: 0x06001C9C RID: 7324 RVA: 0x00064185 File Offset: 0x00062385
		public static ForkedEvaluator Create(IWorkbook wb, IStabilityClassifier stabilityClassifier)
		{
			return ForkedEvaluator.Create(wb, stabilityClassifier, null);
		}

		// Token: 0x06001C9D RID: 7325 RVA: 0x0006418F File Offset: 0x0006238F
		public static ForkedEvaluator Create(IWorkbook wb, IStabilityClassifier stabilityClassifier, UDFFinder udfFinder)
		{
			return new ForkedEvaluator(ForkedEvaluator.CreateEvaluationWorkbook(wb), stabilityClassifier, udfFinder);
		}

		// Token: 0x06001C9E RID: 7326 RVA: 0x000641A0 File Offset: 0x000623A0
		public void UpdateCell(string sheetName, int rowIndex, int columnIndex, ValueEval value)
		{
			ForkedEvaluationCell orCreateUpdatableCell = this._sewb.GetOrCreateUpdatableCell(sheetName, rowIndex, columnIndex);
			orCreateUpdatableCell.SetValue(value);
			this._evaluator.NotifyUpdateCell(orCreateUpdatableCell);
		}

		// Token: 0x06001C9F RID: 7327 RVA: 0x000641D0 File Offset: 0x000623D0
		public void CopyUpdatedCells(IWorkbook workbook)
		{
			this._sewb.CopyUpdatedCells(workbook);
		}

		// Token: 0x06001CA0 RID: 7328 RVA: 0x000641E0 File Offset: 0x000623E0
		public ValueEval Evaluate(string sheetName, int rowIndex, int columnIndex)
		{
			IEvaluationCell evaluationCell = this._sewb.GetEvaluationCell(sheetName, rowIndex, columnIndex);
			switch (evaluationCell.CellType)
			{
			case CellType.Numeric:
				return new NumberEval(evaluationCell.NumericCellValue);
			case CellType.String:
				return new StringEval(evaluationCell.StringCellValue);
			case CellType.Formula:
				return this._evaluator.Evaluate(evaluationCell);
			case CellType.Blank:
				return null;
			case CellType.Boolean:
				return BoolEval.ValueOf(evaluationCell.BooleanCellValue);
			case CellType.Error:
				return ErrorEval.ValueOf(evaluationCell.ErrorCellValue);
			default:
				throw new InvalidOperationException("Bad cell type (" + evaluationCell.CellType + ")");
			}
		}

		// Token: 0x06001CA1 RID: 7329 RVA: 0x00064284 File Offset: 0x00062484
		public static void SetupEnvironment(string[] workbookNames, ForkedEvaluator[] Evaluators)
		{
			WorkbookEvaluator[] array = new WorkbookEvaluator[Evaluators.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Evaluators[i]._evaluator;
			}
			CollaboratingWorkbooksEnvironment.Setup(workbookNames, array);
		}

		// Token: 0x0400104F RID: 4175
		private WorkbookEvaluator _evaluator;

		// Token: 0x04001050 RID: 4176
		private ForkedEvaluationWorkbook _sewb;
	}
}
