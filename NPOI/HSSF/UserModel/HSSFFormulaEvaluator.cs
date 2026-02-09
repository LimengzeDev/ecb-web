using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.SS.Formula;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Formula.PTG;
using NPOI.SS.Formula.Udf;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000368 RID: 872
	public class HSSFFormulaEvaluator : IFormulaEvaluator, IWorkbookEvaluatorProvider
	{
		// Token: 0x0600222F RID: 8751 RVA: 0x00071CB8 File Offset: 0x0006FEB8
		static HSSFFormulaEvaluator()
		{
			HSSFFormulaEvaluator.VALUE_EVALS_MAP[typeof(BoolPtg)] = typeof(BoolEval);
			HSSFFormulaEvaluator.VALUE_EVALS_MAP[typeof(IntPtg)] = typeof(NumberEval);
			HSSFFormulaEvaluator.VALUE_EVALS_MAP[typeof(NumberPtg)] = typeof(NumberEval);
			HSSFFormulaEvaluator.VALUE_EVALS_MAP[typeof(StringPtg)] = typeof(StringEval);
		}

		// Token: 0x06002230 RID: 8752 RVA: 0x00071DD6 File Offset: 0x0006FFD6
		[Obsolete]
		public HSSFFormulaEvaluator(ISheet sheet, IWorkbook workbook) : this(workbook)
		{
			this.sheet = sheet;
			this.workbook = workbook;
		}

		// Token: 0x06002231 RID: 8753 RVA: 0x00071DED File Offset: 0x0006FFED
		public HSSFFormulaEvaluator(IWorkbook workbook) : this(workbook, null)
		{
			this.workbook = workbook;
		}

		// Token: 0x06002232 RID: 8754 RVA: 0x00071DFE File Offset: 0x0006FFFE
		public HSSFFormulaEvaluator(IWorkbook workbook, IStabilityClassifier stabilityClassifier) : this(workbook, stabilityClassifier, null)
		{
		}

		// Token: 0x06002233 RID: 8755 RVA: 0x00071E09 File Offset: 0x00070009
		public HSSFFormulaEvaluator(IWorkbook workbook, IStabilityClassifier stabilityClassifier, UDFFinder udfFinder)
		{
			this._bookEvaluator = new WorkbookEvaluator(HSSFEvaluationWorkbook.Create(workbook), stabilityClassifier, udfFinder);
		}

		// Token: 0x06002234 RID: 8756 RVA: 0x00071E24 File Offset: 0x00070024
		public static HSSFFormulaEvaluator Create(IWorkbook workbook, IStabilityClassifier stabilityClassifier, UDFFinder udfFinder)
		{
			return new HSSFFormulaEvaluator(workbook, stabilityClassifier, udfFinder);
		}

		// Token: 0x06002235 RID: 8757 RVA: 0x00071E30 File Offset: 0x00070030
		private static void SetCellType(ICell cell, CellValue cv)
		{
			CellType cellType = cv.CellType;
			switch (cellType)
			{
			case CellType.Numeric:
			case CellType.String:
			case CellType.Boolean:
			case CellType.Error:
				cell.SetCellType(cellType);
				return;
			}
			throw new InvalidOperationException("Unexpected cell value type (" + cellType + ")");
		}

		// Token: 0x06002236 RID: 8758 RVA: 0x00071E88 File Offset: 0x00070088
		private static void SetCellValue(ICell cell, CellValue cv)
		{
			CellType cellType = cv.CellType;
			switch (cellType)
			{
			case CellType.Numeric:
				cell.SetCellValue(cv.NumberValue);
				return;
			case CellType.String:
				cell.SetCellValue(new HSSFRichTextString(cv.StringValue));
				return;
			case CellType.Boolean:
				cell.SetCellValue(cv.BooleanValue);
				return;
			case CellType.Error:
				cell.SetCellErrorValue((byte)cv.ErrorValue);
				return;
			}
			throw new InvalidOperationException("Unexpected cell value type (" + cellType + ")");
		}

		// Token: 0x06002237 RID: 8759 RVA: 0x00071F14 File Offset: 0x00070114
		public static void SetupEnvironment(string[] workbookNames, HSSFFormulaEvaluator[] evaluators)
		{
			WorkbookEvaluator[] array = new WorkbookEvaluator[evaluators.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = evaluators[i]._bookEvaluator;
			}
			CollaboratingWorkbooksEnvironment.Setup(workbookNames, array);
		}

		// Token: 0x06002238 RID: 8760 RVA: 0x00071F4A File Offset: 0x0007014A
		public void SetupReferencedWorkbooks(Dictionary<string, IFormulaEvaluator> evaluators)
		{
			CollaboratingWorkbooksEnvironment.SetupFormulaEvaluator(evaluators);
		}

		// Token: 0x06002239 RID: 8761 RVA: 0x00071F52 File Offset: 0x00070152
		public WorkbookEvaluator GetWorkbookEvaluator()
		{
			return this._bookEvaluator;
		}

		// Token: 0x0600223A RID: 8762 RVA: 0x00071F5C File Offset: 0x0007015C
		public CellValue Evaluate(ICell cell)
		{
			if (cell == null)
			{
				return null;
			}
			switch (cell.CellType)
			{
			case CellType.Numeric:
				return new CellValue(cell.NumericCellValue);
			case CellType.String:
				return new CellValue(cell.RichStringCellValue.String);
			case CellType.Formula:
				return this.EvaluateFormulaCellValue(cell);
			case CellType.Blank:
				return null;
			case CellType.Boolean:
				return CellValue.ValueOf(cell.BooleanCellValue);
			case CellType.Error:
				return CellValue.GetError((int)cell.ErrorCellValue);
			default:
				throw new InvalidOperationException("Bad cell type (" + cell.CellType + ")");
			}
		}

		// Token: 0x0600223B RID: 8763 RVA: 0x00071FF3 File Offset: 0x000701F3
		public void ClearAllCachedResultValues()
		{
			this._bookEvaluator.ClearAllCachedResultValues();
		}

		// Token: 0x0600223C RID: 8764 RVA: 0x00072000 File Offset: 0x00070200
		public void NotifyUpdateCell(ICell cell)
		{
			this._bookEvaluator.NotifyUpdateCell(new HSSFEvaluationCell(cell));
		}

		// Token: 0x0600223D RID: 8765 RVA: 0x00072013 File Offset: 0x00070213
		public void NotifyDeleteCell(ICell cell)
		{
			this._bookEvaluator.NotifyDeleteCell(new HSSFEvaluationCell(cell));
		}

		// Token: 0x0600223E RID: 8766 RVA: 0x00072026 File Offset: 0x00070226
		public void NotifySetFormula(ICell cell)
		{
			this._bookEvaluator.NotifyUpdateCell(new HSSFEvaluationCell(cell));
		}

		// Token: 0x0600223F RID: 8767 RVA: 0x0007203C File Offset: 0x0007023C
		public CellType EvaluateFormulaCell(ICell cell)
		{
			if (cell == null || cell.CellType != CellType.Formula)
			{
				return CellType.Unknown;
			}
			CellValue cellValue = this.EvaluateFormulaCellValue(cell);
			HSSFFormulaEvaluator.SetCellValue(cell, cellValue);
			return cellValue.CellType;
		}

		// Token: 0x06002240 RID: 8768 RVA: 0x0007206C File Offset: 0x0007026C
		private CellValue EvaluateFormulaCellValue(ICell cell)
		{
			ValueEval valueEval = this._bookEvaluator.Evaluate(new HSSFEvaluationCell((HSSFCell)cell));
			if (valueEval is BoolEval)
			{
				BoolEval boolEval = (BoolEval)valueEval;
				return CellValue.ValueOf(boolEval.BooleanValue);
			}
			if (valueEval is NumberEval)
			{
				NumberEval numberEval = (NumberEval)valueEval;
				return new CellValue(numberEval.NumberValue);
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
			throw new InvalidOperationException("Unexpected eval class (" + valueEval.GetType().Name + ")");
		}

		// Token: 0x06002241 RID: 8769 RVA: 0x0007211C File Offset: 0x0007031C
		public ICell EvaluateInCell(ICell cell)
		{
			if (cell == null)
			{
				return null;
			}
			if (cell.CellType == CellType.Formula)
			{
				CellValue cv = this.EvaluateFormulaCellValue(cell);
				HSSFFormulaEvaluator.SetCellValue(cell, cv);
				HSSFFormulaEvaluator.SetCellType(cell, cv);
			}
			return cell;
		}

		// Token: 0x06002242 RID: 8770 RVA: 0x0007214E File Offset: 0x0007034E
		public static void EvaluateAllFormulaCells(HSSFWorkbook wb)
		{
			HSSFFormulaEvaluator.EvaluateAllFormulaCells(wb, new HSSFFormulaEvaluator(wb));
		}

		// Token: 0x06002243 RID: 8771 RVA: 0x0007215C File Offset: 0x0007035C
		public static void EvaluateAllFormulaCells(IWorkbook wb)
		{
			IFormulaEvaluator evaluator = wb.GetCreationHelper().CreateFormulaEvaluator();
			HSSFFormulaEvaluator.EvaluateAllFormulaCells(wb, evaluator);
		}

		// Token: 0x06002244 RID: 8772 RVA: 0x0007217C File Offset: 0x0007037C
		private static void EvaluateAllFormulaCells(IWorkbook wb, IFormulaEvaluator evaluator)
		{
			for (int i = 0; i < wb.NumberOfSheets; i++)
			{
				ISheet sheetAt = wb.GetSheetAt(i);
				IEnumerator rowEnumerator = sheetAt.GetRowEnumerator();
				while (rowEnumerator.MoveNext())
				{
					object obj = rowEnumerator.Current;
					IRow row = (IRow)obj;
					foreach (ICell cell in row.Cells)
					{
						if (cell.CellType == CellType.Formula)
						{
							evaluator.EvaluateFormulaCell(cell);
						}
					}
				}
			}
		}

		// Token: 0x06002245 RID: 8773 RVA: 0x00072214 File Offset: 0x00070414
		public void EvaluateAll()
		{
			HSSFFormulaEvaluator.EvaluateAllFormulaCells(this.workbook, this);
		}

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x06002246 RID: 8774 RVA: 0x00072222 File Offset: 0x00070422
		// (set) Token: 0x06002247 RID: 8775 RVA: 0x0007222F File Offset: 0x0007042F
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

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x06002248 RID: 8776 RVA: 0x0007223D File Offset: 0x0007043D
		// (set) Token: 0x06002249 RID: 8777 RVA: 0x0007224A File Offset: 0x0007044A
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

		// Token: 0x040011AB RID: 4523
		private WorkbookEvaluator _bookEvaluator;

		// Token: 0x040011AC RID: 4524
		private static Type[] VALUE_CONTRUCTOR_CLASS_ARRAY = new Type[]
		{
			typeof(Ptg)
		};

		// Token: 0x040011AD RID: 4525
		private static Type[] AREA3D_CONSTRUCTOR_CLASS_ARRAY = new Type[]
		{
			typeof(Ptg),
			typeof(ValueEval[])
		};

		// Token: 0x040011AE RID: 4526
		private static Type[] REFERENCE_CONSTRUCTOR_CLASS_ARRAY = new Type[]
		{
			typeof(Ptg),
			typeof(ValueEval)
		};

		// Token: 0x040011AF RID: 4527
		private static Type[] REF3D_CONSTRUCTOR_CLASS_ARRAY = new Type[]
		{
			typeof(Ptg),
			typeof(ValueEval)
		};

		// Token: 0x040011B0 RID: 4528
		private static Hashtable VALUE_EVALS_MAP = new Hashtable();

		// Token: 0x040011B1 RID: 4529
		protected IRow row;

		// Token: 0x040011B2 RID: 4530
		protected ISheet sheet;

		// Token: 0x040011B3 RID: 4531
		protected IWorkbook workbook;
	}
}
