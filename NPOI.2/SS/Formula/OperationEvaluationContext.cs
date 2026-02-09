using System;
using NPOI.HSSF.Record.Formula.Eval;
using NPOI.HSSF.Record.Formula.Functions;
using NPOI.SS.Util;

namespace NPOI.SS.Formula
{
	// Token: 0x02000316 RID: 790
	public class OperationEvaluationContext
	{
		// Token: 0x06001D29 RID: 7465 RVA: 0x00053217 File Offset: 0x00051417
		public OperationEvaluationContext(WorkbookEvaluator bookEvaluator, EvaluationWorkbook workbook, int sheetIndex, int srcRowNum, int srcColNum, EvaluationTracker tracker)
		{
			this._bookEvaluator = bookEvaluator;
			this._workbook = workbook;
			this._sheetIndex = sheetIndex;
			this._rowIndex = srcRowNum;
			this._columnIndex = srcColNum;
			this._tracker = tracker;
		}

		// Token: 0x06001D2A RID: 7466 RVA: 0x0005324C File Offset: 0x0005144C
		public EvaluationWorkbook GetWorkbook()
		{
			return this._workbook;
		}

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06001D2B RID: 7467 RVA: 0x00053254 File Offset: 0x00051454
		public int RowIndex
		{
			get
			{
				return this._rowIndex;
			}
		}

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06001D2C RID: 7468 RVA: 0x0005325C File Offset: 0x0005145C
		public int ColumnIndex
		{
			get
			{
				return this._columnIndex;
			}
		}

		// Token: 0x06001D2D RID: 7469 RVA: 0x00053264 File Offset: 0x00051464
		private SheetRefEvaluator CreateExternSheetRefEvaluator(ExternSheetReferenceToken ptg)
		{
			return this.CreateExternSheetRefEvaluator(ptg.ExternSheetIndex);
		}

		// Token: 0x06001D2E RID: 7470 RVA: 0x00053274 File Offset: 0x00051474
		private SheetRefEvaluator CreateExternSheetRefEvaluator(int externSheetIndex)
		{
			ExternalSheet externalSheet = this._workbook.GetExternalSheet(externSheetIndex);
			int num;
			WorkbookEvaluator workbookEvaluator;
			if (externalSheet == null)
			{
				num = this._workbook.ConvertFromExternSheetIndex(externSheetIndex);
				workbookEvaluator = this._bookEvaluator;
			}
			else
			{
				string workbookName = externalSheet.GetWorkbookName();
				try
				{
					workbookEvaluator = this._bookEvaluator.GetOtherWorkbookEvaluator(workbookName);
				}
				catch (WorkbookNotFoundException)
				{
					throw;
				}
				num = workbookEvaluator.GetSheetIndex(externalSheet.GetSheetName());
				if (num < 0)
				{
					throw new Exception(string.Concat(new string[]
					{
						"Invalid sheet name '",
						externalSheet.GetSheetName(),
						"' in bool '",
						workbookName,
						"'."
					}));
				}
			}
			return new SheetRefEvaluator(workbookEvaluator, this._tracker, num);
		}

		// Token: 0x06001D2F RID: 7471 RVA: 0x00053330 File Offset: 0x00051530
		private SheetRefEvaluator CreateExternSheetRefEvaluator(string workbookName, string sheetName)
		{
			WorkbookEvaluator workbookEvaluator;
			if (workbookName == null)
			{
				workbookEvaluator = this._bookEvaluator;
			}
			else
			{
				if (sheetName == null)
				{
					throw new ArgumentException("sheetName must not be null if workbookName is provided");
				}
				try
				{
					workbookEvaluator = this._bookEvaluator.GetOtherWorkbookEvaluator(workbookName);
				}
				catch (WorkbookNotFoundException)
				{
					return null;
				}
			}
			int num = (sheetName == null) ? this._sheetIndex : workbookEvaluator.GetSheetIndex(sheetName);
			if (num < 0)
			{
				return null;
			}
			return new SheetRefEvaluator(workbookEvaluator, this._tracker, num);
		}

