using System;
using System.Collections;
using NPOI.HSSF.Record.Formula;
using NPOI.HSSF.Record.Formula.Eval;
using NPOI.HSSF.Record.Formula.Udf;
using NPOI.SS.Formula;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000162 RID: 354
	public class HSSFFormulaEvaluator : FormulaEvaluator
	{
		// Token: 0x06000D48 RID: 3400 RVA: 0x00021370 File Offset: 0x0001F570
		static HSSFFormulaEvaluator()
		{
			HSSFFormulaEvaluator.VALUE_EVALS_MAP[typeof(BoolPtg)] = typeof(BoolEval);
			HSSFFormulaEvaluator.VALUE_EVALS_MAP[typeof(IntPtg)] = typeof(NumberEval);
			HSSFFormulaEvaluator.VALUE_EVALS_MAP[typeof(NumberPtg)] = typeof(NumberEval);
			HSSFFormulaEvaluator.VALUE_EVALS_MAP[typeof(StringPtg)] = typeof(StringEval);
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x0002148E File Offset: 0x0001F68E
		public HSSFFormulaEvaluator(Sheet sheet, Workbook workbook) : this(workbook)
		{
			this.sheet = sheet;
			this.workbook = workbook;
		}

		// Token: 0x06000D4A RID: 3402 RVA: 0x000214A5 File Offset: 0x0001F6A5
		public HSSFFormulaEvaluator(Workbook workbook) : this(workbook, null)
		{
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x000214AF File Offset: 0x0001F6AF
		public HSSFFormulaEvaluator(Workbook workbook, IStabilityClassifier stabilityClassifier) : this(workbook, stabilityClassifier, null)
		{
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x000214BA File Offset: 0x0001F6BA
		private HSSFFormulaEvaluator(Workbook workbook, IStabilityClassifier stabilityClassifier, UDFFinder udfFinder)
		{
			this._bookEvaluator = new WorkbookEvaluator(HSSFEvaluationWorkbook.Create(workbook), stabilityClassifier, udfFinder);
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x000214D8 File Offset: 0x0001F6D8
		private static void SetCellType(Cell cell, NPOI.SS.UserModel.CellValue cv)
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

		// Token: 0x06000D4E RID: 3406 RVA: 0x00021530 File Offset: 0x0001F730
		private static void SetCellValue(Cell cell, NPOI.SS.UserModel.CellValue cv)
		{
			CellType cellType = cv.CellType;
			switch (cellType)
			{
			case CellType.NUMERIC:
				cell.SetCellValue(cv.NumberValue);
				return;
			case CellType.STRING:
				cell.SetCellValue(new HSSFRichTextString(cv.StringValue));
				return;
			case CellType.BOOLEAN:
				cell.SetCellValue(cv.BooleanValue);
				return;
			case CellType.ERROR:
				cell.CellErrorValue = cv.ErrorValue;
				return;
			}
			throw new InvalidOperationException("Unexpected cell value type (" + cellType + ")");
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x000215BC File Offset: 0x0001F7BC
		public static void SetupEnvironment(string[] workbookNames, HSSFFormulaEvaluator[] evaluators)
		{
			WorkbookEvaluator[] array = new WorkbookEvaluator[evaluators.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = evaluators[i]._bookEvaluator;
			}
			CollaboratingWorkbooksEnvironment.Setup(workbookNames, array);
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x000215F4 File Offset: 0x0001F7F4
		public NPOI.SS.UserModel.CellValue Evaluate(Cell cell)
		{
			if (cell == null)
			{
				return null;
			}
			switch (cell.CellType)
			{
			case CellType.NUMERIC:
				return new NPOI.SS.UserModel.CellValue(cell.NumericCellValue);
			case CellType.STRING:
				return new NPOI.SS.UserModel.CellValue(cell.RichStringCellValue.String);
			case CellType.FORMULA:
				return this.EvaluateFormulaCellValue(cell);
			case CellType.BLANK:
				return null;
			case CellType.BOOLEAN:
				return NPOI.SS.UserModel.CellValue.ValueOf(cell.BooleanCellValue);
			case CellType.ERROR:
				return NPOI.SS.UserModel.CellValue.GetError((int)cell.ErrorCellValue);
			default:
				throw new InvalidOperationException("Bad cell type (" + cell.CellType + ")");
			}
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x0002168B File Offset: 0x0001F88B
		public void ClearAllCachedResultValues()
		{
			this._bookEvaluator.ClearAllCachedResultValues();
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x00021698 File Offset: 0x0001F898
		public void NotifyUpdateCell(Cell cell)
		{
			this._bookEvaluator.NotifyUpdateCell(new HSSFEvaluationCell(cell));
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x000216AB File Offset: 0x0001F8AB
		public void NotifyDeleteCell(Cell cell)
		{
			this._bookEvaluator.NotifyDeleteCell(new HSSFEvaluationCell(cell));
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x000216BE File Offset: 0x0001F8BE
		public void NotifySetFormula(Cell cell)
		{
			this._bookEvaluator.NotifyUpdateCell(new HSSFEvaluationCell(cell));
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x000216D4 File Offset: 0x0001F8D4
		public CellType EvaluateFormulaCell(Cell cell)
		{
			if (cell == null || cell.CellType != CellType.FORMULA)
			{
				return CellType.Unknown;
			}
			NPOI.SS.UserModel.CellValue cellValue = this.EvaluateFormulaCellValue(cell);
			HSSFFormulaEvaluator.SetCellValue(cell, cellValue);
			return cellValue.CellType;
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x00021704 File Offset: 0x0001F904
		private NPOI.SS.UserModel.CellValue EvaluateFormulaCellValue(Cell cell)
		{
			ValueEval valueEval = this._bookEvaluator.Evaluate(new HSSFEvaluationCell((HSSFCell)cell));
			if (valueEval is NumberEval)
			{
				NumberEval numberEval = (NumberEval)valueEval;
				return new NPOI.SS.UserModel.CellValue(numberEval.NumberValue);
			}
			if (valueEval is BoolEval)
			{
				BoolEval boolEval = (BoolEval)valueEval;
				return NPOI.SS.UserModel.CellValue.ValueOf(boolEval.BooleanValue);
			}
			if (valueEval is StringEval)
			{
				StringEval stringEval = (StringEval)valueEval;
				return new NPOI.SS.UserModel.CellValue(stringEval.StringValue);
			}
			if (valueEval is ErrorEval)
			{
				return NPOI.SS.UserModel.CellValue.GetError(((ErrorEval)valueEval).ErrorCode);
			}
			throw new InvalidOperationException("Unexpected eval class (" + valueEval.GetType().Name + ")");
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x000217B4 File Offset: 0x0001F9B4
		public Cell EvaluateInCell(Cell cell)
		{
			if (cell == null)
			{
				return null;
			}
			if (cell.CellType == CellType.FORMULA)
			{
				NPOI.SS.UserModel.CellValue cv = this.EvaluateFormulaCellValue(cell);
				HSSFFormulaEvaluator.SetCellValue(cell, cv);
				HSSFFormulaEvaluator.SetCellType(cell, cv);
			}
			return cell;
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x000217E8 File Offset: 0x0001F9E8
		public static void EvaluateAllFormulaCells(HSSFWorkbook wb)
		{
			for (int i = 0; i < wb.NumberOfSheets; i++)
			{
				Sheet sheetAt = wb.GetSheetAt(i);
				HSSFFormulaEvaluator hssfformulaEvaluator = new HSSFFormulaEvaluator(sheetAt, wb);
				IEnumerator rowEnumerator = sheetAt.GetRowEnumerator();
				while (rowEnumerator.MoveNext())
				{
					object obj = rowEnumerator.Current;
					HSSFRow hssfrow = (HSSFRow)obj;
					IEnumerator cellEnumerator = hssfrow.GetCellEnumerator();
					while (cellEnumerator.MoveNext())
					{
						object obj2 = cellEnumerator.Current;
						Cell cell = (HSSFCell)obj2;
						if (cell.CellType == CellType.FORMULA)
						{
							hssfformulaEvaluator.EvaluateFormulaCell(cell);
						}
					}
				}
			}
		}

		// Token: 0x040004E9 RID: 1257
		private WorkbookEvaluator _bookEvaluator;

		// Token: 0x040004EA RID: 1258
		private static Type[] VALUE_CONTRUCTOR_CLASS_ARRAY = new Type[]
		{
			typeof(Ptg)
		};

		// Token: 0x040004EB RID: 1259
		private static Type[] AREA3D_CONSTRUCTOR_CLASS_ARRAY = new Type[]
		{
			typeof(Ptg),
			typeof(ValueEval[])
		};

		// Token: 0x040004EC RID: 1260
		private static Type[] REFERENCE_CONSTRUCTOR_CLASS_ARRAY = new Type[]
		{
			typeof(Ptg),
			typeof(ValueEval)
		};

		// Token: 0x040004ED RID: 1261
		private static Type[] REF3D_CONSTRUCTOR_CLASS_ARRAY = new Type[]
		{
			typeof(Ptg),
			typeof(ValueEval)
		};

		// Token: 0x040004EE RID: 1262
		private static Hashtable VALUE_EVALS_MAP = new Hashtable();

		// Token: 0x040004EF RID: 1263
		protected Row row;

		// Token: 0x040004F0 RID: 1264
		protected Sheet sheet;

		// Token: 0x040004F1 RID: 1265
		protected Workbook workbook;

		// Token: 0x02000163 RID: 355
		public class CellValue
		{
			// Token: 0x06000D59 RID: 3417 RVA: 0x00021869 File Offset: 0x0001FA69
			private CellValue(CellType cellType, double numberValue, bool booleanValue, string textValue, int errorCode)
			{
				this._cellType = cellType;
				this._numberValue = numberValue;
				this._booleanValue = booleanValue;
				this._textValue = textValue;
				this._errorCode = errorCode;
			}

			// Token: 0x06000D5A RID: 3418 RVA: 0x00021896 File Offset: 0x0001FA96
			internal CellValue(double numberValue) : this(CellType.NUMERIC, numberValue, false, null, 0)
			{
			}

			// Token: 0x06000D5B RID: 3419 RVA: 0x000218A3 File Offset: 0x0001FAA3
			internal CellValue(string stringValue) : this(CellType.STRING, 0.0, false, stringValue, 0)
			{
			}

			// Token: 0x06000D5C RID: 3420 RVA: 0x000218B8 File Offset: 0x0001FAB8
			internal static HSSFFormulaEvaluator.CellValue ValueOf(bool booleanValue)
			{
				if (!booleanValue)
				{
					return HSSFFormulaEvaluator.CellValue.FALSE;
				}
				return HSSFFormulaEvaluator.CellValue.TRUE;
			}

			// Token: 0x06000D5D RID: 3421 RVA: 0x000218C8 File Offset: 0x0001FAC8
			internal static HSSFFormulaEvaluator.CellValue GetError(int errorCode)
			{
				return new HSSFFormulaEvaluator.CellValue(CellType.ERROR, 0.0, false, null, errorCode);
			}

			// Token: 0x170003EA RID: 1002
			// (get) Token: 0x06000D5E RID: 3422 RVA: 0x000218DC File Offset: 0x0001FADC
			// (set) Token: 0x06000D5F RID: 3423 RVA: 0x000218E4 File Offset: 0x0001FAE4
			public bool BooleanValue
			{
				get
				{
					return this._booleanValue;
				}
				set
				{
					this._booleanValue = value;
				}
			}

			// Token: 0x170003EB RID: 1003
			// (get) Token: 0x06000D60 RID: 3424 RVA: 0x000218ED File Offset: 0x0001FAED
			// (set) Token: 0x06000D61 RID: 3425 RVA: 0x000218F5 File Offset: 0x0001FAF5
			public double NumberValue
			{
				get
				{
					return this._numberValue;
				}
				set
				{
					this._numberValue = value;
				}
			}

			// Token: 0x170003EC RID: 1004
			// (get) Token: 0x06000D62 RID: 3426 RVA: 0x000218FE File Offset: 0x0001FAFE
			public string StringValue
			{
				get
				{
					return this._textValue;
				}
			}

			// Token: 0x170003ED RID: 1005
			// (get) Token: 0x06000D63 RID: 3427 RVA: 0x00021906 File Offset: 0x0001FB06
			public CellType CellType
			{
				get
				{
					return this._cellType;
				}
			}

			// Token: 0x170003EE RID: 1006
			// (get) Token: 0x06000D64 RID: 3428 RVA: 0x0002190E File Offset: 0x0001FB0E
			public int ErrorValue
			{
				get
				{
					return this._errorCode;
				}
			}

			// Token: 0x170003EF RID: 1007
			// (get) Token: 0x06000D65 RID: 3429 RVA: 0x00021916 File Offset: 0x0001FB16
			public HSSFRichTextString RichTextStringValue
			{
				get
				{
					return new HSSFRichTextString(this._textValue);
				}
			}

			// Token: 0x06000D66 RID: 3430 RVA: 0x00021924 File Offset: 0x0001FB24
			public string FormatAsString()
			{
				switch (this._cellType)
				{
				case CellType.NUMERIC:
					return this._numberValue.ToString();
				case CellType.STRING:
					return '"' + this._textValue + '"';
				case CellType.BOOLEAN:
					if (!this._booleanValue)
					{
						return "FALSE";
					}
					return "TRUE";
				case CellType.ERROR:
					return ErrorEval.GetText(this._errorCode);
				}
				return "<error unexpected cell type " + this._cellType + ">";
			}

			// Token: 0x040004F2 RID: 1266
			public static HSSFFormulaEvaluator.CellValue TRUE = new HSSFFormulaEvaluator.CellValue(CellType.BOOLEAN, 0.0, true, null, 0);

			// Token: 0x040004F3 RID: 1267
			public static HSSFFormulaEvaluator.CellValue FALSE = new HSSFFormulaEvaluator.CellValue(CellType.BOOLEAN, 0.0, false, null, 0);

			// Token: 0x040004F4 RID: 1268
			private CellType _cellType;

			// Token: 0x040004F5 RID: 1269
			private double _numberValue;

			// Token: 0x040004F6 RID: 1270
			private bool _booleanValue;

			// Token: 0x040004F7 RID: 1271
			private string _textValue;

			// Token: 0x040004F8 RID: 1272
			private int _errorCode;
		}
	}
}
