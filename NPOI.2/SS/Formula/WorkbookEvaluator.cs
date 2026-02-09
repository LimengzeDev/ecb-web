using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.HSSF.Record.Formula;
using NPOI.HSSF.Record.Formula.Eval;
using NPOI.HSSF.Record.Formula.Functions;
using NPOI.HSSF.Record.Formula.Udf;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.SS.Formula
{
	// Token: 0x020003DF RID: 991
	public class WorkbookEvaluator
	{
		// Token: 0x060023D5 RID: 9173 RVA: 0x0006B69A File Offset: 0x0006989A
		public WorkbookEvaluator(EvaluationWorkbook workbook, IStabilityClassifier stabilityClassifier, UDFFinder udfFinder) : this(workbook, null, stabilityClassifier, udfFinder)
		{
		}

		// Token: 0x060023D6 RID: 9174 RVA: 0x0006B6A8 File Offset: 0x000698A8
		public WorkbookEvaluator(EvaluationWorkbook workbook, IEvaluationListener evaluationListener, IStabilityClassifier stabilityClassifier, UDFFinder udfFinder)
		{
			this._workbook = workbook;
			this._evaluationListener = evaluationListener;
			this._cache = new EvaluationCache(evaluationListener);
			this._sheetIndexesBySheet = new Hashtable();
			this._sheetIndexesByName = new Dictionary<string, int>();
			this._collaboratingWorkbookEnvironment = CollaboratingWorkbooksEnvironment.EMPTY;
			this._workbookIx = 0;
			this._stabilityClassifier = stabilityClassifier;
			this._udfFinder = ((udfFinder == null) ? UDFFinder.DEFAULT : udfFinder);
		}

		// Token: 0x060023D7 RID: 9175 RVA: 0x0006B717 File Offset: 0x00069917
		public string GetSheetName(int sheetIndex)
		{
			return this._workbook.GetSheetName(sheetIndex);
		}

		// Token: 0x060023D8 RID: 9176 RVA: 0x0006B725 File Offset: 0x00069925
		public WorkbookEvaluator GetOtherWorkbookEvaluator(string workbookName)
		{
			return this._collaboratingWorkbookEnvironment.GetWorkbookEvaluator(workbookName);
		}

		// Token: 0x060023D9 RID: 9177 RVA: 0x0006B733 File Offset: 0x00069933
		internal EvaluationSheet GetSheet(int sheetIndex)
		{
			return this._workbook.GetSheet(sheetIndex);
		}

		// Token: 0x060023DA RID: 9178 RVA: 0x0006B741 File Offset: 0x00069941
		private static bool IsDebugLogEnabled()
		{
			return false;
		}

		// Token: 0x060023DB RID: 9179 RVA: 0x0006B744 File Offset: 0x00069944
		private static void LogDebug(string s)
		{
			if (WorkbookEvaluator.IsDebugLogEnabled())
			{
				Console.WriteLine(s);
			}
		}

		// Token: 0x060023DC RID: 9180 RVA: 0x0006B753 File Offset: 0x00069953
		public void AttachToEnvironment(CollaboratingWorkbooksEnvironment collaboratingWorkbooksEnvironment, EvaluationCache cache, int workbookIx)
		{
			this._collaboratingWorkbookEnvironment = collaboratingWorkbooksEnvironment;
			this._cache = cache;
			this._workbookIx = workbookIx;
		}

		// Token: 0x060023DD RID: 9181 RVA: 0x0006B76A File Offset: 0x0006996A
		public CollaboratingWorkbooksEnvironment GetEnvironment()
		{
			return this._collaboratingWorkbookEnvironment;
		}

		// Token: 0x060023DE RID: 9182 RVA: 0x0006B772 File Offset: 0x00069972
		public void DetachFromEnvironment()
		{
			this._collaboratingWorkbookEnvironment = CollaboratingWorkbooksEnvironment.EMPTY;
			this._cache = new EvaluationCache(this._evaluationListener);
			this._workbookIx = 0;
		}

		// Token: 0x060023DF RID: 9183 RVA: 0x0006B797 File Offset: 0x00069997
		public IEvaluationListener GetEvaluationListener()
		{
			return this._evaluationListener;
		}

		// Token: 0x060023E0 RID: 9184 RVA: 0x0006B79F File Offset: 0x0006999F
		public void ClearAllCachedResultValues()
		{
			this._cache.Clear();
			this._sheetIndexesBySheet.Clear();
		}

		// Token: 0x060023E1 RID: 9185 RVA: 0x0006B7B8 File Offset: 0x000699B8
		public void NotifyUpdateCell(EvaluationCell cell)
		{
			int sheetIndex = this.GetSheetIndex(cell.Sheet);
			this._cache.NotifyUpdateCell(this._workbookIx, sheetIndex, cell);
		}

		// Token: 0x060023E2 RID: 9186 RVA: 0x0006B7E8 File Offset: 0x000699E8
		public void NotifyDeleteCell(EvaluationCell cell)
		{
			int sheetIndex = this.GetSheetIndex(cell.Sheet);
			this._cache.NotifyDeleteCell(this._workbookIx, sheetIndex, cell);
		}

		// Token: 0x060023E3 RID: 9187 RVA: 0x0006B818 File Offset: 0x00069A18
		public int GetSheetIndex(EvaluationSheet sheet)
		{
			object obj = this._sheetIndexesBySheet[sheet];
			if (obj == null)
			{
				int sheetIndex = this._workbook.GetSheetIndex(sheet);
				if (sheetIndex < 0)
				{
					throw new Exception("Specified sheet from a different book");
				}
				obj = sheetIndex;
				this._sheetIndexesBySheet[sheet] = obj;
			}
			return (int)obj;
		}

		// Token: 0x060023E4 RID: 9188 RVA: 0x0006B86C File Offset: 0x00069A6C
		public int GetSheetIndex(string sheetName)
		{
			int num;
			if (this._sheetIndexesByName.ContainsKey(sheetName))
			{
				num = this._sheetIndexesByName[sheetName];
			}
			else
			{
				int sheetIndex = this._workbook.GetSheetIndex(sheetName);
				if (sheetIndex < 0)
				{
					return -1;
				}
				num = sheetIndex;
				this._sheetIndexesByName[sheetName] = num;
			}
			return num;
		}

		// Token: 0x060023E5 RID: 9189 RVA: 0x0006B8BC File Offset: 0x00069ABC
		public ValueEval Evaluate(EvaluationCell srcCell)
		{
			int sheetIndex = this.GetSheetIndex(srcCell.Sheet);
			return this.EvaluateAny(srcCell, sheetIndex, srcCell.RowIndex, srcCell.ColumnIndex, new EvaluationTracker(this._cache));
		}

		// Token: 0x060023E6 RID: 9190 RVA: 0x0006B8F8 File Offset: 0x00069AF8
		private ValueEval EvaluateAny(EvaluationCell srcCell, int sheetIndex, int rowIndex, int columnIndex, EvaluationTracker tracker)
		{
			if (srcCell == null || srcCell.CellType != CellType.FORMULA)
			{
				ValueEval valueFromNonFormulaCell = WorkbookEvaluator.GetValueFromNonFormulaCell(srcCell);
				tracker.AcceptPlainValueDependency(this._workbookIx, sheetIndex, rowIndex, columnIndex, valueFromNonFormulaCell);
				return valueFromNonFormulaCell;
			}
			FormulaCellCacheEntry orCreateFormulaCellEntry = this._cache.GetOrCreateFormulaCellEntry(srcCell);
			tracker.AcceptFormulaDependency(orCreateFormulaCellEntry);
			IEvaluationListener evaluationListener = this._evaluationListener;
			if (orCreateFormulaCellEntry.GetValue() == null)
			{
				if (!tracker.StartEvaluate(orCreateFormulaCellEntry))
				{
					return ErrorEval.CIRCULAR_REF_ERROR;
				}
				OperationEvaluationContext ec = new OperationEvaluationContext(this, this._workbook, sheetIndex, rowIndex, columnIndex, tracker);
				try
				{
					Ptg[] formulaTokens = this._workbook.GetFormulaTokens(srcCell);
					ValueEval result;
					if (evaluationListener == null)
					{
						result = this.EvaluateFormula(ec, formulaTokens);
					}
					else
					{
						evaluationListener.OnStartEvaluate(srcCell, orCreateFormulaCellEntry);
						result = this.EvaluateFormula(ec, formulaTokens);
						evaluationListener.OnEndEvaluate(orCreateFormulaCellEntry, result);
					}
					tracker.UpdateCacheResult(result);
					goto IL_D6;
				}
				finally
				{
					tracker.EndEvaluate(orCreateFormulaCellEntry);
				}
				goto IL_BC;
				IL_D6:
				if (WorkbookEvaluator.IsDebugLogEnabled())
				{
					string sheetName = this.GetSheetName(sheetIndex);
					CellReference cellReference = new CellReference(rowIndex, columnIndex);
					WorkbookEvaluator.LogDebug(string.Concat(new string[]
					{
						"Evaluated ",
						sheetName,
						"!",
						cellReference.FormatAsString(),
						" To ",
						orCreateFormulaCellEntry.GetValue().ToString()
					}));
				}
				return orCreateFormulaCellEntry.GetValue();
			}
			IL_BC:
			if (evaluationListener != null)
			{
				evaluationListener.OnCacheHit(sheetIndex, rowIndex, columnIndex, orCreateFormulaCellEntry.GetValue());
			}
			return orCreateFormulaCellEntry.GetValue();
		}

		// Token: 0x060023E7 RID: 9191 RVA: 0x0006BA5C File Offset: 0x00069C5C
		internal static ValueEval GetValueFromNonFormulaCell(EvaluationCell cell)
		{
			if (cell == null)
			{
				return BlankEval.instance;
			}
			CellType cellType = cell.CellType;
			switch (cellType)
			{
			case CellType.NUMERIC:
				return new NumberEval(cell.NumericCellValue);
			case CellType.STRING:
				return new StringEval(cell.StringCellValue);
			case CellType.BLANK:
				return BlankEval.instance;
			case CellType.BOOLEAN:
				return BoolEval.ValueOf(cell.BooleanCellValue);
			case CellType.ERROR:
				return ErrorEval.ValueOf(cell.ErrorCellValue);
			}
			throw new Exception("Unexpected cell type (" + cellType + ")");
		}

		// Token: 0x060023E8 RID: 9192 RVA: 0x0006BAEC File Offset: 0x00069CEC
		public ValueEval EvaluateFormula(OperationEvaluationContext ec, Ptg[] ptgs)
		{
			Stack<ValueEval> stack = new Stack<ValueEval>();
			int i = 0;
			int num = ptgs.Length;
			while (i < num)
			{
				Ptg ptg = ptgs[i];
				if (!(ptg is AttrPtg))
				{
					goto IL_1EB;
				}
				AttrPtg attrPtg = (AttrPtg)ptg;
				if (attrPtg.IsSum)
				{
					byte pNumOperands = 1;
					ptg = new FuncVarPtg("SUM", pNumOperands);
				}
				if (attrPtg.IsOptimizedChoose)
				{
					ValueEval arg = stack.Pop();
					int[] jumpTable = attrPtg.JumpTable;
					int num2 = jumpTable.Length;
					int num4;
					try
					{
						int num3 = Choose.EvaluateFirstArg(arg, ec.RowIndex, ec.ColumnIndex);
						if (num3 < 1 || num3 > num2)
						{
							stack.Push(ErrorEval.VALUE_INVALID);
							num4 = attrPtg.ChooseFuncOffset + 4;
						}
						else
						{
							num4 = jumpTable[num3 - 1];
						}
					}
					catch (EvaluationException ex)
					{
						stack.Push(ex.GetErrorEval());
						num4 = attrPtg.ChooseFuncOffset + 4;
					}
					num4 -= num2 * 2 + 2;
					i += WorkbookEvaluator.CountTokensToBeSkipped(ptgs, i, num4);
				}
				else if (attrPtg.IsOptimizedIf)
				{
					ValueEval arg2 = stack.Pop();
					bool flag;
					try
					{
						flag = If.EvaluateFirstArg(arg2, ec.RowIndex, ec.ColumnIndex);
					}
					catch (EvaluationException ex2)
					{
						stack.Push(ex2.GetErrorEval());
						int distInBytes = (int)attrPtg.Data;
						i += WorkbookEvaluator.CountTokensToBeSkipped(ptgs, i, distInBytes);
						attrPtg = (AttrPtg)ptgs[i];
						distInBytes = (int)(attrPtg.Data + 1);
						i += WorkbookEvaluator.CountTokensToBeSkipped(ptgs, i, distInBytes);
						goto IL_285;
					}
					if (!flag)
					{
						int data = (int)attrPtg.Data;
						i += WorkbookEvaluator.CountTokensToBeSkipped(ptgs, i, data);
						Ptg ptg2 = ptgs[i + 1];
						if (ptgs[i] is AttrPtg && ptg2 is FuncVarPtg)
						{
							i++;
							stack.Push(BoolEval.FALSE);
						}
					}
				}
				else
				{
					if (!attrPtg.IsSkip)
					{
						goto IL_1EB;
					}
					int distInBytes2 = (int)(attrPtg.Data + 1);
					i += WorkbookEvaluator.CountTokensToBeSkipped(ptgs, i, distInBytes2);
					if (stack.Peek() == MissingArgEval.instance)
					{
						stack.Pop();
						stack.Push(BlankEval.instance);
					}
				}
				IL_285:
				i++;
				continue;
				IL_1EB:
				if (ptg is ControlPtg || ptg is MemFuncPtg || ptg is MemErrPtg)
				{
					goto IL_285;
				}
				ValueEval valueEval2;
				if (ptg is OperationPtg)
				{
					OperationPtg operationPtg = (OperationPtg)ptg;
					if (operationPtg is UnionPtg)
					{
						goto IL_285;
					}
					int numberOfOperands = operationPtg.NumberOfOperands;
					ValueEval[] array = new ValueEval[numberOfOperands];
					for (int j = numberOfOperands - 1; j >= 0; j--)
					{
						ValueEval valueEval = stack.Pop();
						array[j] = valueEval;
					}
					valueEval2 = OperationEvaluatorFactory.Evaluate(operationPtg, array, ec);
				}
				else
				{
					valueEval2 = this.GetEvalForPtg(ptg, ec);
				}
				if (valueEval2 == null)
				{
					throw new Exception("Evaluation result must not be null");
				}
				stack.Push(valueEval2);
				goto IL_285;
			}
			ValueEval valueEval3 = stack.Pop();
			if (stack.Count != 0)
			{
				throw new InvalidOperationException("evaluation stack not empty");
			}
			valueEval3 = WorkbookEvaluator.DereferenceValue(valueEval3, ec.RowIndex, ec.ColumnIndex);
			if (valueEval3 == BlankEval.instance)
			{
				return NumberEval.ZERO;
			}
			return valueEval3;
		}

		// Token: 0x060023E9 RID: 9193 RVA: 0x0006BDE8 File Offset: 0x00069FE8
		private static int CountTokensToBeSkipped(Ptg[] ptgs, int startIndex, int distInBytes)
		{
			int num = distInBytes;
			int num2 = startIndex;
			while (num != 0)
			{
				num2++;
				num -= ptgs[num2].Size;
				if (num < 0)
				{
					throw new Exception("Bad skip distance (wrong token size calculation).");
				}
				if (num2 >= ptgs.Length)
				{
					throw new Exception("Skip distance too far (ran out of formula tokens).");
				}
			}
			return num2 - startIndex;
		}

		// Token: 0x060023EA RID: 9194 RVA: 0x0006BE30 File Offset: 0x0006A030
		private static ValueEval DereferenceValue(ValueEval evaluationResult, int srcRowNum, int srcColNum)
		{
			if (evaluationResult is RefEval)
			{
				RefEval refEval = (RefEval)evaluationResult;
				return refEval.InnerValueEval;
			}
			if (!(evaluationResult is AreaEval))
			{
				return evaluationResult;
			}
			AreaEval areaEval = (AreaEval)evaluationResult;
			if (areaEval.IsRow)
			{
				if (areaEval.IsColumn)
				{
					return areaEval.GetRelativeValue(0, 0);
				}
				return areaEval.GetValueAt(areaEval.FirstRow, srcColNum);
			}
			else
			{
				if (areaEval.IsColumn)
				{
					return areaEval.GetValueAt(srcRowNum, areaEval.FirstColumn);
				}
				return ErrorEval.VALUE_INVALID;
			}
		}

		// Token: 0x060023EB RID: 9195 RVA: 0x0006BEA8 File Offset: 0x0006A0A8
		private ValueEval GetEvalForPtg(Ptg ptg, OperationEvaluationContext ec)
		{
			if (ptg is NamePtg)
			{
				NamePtg namePtg = (NamePtg)ptg;
				EvaluationName name = this._workbook.GetName(namePtg);
				if (name.IsFunctionName)
				{
					return new NameEval(name.NameText);
				}
				if (name.HasFormula)
				{
					return this.EvaluateNameFormula(name.NameDefinition, ec);
				}
				throw new Exception("Don't now how To evalate name '" + name.NameText + "'");
			}
			else
			{
				if (ptg is NameXPtg)
				{
					return new NameXEval((NameXPtg)ptg);
				}
				if (ptg is IntPtg)
				{
					return new NumberEval((double)((IntPtg)ptg).Value);
				}
				if (ptg is NumberPtg)
				{
					return new NumberEval(((NumberPtg)ptg).Value);
				}
				if (ptg is StringPtg)
				{
					return new StringEval(((StringPtg)ptg).Value);
				}
				if (ptg is BoolPtg)
				{
					return BoolEval.ValueOf(((BoolPtg)ptg).Value);
				}
				if (ptg is ErrPtg)
				{
					return ErrorEval.ValueOf(((ErrPtg)ptg).ErrorCode);
				}
				if (ptg is MissingArgPtg)
				{
					return MissingArgEval.instance;
				}
				if (ptg is AreaErrPtg || ptg is RefErrorPtg || ptg is DeletedArea3DPtg || ptg is DeletedRef3DPtg)
				{
					return ErrorEval.REF_INVALID;
				}
				if (ptg is Ref3DPtg)
				{
					Ref3DPtg ref3DPtg = (Ref3DPtg)ptg;
					return ec.GetRef3DEval(ref3DPtg.Row, ref3DPtg.Column, ref3DPtg.ExternSheetIndex);
				}
				if (ptg is Area3DPtg)
				{
					Area3DPtg area3DPtg = (Area3DPtg)ptg;
					return ec.GetArea3DEval(area3DPtg.FirstRow, area3DPtg.FirstColumn, area3DPtg.LastRow, area3DPtg.LastColumn, area3DPtg.ExternSheetIndex);
				}
				if (ptg is RefPtg)
				{
					RefPtg refPtg = (RefPtg)ptg;
					return ec.GetRefEval(refPtg.Row, refPtg.Column);
				}
				if (ptg is AreaPtg)
				{
					AreaPtg areaPtg = (AreaPtg)ptg;
					return ec.GetAreaEval(areaPtg.FirstRow, areaPtg.FirstColumn, areaPtg.LastRow, areaPtg.LastColumn);
				}
				if (ptg is UnknownPtg)
				{
					throw new Exception("UnknownPtg not allowed");
				}
				throw new Exception("Unexpected ptg class (" + ptg.GetType().Name + ")");
			}
		}

		// Token: 0x060023EC RID: 9196 RVA: 0x0006C0C2 File Offset: 0x0006A2C2
		private ValueEval EvaluateNameFormula(Ptg[] ptgs, OperationEvaluationContext ec)
		{
			if (ptgs.Length > 1)
			{
				throw new Exception("Complex name formulas not supported yet");
			}
			return this.GetEvalForPtg(ptgs[0], ec);
		}

		// Token: 0x060023ED RID: 9197 RVA: 0x0006C0E0 File Offset: 0x0006A2E0
		public ValueEval EvaluateReference(EvaluationSheet sheet, int sheetIndex, int rowIndex, int columnIndex, EvaluationTracker tracker)
		{
			EvaluationCell cell = sheet.GetCell(rowIndex, columnIndex);
			return this.EvaluateAny(cell, sheetIndex, rowIndex, columnIndex, tracker);
		}

		// Token: 0x060023EE RID: 9198 RVA: 0x0006C104 File Offset: 0x0006A304
		public FreeRefFunction FindUserDefinedFunction(string functionName)
		{
			return this._udfFinder.FindFunction(functionName);
		}

		// Token: 0x040010EE RID: 4334
		private EvaluationWorkbook _workbook;

		// Token: 0x040010EF RID: 4335
		private EvaluationCache _cache;

		// Token: 0x040010F0 RID: 4336
		private int _workbookIx;

		// Token: 0x040010F1 RID: 4337
		private IEvaluationListener _evaluationListener;

		// Token: 0x040010F2 RID: 4338
		private Hashtable _sheetIndexesBySheet;

		// Token: 0x040010F3 RID: 4339
		private Dictionary<string, int> _sheetIndexesByName;

		// Token: 0x040010F4 RID: 4340
		private CollaboratingWorkbooksEnvironment _collaboratingWorkbookEnvironment;

		// Token: 0x040010F5 RID: 4341
		private IStabilityClassifier _stabilityClassifier;

		// Token: 0x040010F6 RID: 4342
		private UDFFinder _udfFinder;
	}
}
