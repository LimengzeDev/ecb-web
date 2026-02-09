using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using NPOI.SS.Formula.Atp;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Formula.Functions;
using NPOI.SS.Formula.PTG;
using NPOI.SS.Formula.Udf;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.SS.Formula
{
	// Token: 0x02000514 RID: 1300
	public class WorkbookEvaluator
	{
		// Token: 0x06002CA3 RID: 11427 RVA: 0x0008EA25 File Offset: 0x0008CC25
		public WorkbookEvaluator(IEvaluationWorkbook workbook, IStabilityClassifier stabilityClassifier, UDFFinder udfFinder) : this(workbook, null, stabilityClassifier, udfFinder)
		{
		}

		// Token: 0x06002CA4 RID: 11428 RVA: 0x0008EA34 File Offset: 0x0008CC34
		public WorkbookEvaluator(IEvaluationWorkbook workbook, IEvaluationListener evaluationListener, IStabilityClassifier stabilityClassifier, UDFFinder udfFinder)
		{
			this._workbook = workbook;
			this._evaluationListener = evaluationListener;
			this._cache = new EvaluationCache(evaluationListener);
			this._sheetIndexesBySheet = new Hashtable();
			this._sheetIndexesByName = new Dictionary<string, int>();
			this._collaboratingWorkbookEnvironment = CollaboratingWorkbooksEnvironment.EMPTY;
			this._workbookIx = 0;
			this._stabilityClassifier = stabilityClassifier;
			AggregatingUDFFinder aggregatingUDFFinder = (workbook == null) ? null : ((AggregatingUDFFinder)workbook.GetUDFFinder());
			if (aggregatingUDFFinder != null && udfFinder != null)
			{
				aggregatingUDFFinder.Add(udfFinder);
			}
			this._udfFinder = aggregatingUDFFinder;
		}

		// Token: 0x06002CA5 RID: 11429 RVA: 0x0008EACF File Offset: 0x0008CCCF
		public string GetSheetName(int sheetIndex)
		{
			return this._workbook.GetSheetName(sheetIndex);
		}

		// Token: 0x06002CA6 RID: 11430 RVA: 0x0008EADD File Offset: 0x0008CCDD
		public WorkbookEvaluator GetOtherWorkbookEvaluator(string workbookName)
		{
			return this._collaboratingWorkbookEnvironment.GetWorkbookEvaluator(workbookName);
		}

		// Token: 0x17000C7E RID: 3198
		// (get) Token: 0x06002CA7 RID: 11431 RVA: 0x0008EAEB File Offset: 0x0008CCEB
		internal IEvaluationWorkbook Workbook
		{
			get
			{
				return this._workbook;
			}
		}

		// Token: 0x06002CA8 RID: 11432 RVA: 0x0008EAF3 File Offset: 0x0008CCF3
		internal IEvaluationSheet GetSheet(int sheetIndex)
		{
			return this._workbook.GetSheet(sheetIndex);
		}

		// Token: 0x06002CA9 RID: 11433 RVA: 0x0008EB04 File Offset: 0x0008CD04
		internal IEvaluationName GetName(string name, int sheetIndex)
		{
			return this._workbook.GetName(name, sheetIndex);
		}

		// Token: 0x06002CAA RID: 11434 RVA: 0x0008EB20 File Offset: 0x0008CD20
		private static bool IsDebugLogEnabled()
		{
			return false;
		}

		// Token: 0x06002CAB RID: 11435 RVA: 0x0008EB23 File Offset: 0x0008CD23
		private static bool IsInfoLogEnabled()
		{
			return true;
		}

		// Token: 0x06002CAC RID: 11436 RVA: 0x0008EB26 File Offset: 0x0008CD26
		private static void LogDebug(string s)
		{
			WorkbookEvaluator.IsDebugLogEnabled();
		}

		// Token: 0x06002CAD RID: 11437 RVA: 0x0008EB2E File Offset: 0x0008CD2E
		private static void LogInfo(string s)
		{
			if (WorkbookEvaluator.IsInfoLogEnabled())
			{
				Trace.WriteLine(s);
			}
		}

		// Token: 0x06002CAE RID: 11438 RVA: 0x0008EB3D File Offset: 0x0008CD3D
		public void AttachToEnvironment(CollaboratingWorkbooksEnvironment collaboratingWorkbooksEnvironment, EvaluationCache cache, int workbookIx)
		{
			this._collaboratingWorkbookEnvironment = collaboratingWorkbooksEnvironment;
			this._cache = cache;
			this._workbookIx = workbookIx;
		}

		// Token: 0x06002CAF RID: 11439 RVA: 0x0008EB54 File Offset: 0x0008CD54
		public CollaboratingWorkbooksEnvironment GetEnvironment()
		{
			return this._collaboratingWorkbookEnvironment;
		}

		// Token: 0x06002CB0 RID: 11440 RVA: 0x0008EB5C File Offset: 0x0008CD5C
		public void DetachFromEnvironment()
		{
			this._collaboratingWorkbookEnvironment = CollaboratingWorkbooksEnvironment.EMPTY;
			this._cache = new EvaluationCache(this._evaluationListener);
			this._workbookIx = 0;
		}

		// Token: 0x06002CB1 RID: 11441 RVA: 0x0008EB81 File Offset: 0x0008CD81
		public IEvaluationListener GetEvaluationListener()
		{
			return this._evaluationListener;
		}

		// Token: 0x06002CB2 RID: 11442 RVA: 0x0008EB89 File Offset: 0x0008CD89
		public void ClearAllCachedResultValues()
		{
			this._cache.Clear();
			this._sheetIndexesBySheet.Clear();
		}

		// Token: 0x06002CB3 RID: 11443 RVA: 0x0008EBA4 File Offset: 0x0008CDA4
		public void NotifyUpdateCell(IEvaluationCell cell)
		{
			int sheetIndex = this.GetSheetIndex(cell.Sheet);
			this._cache.NotifyUpdateCell(this._workbookIx, sheetIndex, cell);
		}

		// Token: 0x06002CB4 RID: 11444 RVA: 0x0008EBD4 File Offset: 0x0008CDD4
		public void NotifyDeleteCell(IEvaluationCell cell)
		{
			int sheetIndex = this.GetSheetIndex(cell.Sheet);
			this._cache.NotifyDeleteCell(this._workbookIx, sheetIndex, cell);
		}

		// Token: 0x06002CB5 RID: 11445 RVA: 0x0008EC04 File Offset: 0x0008CE04
		public int GetSheetIndex(IEvaluationSheet sheet)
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

		// Token: 0x06002CB6 RID: 11446 RVA: 0x0008EC57 File Offset: 0x0008CE57
		internal int GetSheetIndexByExternIndex(int externSheetIndex)
		{
			return this._workbook.ConvertFromExternSheetIndex(externSheetIndex);
		}

		// Token: 0x06002CB7 RID: 11447 RVA: 0x0008EC68 File Offset: 0x0008CE68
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

		// Token: 0x06002CB8 RID: 11448 RVA: 0x0008ECB8 File Offset: 0x0008CEB8
		public ValueEval Evaluate(IEvaluationCell srcCell)
		{
			int sheetIndex = this.GetSheetIndex(srcCell.Sheet);
			return this.EvaluateAny(srcCell, sheetIndex, srcCell.RowIndex, srcCell.ColumnIndex, new EvaluationTracker(this._cache));
		}

		// Token: 0x06002CB9 RID: 11449 RVA: 0x0008ECF4 File Offset: 0x0008CEF4
		private ValueEval EvaluateAny(IEvaluationCell srcCell, int sheetIndex, int rowIndex, int columnIndex, EvaluationTracker tracker)
		{
			bool flag = this._stabilityClassifier == null || !this._stabilityClassifier.IsCellFinal(sheetIndex, rowIndex, columnIndex);
			if (srcCell == null || srcCell.CellType != CellType.Formula)
			{
				ValueEval valueEval = WorkbookEvaluator.GetValueFromNonFormulaCell(srcCell);
				if (flag)
				{
					tracker.AcceptPlainValueDependency(this._workbookIx, sheetIndex, rowIndex, columnIndex, valueEval);
				}
				return valueEval;
			}
			FormulaCellCacheEntry orCreateFormulaCellEntry = this._cache.GetOrCreateFormulaCellEntry(srcCell);
			if (flag || orCreateFormulaCellEntry.IsInputSensitive)
			{
				tracker.AcceptFormulaDependency(orCreateFormulaCellEntry);
			}
			IEvaluationListener evaluationListener = this._evaluationListener;
			if (orCreateFormulaCellEntry.GetValue() == null)
			{
				if (!tracker.StartEvaluate(orCreateFormulaCellEntry))
				{
					return ErrorEval.CIRCULAR_REF_ERROR;
				}
				OperationEvaluationContext ec = new OperationEvaluationContext(this, this._workbook, sheetIndex, rowIndex, columnIndex, tracker);
				ValueEval valueEval;
				try
				{
					try
					{
						Ptg[] formulaTokens = this._workbook.GetFormulaTokens(srcCell);
						if (evaluationListener == null)
						{
							valueEval = this.EvaluateFormula(ec, formulaTokens);
						}
						else
						{
							evaluationListener.OnStartEvaluate(srcCell, orCreateFormulaCellEntry);
							valueEval = this.EvaluateFormula(ec, formulaTokens);
							evaluationListener.OnEndEvaluate(orCreateFormulaCellEntry, valueEval);
						}
						tracker.UpdateCacheResult(valueEval);
					}
					catch (NotImplementedException inner)
					{
						throw this.AddExceptionInfo(inner, sheetIndex, rowIndex, columnIndex);
					}
					catch (RuntimeException ex)
					{
						if (!(ex.InnerException is WorkbookNotFoundException) || !this._ignoreMissingWorkbooks)
						{
							throw ex;
						}
						WorkbookEvaluator.LogInfo(ex.InnerException.Message + " - Continuing with cached value!");
						switch (srcCell.CachedFormulaResultType)
						{
						case CellType.Numeric:
							valueEval = new NumberEval(srcCell.NumericCellValue);
							goto IL_1B8;
						case CellType.String:
							valueEval = new StringEval(srcCell.StringCellValue);
							goto IL_1B8;
						case CellType.Blank:
							valueEval = BlankEval.instance;
							goto IL_1B8;
						case CellType.Boolean:
							valueEval = BoolEval.ValueOf(srcCell.BooleanCellValue);
							goto IL_1B8;
						case CellType.Error:
							valueEval = ErrorEval.ValueOf(srcCell.ErrorCellValue);
							goto IL_1B8;
						}
						throw new RuntimeException("Unexpected cell type '" + srcCell.CellType + "' found!");
						IL_1B8:;
					}
					goto IL_1DF;
				}
				finally
				{
					tracker.EndEvaluate(orCreateFormulaCellEntry);
				}
				goto IL_1C5;
				IL_1DF:
				if (WorkbookEvaluator.IsDebugLogEnabled())
				{
					string sheetName = this.GetSheetName(sheetIndex);
					CellReference cellReference = new CellReference(rowIndex, columnIndex);
					WorkbookEvaluator.LogDebug(string.Concat(new object[]
					{
						"Evaluated ",
						sheetName,
						"!",
						cellReference.FormatAsString(),
						" To ",
						orCreateFormulaCellEntry.GetValue()
					}));
				}
				return valueEval;
			}
			IL_1C5:
			if (evaluationListener != null)
			{
				evaluationListener.OnCacheHit(sheetIndex, rowIndex, columnIndex, orCreateFormulaCellEntry.GetValue());
			}
			return orCreateFormulaCellEntry.GetValue();
		}

		// Token: 0x06002CBA RID: 11450 RVA: 0x0008EF94 File Offset: 0x0008D194
		private NotImplementedException AddExceptionInfo(NotImplementedException inner, int sheetIndex, int rowIndex, int columnIndex)
		{
			NotImplementedException result;
			try
			{
				string sheetName = this._workbook.GetSheetName(sheetIndex);
				CellReference cellReference = new CellReference(sheetName, rowIndex, columnIndex, false, false);
				string message = "Error evaluating cell " + cellReference.FormatAsString();
				result = new NotImplementedException(message, inner);
			}
			catch (Exception)
			{
				result = inner;
			}
			return result;
		}

		// Token: 0x06002CBB RID: 11451 RVA: 0x0008EFEC File Offset: 0x0008D1EC
		internal static ValueEval GetValueFromNonFormulaCell(IEvaluationCell cell)
		{
			if (cell == null)
			{
				return BlankEval.instance;
			}
			CellType cellType = cell.CellType;
			switch (cellType)
			{
			case CellType.Numeric:
				return new NumberEval(cell.NumericCellValue);
			case CellType.String:
				return new StringEval(cell.StringCellValue);
			case CellType.Blank:
				return BlankEval.instance;
			case CellType.Boolean:
				return BoolEval.ValueOf(cell.BooleanCellValue);
			case CellType.Error:
				return ErrorEval.ValueOf(cell.ErrorCellValue);
			}
			throw new Exception("Unexpected cell type (" + cellType + ")");
		}

		// Token: 0x06002CBC RID: 11452 RVA: 0x0008F07C File Offset: 0x0008D27C
		public ValueEval EvaluateFormula(OperationEvaluationContext ec, Ptg[] ptgs)
		{
			string text = "";
			if (this.dbgEvaluationOutputForNextEval)
			{
				this.dbgEvaluationOutputIndent = 1;
				this.dbgEvaluationOutputForNextEval = false;
			}
			if (this.dbgEvaluationOutputIndent > 0)
			{
				text = "                                                                                                    ";
				text = text.Substring(0, Math.Min(text.Length, this.dbgEvaluationOutputIndent * 2));
				this.EVAL_LOG.Log(5, string.Concat(new string[]
				{
					text,
					"- evaluateFormula('",
					ec.GetRefEvaluatorForCurrentSheet().SheetNameRange,
					"'/",
					new CellReference(ec.RowIndex, ec.ColumnIndex).FormatAsString(),
					"): ",
					Arrays.ToString(ptgs).Replace("\\Qorg.apache.poi.ss.formula.ptg.\\E", "")
				}));
				this.dbgEvaluationOutputIndent++;
			}
			Stack<ValueEval> stack = new Stack<ValueEval>();
			int i = 0;
			int num = ptgs.Length;
			while (i < num)
			{
				Ptg ptg = ptgs[i];
				if (this.dbgEvaluationOutputIndent > 0)
				{
					this.EVAL_LOG.Log(3, string.Concat(new object[]
					{
						text,
						"  * ptg ",
						i,
						": ",
						ptg.ToString()
					}));
				}
				if (!(ptg is AttrPtg))
				{
					goto IL_31B;
				}
				AttrPtg attrPtg = (AttrPtg)ptg;
				if (attrPtg.IsSum)
				{
					ptg = FuncVarPtg.SUM;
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
						goto IL_3F4;
					}
					if (!flag)
					{
						int data = (int)attrPtg.Data;
						i += WorkbookEvaluator.CountTokensToBeSkipped(ptgs, i, data);
						Ptg ptg2 = ptgs[i + 1];
						if (ptgs[i] is AttrPtg && ptg2 is FuncVarPtg && ((FuncVarPtg)ptg2).FunctionIndex == 1)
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
						goto IL_31B;
					}
					int distInBytes2 = (int)(attrPtg.Data + 1);
					i += WorkbookEvaluator.CountTokensToBeSkipped(ptgs, i, distInBytes2);
					if (stack.Peek() == MissingArgEval.instance)
					{
						stack.Pop();
						stack.Push(BlankEval.instance);
					}
				}
				IL_3F4:
				i++;
				continue;
				IL_31B:
				if (ptg is ControlPtg || ptg is MemFuncPtg || ptg is MemAreaPtg || ptg is MemErrPtg)
				{
					goto IL_3F4;
				}
				ValueEval valueEval2;
				if (ptg is OperationPtg)
				{
					OperationPtg operationPtg = (OperationPtg)ptg;
					if (operationPtg is UnionPtg)
					{
						goto IL_3F4;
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
				if (this.dbgEvaluationOutputIndent > 0)
				{
					this.EVAL_LOG.Log(3, text + "    = " + valueEval2.ToString());
					goto IL_3F4;
				}
				goto IL_3F4;
			}
			ValueEval evaluationResult = stack.Pop();
			if (stack.Count != 0)
			{
				throw new InvalidOperationException("evaluation stack not empty");
			}
			ValueEval valueEval3 = WorkbookEvaluator.DereferenceResult(evaluationResult, ec.RowIndex, ec.ColumnIndex);
			if (this.dbgEvaluationOutputIndent > 0)
			{
				this.EVAL_LOG.Log(3, string.Concat(new string[]
				{
					text,
					"finshed eval of ",
					new CellReference(ec.RowIndex, ec.ColumnIndex).FormatAsString(),
					": ",
					valueEval3.ToString()
				}));
				this.dbgEvaluationOutputIndent--;
				if (this.dbgEvaluationOutputIndent == 1)
				{
					this.dbgEvaluationOutputIndent = -1;
				}
			}
			return valueEval3;
		}

		// Token: 0x06002CBD RID: 11453 RVA: 0x0008F554 File Offset: 0x0008D754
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

		// Token: 0x06002CBE RID: 11454 RVA: 0x0008F59C File Offset: 0x0008D79C
		public static ValueEval DereferenceResult(ValueEval evaluationResult, int srcRowNum, int srcColNum)
		{
			ValueEval singleValue;
			try
			{
				singleValue = OperandResolver.GetSingleValue(evaluationResult, srcRowNum, srcColNum);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			if (singleValue == BlankEval.instance)
			{
				return NumberEval.ZERO;
			}
			return singleValue;
		}

		// Token: 0x06002CBF RID: 11455 RVA: 0x0008F5E0 File Offset: 0x0008D7E0
		private ValueEval GetEvalForPtg(Ptg ptg, OperationEvaluationContext ec)
		{
			if (ptg is NamePtg)
			{
				NamePtg namePtg = (NamePtg)ptg;
				IEvaluationName name = this._workbook.GetName(namePtg);
				return this.GetEvalForNameRecord(name, ec);
			}
			if (ptg is NameXPtg)
			{
				return this.ProcessNameEval(ec.GetNameXEval((NameXPtg)ptg), ec);
			}
			if (ptg is NameXPxg)
			{
				return this.ProcessNameEval(ec.GetNameXEval((NameXPxg)ptg), ec);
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
				return ec.GetRef3DEval((Ref3DPtg)ptg);
			}
			if (ptg is Ref3DPxg)
			{
				return ec.GetRef3DEval((Ref3DPxg)ptg);
			}
			if (ptg is Area3DPtg)
			{
				return ec.GetArea3DEval((Area3DPtg)ptg);
			}
			if (ptg is Area3DPxg)
			{
				return ec.GetArea3DEval((Area3DPxg)ptg);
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
				throw new RuntimeException("UnknownPtg not allowed");
			}
			if (ptg is ExpPtg)
			{
				throw new RuntimeException("ExpPtg currently not supported");
			}
			throw new RuntimeException("Unexpected ptg class (" + ptg.GetType().Name + ")");
		}

		// Token: 0x06002CC0 RID: 11456 RVA: 0x0008F7E8 File Offset: 0x0008D9E8
		private ValueEval ProcessNameEval(ValueEval eval, OperationEvaluationContext ec)
		{
			if (eval is ExternalNameEval)
			{
				IEvaluationName name = ((ExternalNameEval)eval).Name;
				return this.GetEvalForNameRecord(name, ec);
			}
			return eval;
		}

		// Token: 0x06002CC1 RID: 11457 RVA: 0x0008F814 File Offset: 0x0008DA14
		private ValueEval GetEvalForNameRecord(IEvaluationName nameRecord, OperationEvaluationContext ec)
		{
			if (nameRecord.IsFunctionName)
			{
				return new FunctionNameEval(nameRecord.NameText);
			}
			if (nameRecord.HasFormula)
			{
				return this.EvaluateNameFormula(nameRecord.NameDefinition, ec);
			}
			throw new Exception("Don't now how to Evalate name '" + nameRecord.NameText + "'");
		}

		// Token: 0x06002CC2 RID: 11458 RVA: 0x0008F865 File Offset: 0x0008DA65
		internal ValueEval EvaluateNameFormula(Ptg[] ptgs, OperationEvaluationContext ec)
		{
			if (ptgs.Length == 1)
			{
				return this.GetEvalForPtg(ptgs[0], ec);
			}
			return this.EvaluateFormula(ec, ptgs);
		}

		// Token: 0x06002CC3 RID: 11459 RVA: 0x0008F880 File Offset: 0x0008DA80
		public ValueEval EvaluateReference(IEvaluationSheet sheet, int sheetIndex, int rowIndex, int columnIndex, EvaluationTracker tracker)
		{
			IEvaluationCell cell = sheet.GetCell(rowIndex, columnIndex);
			return this.EvaluateAny(cell, sheetIndex, rowIndex, columnIndex, tracker);
		}

		// Token: 0x06002CC4 RID: 11460 RVA: 0x0008F8A4 File Offset: 0x0008DAA4
		public FreeRefFunction FindUserDefinedFunction(string functionName)
		{
			return this._udfFinder.FindFunction(functionName);
		}

		// Token: 0x17000C7F RID: 3199
		// (get) Token: 0x06002CC5 RID: 11461 RVA: 0x0008F8B2 File Offset: 0x0008DAB2
		// (set) Token: 0x06002CC6 RID: 11462 RVA: 0x0008F8BA File Offset: 0x0008DABA
		public bool IgnoreMissingWorkbooks
		{
			get
			{
				return this._ignoreMissingWorkbooks;
			}
			set
			{
				this._ignoreMissingWorkbooks = value;
			}
		}

		// Token: 0x06002CC7 RID: 11463 RVA: 0x0008F8C4 File Offset: 0x0008DAC4
		public static List<string> GetSupportedFunctionNames()
		{
			List<string> list = new List<string>();
			list.AddRange(FunctionEval.GetSupportedFunctionNames());
			list.AddRange(AnalysisToolPak.GetSupportedFunctionNames());
			return list;
		}

		// Token: 0x06002CC8 RID: 11464 RVA: 0x0008F8F0 File Offset: 0x0008DAF0
		public static List<string> GetNotSupportedFunctionNames()
		{
			List<string> list = new List<string>();
			list.AddRange(FunctionEval.GetNotSupportedFunctionNames());
			list.AddRange(AnalysisToolPak.GetNotSupportedFunctionNames());
			return list;
		}

		// Token: 0x06002CC9 RID: 11465 RVA: 0x0008F91A File Offset: 0x0008DB1A
		public static void RegisterFunction(string name, FreeRefFunction func)
		{
			AnalysisToolPak.RegisterFunction(name, func);
		}

		// Token: 0x06002CCA RID: 11466 RVA: 0x0008F923 File Offset: 0x0008DB23
		public static void RegisterFunction(string name, Function func)
		{
			FunctionEval.RegisterFunction(name, func);
		}

		// Token: 0x17000C80 RID: 3200
		// (get) Token: 0x06002CCB RID: 11467 RVA: 0x0008F92C File Offset: 0x0008DB2C
		// (set) Token: 0x06002CCC RID: 11468 RVA: 0x0008F934 File Offset: 0x0008DB34
		public bool DebugEvaluationOutputForNextEval
		{
			get
			{
				return this.dbgEvaluationOutputForNextEval;
			}
			set
			{
				this.dbgEvaluationOutputForNextEval = value;
			}
		}

		// Token: 0x040014D8 RID: 5336
		private IEvaluationWorkbook _workbook;

		// Token: 0x040014D9 RID: 5337
		private EvaluationCache _cache;

		// Token: 0x040014DA RID: 5338
		private int _workbookIx;

		// Token: 0x040014DB RID: 5339
		private IEvaluationListener _evaluationListener;

		// Token: 0x040014DC RID: 5340
		private Hashtable _sheetIndexesBySheet;

		// Token: 0x040014DD RID: 5341
		private Dictionary<string, int> _sheetIndexesByName;

		// Token: 0x040014DE RID: 5342
		private CollaboratingWorkbooksEnvironment _collaboratingWorkbookEnvironment;

		// Token: 0x040014DF RID: 5343
		private IStabilityClassifier _stabilityClassifier;

		// Token: 0x040014E0 RID: 5344
		private UDFFinder _udfFinder;

		// Token: 0x040014E1 RID: 5345
		private bool _ignoreMissingWorkbooks;

		// Token: 0x040014E2 RID: 5346
		private bool dbgEvaluationOutputForNextEval;

		// Token: 0x040014E3 RID: 5347
		private POILogger EVAL_LOG = POILogFactory.GetLogger("POI.FormulaEval");

		// Token: 0x040014E4 RID: 5348
		private int dbgEvaluationOutputIndent = -1;
	}
}