		// Token: 0x06001D30 RID: 7472 RVA: 0x000533A4 File Offset: 0x000515A4
		public SheetRefEvaluator GetRefEvaluatorForCurrentSheet()
		{
			return new SheetRefEvaluator(this._bookEvaluator, this._tracker, this._sheetIndex);
		}

		// Token: 0x06001D31 RID: 7473 RVA: 0x000533C0 File Offset: 0x000515C0
		public ValueEval GetDynamicReference(string workbookName, string sheetName, string refStrPart1, string refStrPart2, bool isA1Style)
		{
			if (!isA1Style)
			{
				throw new Exception("R1C1 style not supported yet");
			}
			SheetRefEvaluator sheetRefEvaluator = this.CreateExternSheetRefEvaluator(workbookName, sheetName);
			if (sheetRefEvaluator == null)
			{
				return ErrorEval.REF_INVALID;
			}
			SpreadsheetVersion spreadsheetVersion = ((FormulaParsingWorkbook)this._workbook).GetSpreadsheetVersion();
			NameType nameType = OperationEvaluationContext.ClassifyCellReference(refStrPart1, spreadsheetVersion);
			NameType nameType2 = nameType;
			if (nameType2 == NameType.BAD_CELL_OR_NAMED_RANGE)
			{
				return ErrorEval.REF_INVALID;
			}
			if (nameType2 == NameType.NAMED_RANGE)
			{
				throw new Exception("Cannot Evaluate '" + refStrPart1 + "'. Indirect Evaluation of defined names not supported yet");
			}
			if (refStrPart2 == null)
			{
				switch (nameType)
				{
				case NameType.CELL:
				{
					CellReference cellReference = new CellReference(refStrPart1);
					return new LazyRefEval(cellReference.Row, (int)cellReference.Col, sheetRefEvaluator);
				}
				case NameType.COLUMN:
				case NameType.ROW:
					return ErrorEval.REF_INVALID;
				}
				throw new InvalidOperationException("Unexpected reference classification of '" + refStrPart1 + "'.");
			}
			NameType nameType3 = OperationEvaluationContext.ClassifyCellReference(refStrPart1, spreadsheetVersion);
			NameType nameType4 = nameType3;
			if (nameType4 == NameType.BAD_CELL_OR_NAMED_RANGE)
			{
				return ErrorEval.REF_INVALID;
			}
			if (nameType4 == NameType.NAMED_RANGE)
			{
				throw new Exception("Cannot Evaluate '" + refStrPart1 + "'. Indirect Evaluation of defined names not supported yet");
			}
			if (nameType3 != nameType)
			{
				return ErrorEval.REF_INVALID;
			}
			int firstRowIndex;
			int firstColumnIndex;
			int lastRowIndex;
			int lastColumnIndex;
			switch (nameType)
			{
			case NameType.CELL:
			{
				CellReference cellReference2 = new CellReference(refStrPart1);
				firstRowIndex = cellReference2.Row;
				firstColumnIndex = (int)cellReference2.Col;
				cellReference2 = new CellReference(refStrPart2);
				lastRowIndex = cellReference2.Row;
				lastColumnIndex = (int)cellReference2.Col;
				goto IL_1A4;
			}
			case NameType.COLUMN:
				firstRowIndex = 0;
				lastRowIndex = spreadsheetVersion.LastRowIndex;
				firstColumnIndex = OperationEvaluationContext.ParseColRef(refStrPart1);
				lastColumnIndex = OperationEvaluationContext.ParseColRef(refStrPart2);
				goto IL_1A4;
			case NameType.ROW:
				firstColumnIndex = 0;
				lastColumnIndex = spreadsheetVersion.LastColumnIndex;
				firstRowIndex = OperationEvaluationContext.ParseRowRef(refStrPart1);
				lastRowIndex = OperationEvaluationContext.ParseRowRef(refStrPart2);
				goto IL_1A4;
			}
			throw new InvalidOperationException("Unexpected reference classification of '" + refStrPart1 + "'.");
			IL_1A4:
			return new LazyAreaEval(firstRowIndex, firstColumnIndex, lastRowIndex, lastColumnIndex, sheetRefEvaluator);
		}

