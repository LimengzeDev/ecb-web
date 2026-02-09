using System;
using System.Collections.Generic;
using NPOI.HSSF.UserModel;
using NPOI.SS.Formula;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Formula.Udf;
using NPOI.SS.UserModel;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000066 RID: 102
	public class XSSFFormulaEvaluator : IFormulaEvaluator, IWorkbookEvaluatorProvider
	{
		// Token: 0x06000649 RID: 1609 RVA: 0x0001865A File Offset: 0x0001685A
		public XSSFFormulaEvaluator(IWorkbook workbook) : this(workbook as XSSFWorkbook, null, null)
		{
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0001866A File Offset: 0x0001686A
		public XSSFFormulaEvaluator(XSSFWorkbook workbook) : this(workbook, null, null)
		{
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00018675 File Offset: 0x00016875
		public XSSFFormulaEvaluator(XSSFWorkbook workbook, IStabilityClassifier stabilityClassifier)
		{
			this._bookEvaluator = new WorkbookEvaluator(XSSFEvaluationWorkbook.Create(workbook), stabilityClassifier, null);
			this._book = workbook;
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00018697 File Offset: 0x00016897
		private XSSFFormulaEvaluator(XSSFWorkbook workbook, IStabilityClassifier stabilityClassifier, UDFFinder udfFinder)
		{
			this._bookEvaluator = new WorkbookEvaluator(XSSFEvaluationWorkbook.Create(workbook), stabilityClassifier, udfFinder);
			this._book = workbook;
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x000186B9 File Offset: 0x000168B9
		public static XSSFFormulaEvaluator Create(XSSFWorkbook workbook, IStabilityClassifier stabilityClassifier, UDFFinder udfFinder)
		{
			return new XSSFFormulaEvaluator(workbook, stabilityClassifier, udfFinder);
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x000186C3 File Offset: 0x000168C3
		public void ClearAllCachedResultValues()
		{
			this._bookEvaluator.ClearAllCachedResultValues();
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x000186D0 File Offset: 0x000168D0
		public void NotifySetFormula(ICell cell)
		{
			this._bookEvaluator.NotifyUpdateCell(new XSSFEvaluationCell((XSSFCell)cell));
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x000186E8 File Offset: 0x000168E8
		public void NotifyDeleteCell(ICell cell)
		{
			this._bookEvaluator.NotifyDeleteCell(new XSSFEvaluationCell((XSSFCell)cell));
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00018700 File Offset: 0x00016900
		public void NotifyUpdateCell(ICell cell)
		{
			this._bookEvaluator.NotifyUpdateCell(new XSSFEvaluationCell((XSSFCell)cell));
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00018718 File Offset: 0x00016918
		public CellValue Evaluate(ICell cell)
		{
			if (cell == null)
			{
				return null;
			}
			switch (cell.CellType)
			{
			case CellType.NUMERIC:
				return new CellValue(cell.NumericCellValue);
			case CellType.STRING:
				return new CellValue(cell.RichStringCellValue.String);
			case CellType.FORMULA:
				return this.EvaluateFormulaCellValue(cell);
			case CellType.BLANK:
				return null;
			case CellType.BOOLEAN:
				return CellValue.ValueOf(cell.BooleanCellValue);
			case CellType.ERROR:
				return CellValue.GetError((int)cell.ErrorCellValue);
			default:
				throw new InvalidOperationException("Bad cell type (" + cell.CellType + ")");
			}
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x000187B0 File Offset: 0x000169B0
		public CellType EvaluateFormulaCell(ICell cell)
		{
			if (cell == null || cell.CellType != CellType.FORMULA)
			{
				return CellType.Unknown;
			}
			CellValue cellValue = this.EvaluateFormulaCellValue(cell);
			XSSFFormulaEvaluator.SetCellValue(cell, cellValue);
			return cellValue.CellType;
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x000187E0 File Offset: 0x000169E0
		public ICell EvaluateInCell(ICell cell)
		{
			if (cell == null)
			{
				return null;
			}
			XSSFCell result = (XSSFCell)cell;
			if (cell.CellType == CellType.FORMULA)
			{
				CellValue cv = this.EvaluateFormulaCellValue(cell);
				XSSFFormulaEvaluator.SetCellType(cell, cv);
				XSSFFormulaEvaluator.SetCellValue(cell, cv);
			}
			return result;
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0001881C File Offset: 0x00016A1C
		private static void SetCellType(ICell cell, CellValue cv)
		{
			CellType cellType = cv.CellType;
			switch (cellType)
			{
			case CellType.NUMERIC:
			case CellType.STRING:
			case CellType.BOOLEAN:
			case CellType.ERROR:
				cell.SetCellType(cellType);
				return;
			}
			throw new InvalidOperationException("Unexpected cell value type (" + cellType + ")");
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x00018874 File Offset: 0x00016A74
		private static void SetCellValue(ICell cell, CellValue cv)
		{
			CellType cellType = cv.CellType;
			switch (cellType)
			{
			case CellType.NUMERIC:
				cell.SetCellValue(cv.NumberValue);
				return;
			case CellType.STRING:
				cell.SetCellValue(new XSSFRichTextString(cv.StringValue));
				return;
			case CellType.BOOLEAN:
				cell.SetCellValue(cv.BooleanValue);
				return;
			case CellType.ERROR:
				cell.SetCellErrorValue((byte)cv.ErrorValue);
				return;
			}
			throw new InvalidOperationException("Unexpected cell value type (" + cellType + ")");
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x000188FE File Offset: 0x00016AFE
		public static void EvaluateAllFormulaCells(IWorkbook wb)
		{
			HSSFFormulaEvaluator.EvaluateAllFormulaCells(wb);
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x00018906 File Offset: 0x00016B06
		public void EvaluateAll()
		{
			HSSFFormulaEvaluator.EvaluateAllFormulaCells(this._book);
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00018914 File Offset: 0x00016B14
		private CellValue EvaluateFormulaCellValue(ICell cell)
		{
			if (!(cell is XSSFCell))
			{
				throw new ArgumentException("Unexpected type of cell: " + cell.GetType() + ". Only XSSFCells can be Evaluated.");
			}
			ValueEval valueEval = this._bookEvaluator.Evaluate(new XSSFEvaluationCell((XSSFCell)cell));
			if (valueEval is NumberEval)
			{
				NumberEval numberEval = (NumberEval)valueEval;
				return new CellValue(numberEval.NumberValue);
			}
			if (valueEval is BoolEval)
			{
				BoolEval boolEval = (BoolEval)valueEval;
				return CellValue.ValueOf(boolEval.BooleanValue);
			}
			if (valueEval is StringEval)
			{
				StringEval stringEval = (StringEval)valueEval;
				return new CellValue(stringEval.StringValue);
			}
			if (valueEval is ErrorEval)
			{
				return CellValue.GetError(((ErrorEval)valueEval).ErrorCode);
			}
			throw new Exception("Unexpected eval class (" + valueEval.GetType().Name + ")");
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x000189E4 File Offset: 0x00016BE4
		public void SetupReferencedWorkbooks(Dictionary<string, IFormulaEvaluator> evaluators)
		{
			CollaboratingWorkbooksEnvironment.SetupFormulaEvaluator(evaluators);
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x000189EC File Offset: 0x00016BEC
		public WorkbookEvaluator GetWorkbookEvaluator()
		{
			return this._bookEvaluator;
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x000189F4 File Offset: 0x00016BF4
		// (set) Token: 0x0600065D RID: 1629 RVA: 0x00018A01 File Offset: 0x00016C01
		public bool IgnoreMissingWorkbooks
		{
			get
			{
				return this._bookEvaluator.IgnoreMissingWorkbooks;
			}
			set
			{
				this._bookEvaluator.IgnoreMissingWorkbooks = value;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x00018A0F File Offset: 0x00016C0F
		// (set) Token: 0x0600065F RID: 1631 RVA: 0x00018A1C File Offset: 0x00016C1C
		public bool DebugEvaluationOutputForNextEval
		{
			get
			{
				return this._bookEvaluator.DebugEvaluationOutputForNextEval;
			}
			set
			{
				this._bookEvaluator.DebugEvaluationOutputForNextEval = value;
			}
		}

		// Token: 0x04000163 RID: 355
		private WorkbookEvaluator _bookEvaluator;

		// Token: 0x04000164 RID: 356
		private XSSFWorkbook _book;
	}
}
