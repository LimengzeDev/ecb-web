using System;
using System.Globalization;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Formula.Functions;
using NPOI.SS.Formula.PTG;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.SS.Formula
{
	// Token: 0x020004CC RID: 1228
	public class OperationEvaluationContext
	{
		// Token: 0x06002AB1 RID: 10929 RVA: 0x0008A3DF File Offset: 0x000885DF
		public OperationEvaluationContext(WorkbookEvaluator bookEvaluator, IEvaluationWorkbook workbook, int sheetIndex, int srcRowNum, int srcColNum, EvaluationTracker tracker)
		{
			this._bookEvaluator = bookEvaluator;
			this._workbook = workbook;
			this._sheetIndex = sheetIndex;
			this._rowIndex = srcRowNum;
			this._columnIndex = srcColNum;
			this._tracker = tracker;
		}

		// Token: 0x06002AB2 RID: 10930 RVA: 0x0008A414 File Offset: 0x00088614
		public IEvaluationWorkbook GetWorkbook()
		{
			return this._workbook;
		}

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x06002AB3 RID: 10931 RVA: 0x0008A41C File Offset: 0x0008861C
		public int RowIndex
		{
			get
			{
				return this._rowIndex;
			}
		}

		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x06002AB4 RID: 10932 RVA: 0x0008A424 File Offset: 0x00088624
		public int ColumnIndex
		{
			get
			{
				return this._columnIndex;
			}
		}

		// Token: 0x06002AB5 RID: 10933 RVA: 0x0008A42C File Offset: 0x0008862C
		private SheetRangeEvaluator CreateExternSheetRefEvaluator(IExternSheetReferenceToken ptg)
		{
			return this.CreateExternSheetRefEvaluator(ptg.ExternSheetIndex);
		}

		// Token: 0x06002AB6 RID: 10934 RVA: 0x0008A43C File Offset: 0x0008863C
		private SheetRangeEvaluator CreateExternSheetRefEvaluator(string firstSheetName, string lastSheetName, int externalWorkbookNumber)
		{
			ExternalSheet externalSheet = this._workbook.GetExternalSheet(firstSheetName, lastSheetName, externalWorkbookNumber);
			return this.CreateExternSheetRefEvaluator(externalSheet);
		}

		// Token: 0x06002AB7 RID: 10935 RVA: 0x0008A460 File Offset: 0x00088660
		private SheetRangeEvaluator CreateExternSheetRefEvaluator(int externSheetIndex)
		{
			ExternalSheet externalSheet = this._workbook.GetExternalSheet(externSheetIndex);
			return this.CreateExternSheetRefEvaluator(externalSheet);
		}

		// Token: 0x06002AB8 RID: 10936 RVA: 0x0008A484 File Offset: 0x00088684
		private SheetRangeEvaluator CreateExternSheetRefEvaluator(ExternalSheet externalSheet)
		{
			int num = -1;
			WorkbookEvaluator workbookEvaluator;
			int sheetIndex;
			if (externalSheet == null || externalSheet.WorkbookName == null)
			{
				workbookEvaluator = this._bookEvaluator;
				sheetIndex = this._workbook.GetSheetIndex(externalSheet.SheetName);
				if (externalSheet is ExternalSheetRange)
				{
					string lastSheetName = ((ExternalSheetRange)externalSheet).LastSheetName;
					num = this._workbook.GetSheetIndex(lastSheetName);
				}
			}
			else
			{
				string workbookName = externalSheet.WorkbookName;
				try
				{
					workbookEvaluator = this._bookEvaluator.GetOtherWorkbookEvaluator(workbookName);
				}
				catch (WorkbookNotFoundException ex)
				{
					throw new RuntimeException(ex.Message, ex);
				}
				sheetIndex = workbookEvaluator.GetSheetIndex(externalSheet.SheetName);
				if (externalSheet is ExternalSheetRange)
				{
					string lastSheetName2 = ((ExternalSheetRange)externalSheet).LastSheetName;
					num = workbookEvaluator.GetSheetIndex(lastSheetName2);
				}
				if (sheetIndex < 0)
				{
					throw new Exception(string.Concat(new string[]
					{
						"Invalid sheet name '",
						externalSheet.SheetName,
						"' in bool '",
						workbookName,
						"'."
					}));
				}
			}
			if (num == -1)
			{
				num = sheetIndex;
			}
			SheetRefEvaluator[] array = new SheetRefEvaluator[num - sheetIndex + 1];
			for (int i = 0; i < array.Length; i++)
			{
				int sheetIndex2 = i + sheetIndex;
				array[i] = new SheetRefEvaluator(workbookEvaluator, this._tracker, sheetIndex2);
			}
			return new SheetRangeEvaluator(sheetIndex, num, array);
		}

		// Token: 0x06002AB9 RID: 10937 RVA: 0x0008A5D0 File Offset: 0x000887D0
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

		// Token: 0x06002ABA RID: 10938 RVA: 0x0008A644 File Offset: 0x00088844
		public SheetRangeEvaluator GetRefEvaluatorForCurrentSheet()
		{
			SheetRefEvaluator sheetEvaluator = new SheetRefEvaluator(this._bookEvaluator, this._tracker, this._sheetIndex);
			return new SheetRangeEvaluator(this._sheetIndex, sheetEvaluator);
		}

		// Token: 0x06002ABB RID: 10939 RVA: 0x0008A678 File Offset: 0x00088878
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
			SheetRangeEvaluator sheetRangeEvaluator = new SheetRangeEvaluator(this._sheetIndex, sheetRefEvaluator);
			SpreadsheetVersion spreadsheetVersion = ((IFormulaParsingWorkbook)this._workbook).GetSpreadsheetVersion();
			NameType nameType = OperationEvaluationContext.ClassifyCellReference(refStrPart1, spreadsheetVersion);
			NameType nameType2 = nameType;
			if (nameType2 == NameType.BadCellOrNamedRange)
			{
				return ErrorEval.REF_INVALID;
			}
			if (nameType2 != NameType.NamedRange)
			{
				if (refStrPart2 == null)
				{
					switch (nameType)
					{
					case NameType.Cell:
					{
						CellReference cellReference = new CellReference(refStrPart1);
						return new LazyRefEval(cellReference.Row, (int)cellReference.Col, sheetRangeEvaluator);
					}
					case NameType.Column:
					case NameType.Row:
						return ErrorEval.REF_INVALID;
					}
					throw new InvalidOperationException("Unexpected reference classification of '" + refStrPart1 + "'.");
				}
				NameType nameType3 = OperationEvaluationContext.ClassifyCellReference(refStrPart1, spreadsheetVersion);
				NameType nameType4 = nameType3;
				if (nameType4 == NameType.BadCellOrNamedRange)
				{
					return ErrorEval.REF_INVALID;
				}
				if (nameType4 == NameType.NamedRange)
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
				case NameType.Cell:
				{
					CellReference cellReference2 = new CellReference(refStrPart1);
					firstRowIndex = cellReference2.Row;
					firstColumnIndex = (int)cellReference2.Col;
					cellReference2 = new CellReference(refStrPart2);
					lastRowIndex = cellReference2.Row;
					lastColumnIndex = (int)cellReference2.Col;
					goto IL_251;
				}
				case NameType.Column:
					firstRowIndex = 0;
					if (nameType3.Equals(NameType.Column))
					{
						lastRowIndex = spreadsheetVersion.LastRowIndex;
						firstColumnIndex = OperationEvaluationContext.ParseRowRef(refStrPart1);
						lastColumnIndex = OperationEvaluationContext.ParseRowRef(refStrPart2);
						goto IL_251;
					}
					lastRowIndex = spreadsheetVersion.LastRowIndex;
					firstColumnIndex = OperationEvaluationContext.ParseColRef(refStrPart1);
					lastColumnIndex = OperationEvaluationContext.ParseColRef(refStrPart2);
					goto IL_251;
				case NameType.Row:
					firstColumnIndex = 0;
					if (nameType3.Equals(NameType.Row))
					{
						firstRowIndex = OperationEvaluationContext.ParseColRef(refStrPart1);
						lastRowIndex = OperationEvaluationContext.ParseColRef(refStrPart2);
						lastColumnIndex = spreadsheetVersion.LastColumnIndex;
						goto IL_251;
					}
					lastColumnIndex = spreadsheetVersion.LastColumnIndex;
					firstRowIndex = OperationEvaluationContext.ParseRowRef(refStrPart1);
					lastRowIndex = OperationEvaluationContext.ParseRowRef(refStrPart2);
					goto IL_251;
				}
				throw new InvalidOperationException("Unexpected reference classification of '" + refStrPart1 + "'.");
				IL_251:
				return new LazyAreaEval(firstRowIndex, firstColumnIndex, lastRowIndex, lastColumnIndex, sheetRangeEvaluator);
			}
			else
			{
				IEvaluationName name = ((IFormulaParsingWorkbook)this._workbook).GetName(refStrPart1, this._sheetIndex);
				if (!name.IsRange)
				{
					throw new Exception("Specified name '" + refStrPart1 + "' is not a range as expected.");
				}
				return this._bookEvaluator.EvaluateNameFormula(name.NameDefinition, this);
			}
		}

		// Token: 0x06002ABC RID: 10940 RVA: 0x0008A8E4 File Offset: 0x00088AE4
		private static int ParseRowRef(string refStrPart)
		{
			return CellReference.ConvertColStringToIndex(refStrPart);
		}

		// Token: 0x06002ABD RID: 10941 RVA: 0x0008A8EC File Offset: 0x00088AEC
		private static int ParseColRef(string refStrPart)
		{
			return int.Parse(refStrPart, CultureInfo.InvariantCulture) - 1;
		}

		// Token: 0x06002ABE RID: 10942 RVA: 0x0008A8FC File Offset: 0x00088AFC
		private static NameType ClassifyCellReference(string str, SpreadsheetVersion ssVersion)
		{
			int length = str.Length;
			if (length < 1)
			{
				return NameType.BadCellOrNamedRange;
			}
			return CellReference.ClassifyCellReference(str, ssVersion);
		}

		// Token: 0x06002ABF RID: 10943 RVA: 0x0008A91D File Offset: 0x00088B1D
		public FreeRefFunction FindUserDefinedFunction(string functionName)
		{
			return this._bookEvaluator.FindUserDefinedFunction(functionName);
		}

		// Token: 0x06002AC0 RID: 10944 RVA: 0x0008A92C File Offset: 0x00088B2C
		public ValueEval GetRefEval(int rowIndex, int columnIndex)
		{
			SheetRangeEvaluator refEvaluatorForCurrentSheet = this.GetRefEvaluatorForCurrentSheet();
			return new LazyRefEval(rowIndex, columnIndex, refEvaluatorForCurrentSheet);
		}

		// Token: 0x06002AC1 RID: 10945 RVA: 0x0008A948 File Offset: 0x00088B48
		public ValueEval GetRef3DEval(Ref3DPtg rptg)
		{
			SheetRangeEvaluator sre = this.CreateExternSheetRefEvaluator(rptg.ExternSheetIndex);
			return new LazyRefEval(rptg.Row, rptg.Column, sre);
		}

		// Token: 0x06002AC2 RID: 10946 RVA: 0x0008A974 File Offset: 0x00088B74
		public ValueEval GetRef3DEval(Ref3DPxg rptg)
		{
			SheetRangeEvaluator sre = this.CreateExternSheetRefEvaluator(rptg.SheetName, rptg.LastSheetName, rptg.ExternalWorkbookNumber);
			return new LazyRefEval(rptg.Row, rptg.Column, sre);
		}

		// Token: 0x06002AC3 RID: 10947 RVA: 0x0008A9AC File Offset: 0x00088BAC
		public ValueEval GetAreaEval(int firstRowIndex, int firstColumnIndex, int lastRowIndex, int lastColumnIndex)
		{
			SheetRangeEvaluator refEvaluatorForCurrentSheet = this.GetRefEvaluatorForCurrentSheet();
			return new LazyAreaEval(firstRowIndex, firstColumnIndex, lastRowIndex, lastColumnIndex, refEvaluatorForCurrentSheet);
		}

		// Token: 0x06002AC4 RID: 10948 RVA: 0x0008A9CC File Offset: 0x00088BCC
		public ValueEval GetArea3DEval(Area3DPtg aptg)
		{
			SheetRangeEvaluator evaluator = this.CreateExternSheetRefEvaluator(aptg.ExternSheetIndex);
			return new LazyAreaEval(aptg.FirstRow, aptg.FirstColumn, aptg.LastRow, aptg.LastColumn, evaluator);
		}

		// Token: 0x06002AC5 RID: 10949 RVA: 0x0008AA04 File Offset: 0x00088C04
		public ValueEval GetArea3DEval(Area3DPxg aptg)
		{
			SheetRangeEvaluator evaluator = this.CreateExternSheetRefEvaluator(aptg.SheetName, aptg.LastSheetName, aptg.ExternalWorkbookNumber);
			return new LazyAreaEval(aptg.FirstRow, aptg.FirstColumn, aptg.LastRow, aptg.LastColumn, evaluator);
		}

		// Token: 0x06002AC6 RID: 10950 RVA: 0x0008AA48 File Offset: 0x00088C48
		public ValueEval GetNameXEval(NameXPtg nameXPtg)
		{
			ExternalSheet externalSheet = this._workbook.GetExternalSheet(nameXPtg.SheetRefIndex);
			if (externalSheet == null || externalSheet.WorkbookName == null)
			{
				return this.GetLocalNameXEval(nameXPtg);
			}
			string workbookName = externalSheet.WorkbookName;
			ExternalName externalName = this._workbook.GetExternalName(nameXPtg.SheetRefIndex, nameXPtg.NameIndex);
			return this.GetExternalNameXEval(externalName, workbookName);
		}

		// Token: 0x06002AC7 RID: 10951 RVA: 0x0008AAA4 File Offset: 0x00088CA4
		public ValueEval GetNameXEval(NameXPxg nameXPxg)
		{
			ExternalSheet externalSheet = this._workbook.GetExternalSheet(nameXPxg.SheetName, null, nameXPxg.ExternalWorkbookNumber);
			if (externalSheet == null || externalSheet.WorkbookName == null)
			{
				return this.GetLocalNameXEval(nameXPxg);
			}
			string workbookName = externalSheet.WorkbookName;
			ExternalName externalName = this._workbook.GetExternalName(nameXPxg.NameName, nameXPxg.SheetName, nameXPxg.ExternalWorkbookNumber);
			return this.GetExternalNameXEval(externalName, workbookName);
		}

		// Token: 0x06002AC8 RID: 10952 RVA: 0x0008AB0C File Offset: 0x00088D0C
		private ValueEval GetLocalNameXEval(NameXPxg nameXPxg)
		{
			int sheetIndex = -1;
			if (nameXPxg.SheetName != null)
			{
				sheetIndex = this._workbook.GetSheetIndex(nameXPxg.SheetName);
			}
			string nameName = nameXPxg.NameName;
			IEvaluationName name = this._workbook.GetName(nameName, sheetIndex);
			if (name != null)
			{
				return new ExternalNameEval(name);
			}
			return new FunctionNameEval(nameName);
		}

		// Token: 0x06002AC9 RID: 10953 RVA: 0x0008AB5C File Offset: 0x00088D5C
		private ValueEval GetLocalNameXEval(NameXPtg nameXPtg)
		{
			string text = this._workbook.ResolveNameXText(nameXPtg);
			int num = text.IndexOf('!');
			IEvaluationName name2;
			if (num > -1)
			{
				string sheetName = text.Substring(0, num);
				string name = text.Substring(num + 1);
				name2 = this._workbook.GetName(name, this._workbook.GetSheetIndex(sheetName));
			}
			else
			{
				name2 = this._workbook.GetName(text, -1);
			}
			if (name2 != null)
			{
				return new ExternalNameEval(name2);
			}
			return new FunctionNameEval(text);
		}

		// Token: 0x06002ACA RID: 10954 RVA: 0x0008ABD4 File Offset: 0x00088DD4
		private ValueEval GetExternalNameXEval(ExternalName externName, string workbookName)
		{
			ValueEval ref_INVALID;
			try
			{
				WorkbookEvaluator otherWorkbookEvaluator = this._bookEvaluator.GetOtherWorkbookEvaluator(workbookName);
				IEvaluationName name = otherWorkbookEvaluator.GetName(externName.Name, externName.Ix - 1);
				if (name != null && name.HasFormula)
				{
					if (name.NameDefinition.Length > 1)
					{
						throw new Exception("Complex name formulas not supported yet");
					}
					OperationEvaluationContext operationEvaluationContext = new OperationEvaluationContext(otherWorkbookEvaluator, otherWorkbookEvaluator.Workbook, -1, -1, -1, this._tracker);
					Ptg ptg = name.NameDefinition[0];
					if (ptg is Ref3DPtg)
					{
						Ref3DPtg rptg = (Ref3DPtg)ptg;
						return operationEvaluationContext.GetRef3DEval(rptg);
					}
					if (ptg is Ref3DPxg)
					{
						Ref3DPxg rptg2 = (Ref3DPxg)ptg;
						return operationEvaluationContext.GetRef3DEval(rptg2);
					}
					if (ptg is Area3DPtg)
					{
						Area3DPtg aptg = (Area3DPtg)ptg;
						return operationEvaluationContext.GetArea3DEval(aptg);
					}
					if (ptg is Area3DPxg)
					{
						Area3DPxg aptg2 = (Area3DPxg)ptg;
						return operationEvaluationContext.GetArea3DEval(aptg2);
					}
				}
				ref_INVALID = ErrorEval.REF_INVALID;
			}
			catch (WorkbookNotFoundException)
			{
				ref_INVALID = ErrorEval.REF_INVALID;
			}
			return ref_INVALID;
		}

		// Token: 0x040013F2 RID: 5106
		public static readonly FreeRefFunction UDF = UserDefinedFunction.instance;

		// Token: 0x040013F3 RID: 5107
		private IEvaluationWorkbook _workbook;

		// Token: 0x040013F4 RID: 5108
		private int _sheetIndex;

		// Token: 0x040013F5 RID: 5109
		private int _rowIndex;

		// Token: 0x040013F6 RID: 5110
		private int _columnIndex;

		// Token: 0x040013F7 RID: 5111
		private EvaluationTracker _tracker;

		// Token: 0x040013F8 RID: 5112
		private WorkbookEvaluator _bookEvaluator;
	}
}