		// Token: 0x06001D32 RID: 7474 RVA: 0x0005357F File Offset: 0x0005177F
		private static int ParseRowRef(string refStrPart)
		{
			return CellReference.ConvertColStringToIndex(refStrPart);
		}

		// Token: 0x06001D33 RID: 7475 RVA: 0x00053587 File Offset: 0x00051787
		private static int ParseColRef(string refStrPart)
		{
			return int.Parse(refStrPart) - 1;
		}

		// Token: 0x06001D34 RID: 7476 RVA: 0x00053594 File Offset: 0x00051794
		private static NameType ClassifyCellReference(string str, SpreadsheetVersion ssVersion)
		{
			int length = str.Length;
			if (length < 1)
			{
				return NameType.BAD_CELL_OR_NAMED_RANGE;
			}
			return CellReference.ClassifyCellReference(str, ssVersion);
		}

		// Token: 0x06001D35 RID: 7477 RVA: 0x000535B5 File Offset: 0x000517B5
		public FreeRefFunction FindUserDefinedFunction(string functionName)
		{
			return this._bookEvaluator.FindUserDefinedFunction(functionName);
		}

		// Token: 0x06001D36 RID: 7478 RVA: 0x000535C4 File Offset: 0x000517C4
		public ValueEval GetRefEval(int rowIndex, int columnIndex)
		{
			SheetRefEvaluator refEvaluatorForCurrentSheet = this.GetRefEvaluatorForCurrentSheet();
			return new LazyRefEval(rowIndex, columnIndex, refEvaluatorForCurrentSheet);
		}

		// Token: 0x06001D37 RID: 7479 RVA: 0x000535E0 File Offset: 0x000517E0
		public ValueEval GetRef3DEval(int rowIndex, int columnIndex, int extSheetIndex)
		{
			SheetRefEvaluator sre = this.CreateExternSheetRefEvaluator(extSheetIndex);
			return new LazyRefEval(rowIndex, columnIndex, sre);
		}

		// Token: 0x06001D38 RID: 7480 RVA: 0x00053600 File Offset: 0x00051800
		public ValueEval GetAreaEval(int firstRowIndex, int firstColumnIndex, int lastRowIndex, int lastColumnIndex)
		{
			SheetRefEvaluator refEvaluatorForCurrentSheet = this.GetRefEvaluatorForCurrentSheet();
			return new LazyAreaEval(firstRowIndex, firstColumnIndex, lastRowIndex, lastColumnIndex, refEvaluatorForCurrentSheet);
		}

		// Token: 0x06001D39 RID: 7481 RVA: 0x00053620 File Offset: 0x00051820
		public ValueEval GetArea3DEval(int firstRowIndex, int firstColumnIndex, int lastRowIndex, int lastColumnIndex, int extSheetIndex)
		{
			SheetRefEvaluator evaluator = this.CreateExternSheetRefEvaluator(extSheetIndex);
			return new LazyAreaEval(firstRowIndex, firstColumnIndex, lastRowIndex, lastColumnIndex, evaluator);
		}

		// Token: 0x04000DE4 RID: 3556
		public static FreeRefFunction UDF = UserDefinedFunction.instance;

		// Token: 0x04000DE5 RID: 3557
		private EvaluationWorkbook _workbook;

		// Token: 0x04000DE6 RID: 3558
		private int _sheetIndex;

		// Token: 0x04000DE7 RID: 3559
		private int _rowIndex;

		// Token: 0x04000DE8 RID: 3560
		private int _columnIndex;

		// Token: 0x04000DE9 RID: 3561
		private EvaluationTracker _tracker;

		// Token: 0x04000DEA RID: 3562
		private WorkbookEvaluator _bookEvaluator;
	}
}
