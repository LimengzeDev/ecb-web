using System;
using System.Text;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Formula;
using NPOI.SS.Formula;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200023D RID: 573
	public class DVConstraint
	{
		// Token: 0x060014E5 RID: 5349 RVA: 0x0003873A File Offset: 0x0003693A
		private DVConstraint(int validationType, int comparisonOperator, string formulaA, string formulaB, double value1, double value2, string[] excplicitListValues)
		{
			this._validationType = validationType;
			this._operator = comparisonOperator;
			this._formula1 = formulaA;
			this._formula2 = formulaB;
			this._value1 = value1;
			this._value2 = value2;
			this._explicitListValues = excplicitListValues;
		}

		// Token: 0x060014E6 RID: 5350 RVA: 0x00038777 File Offset: 0x00036977
		private DVConstraint(string listFormula, string[] excplicitListValues) : this(3, 0, listFormula, null, double.NaN, double.NaN, excplicitListValues)
		{
		}

		// Token: 0x060014E7 RID: 5351 RVA: 0x00038798 File Offset: 0x00036998
		public static DVConstraint CreateNumericConstraint(int validationType, int comparisonOperator, string expr1, string expr2)
		{
			switch (validationType)
			{
			case 0:
				if (expr1 != null || expr2 != null)
				{
					throw new ArgumentException("expr1 and expr2 must be null for validation type 'any'");
				}
				goto IL_6B;
			case 1:
			case 2:
			case 6:
				if (expr1 == null)
				{
					throw new ArgumentException("expr1 must be supplied");
				}
				DVConstraint.OperatorType.ValidateSecondArg(comparisonOperator, expr2);
				goto IL_6B;
			}
			throw new ArgumentException("Validation Type (" + validationType + ") not supported with this method");
			IL_6B:
			string formulaFromTextExpression = DVConstraint.getFormulaFromTextExpression(expr1);
			double value = (formulaFromTextExpression == null) ? DVConstraint.ConvertNumber(expr1) : double.NaN;
			string formulaFromTextExpression2 = DVConstraint.getFormulaFromTextExpression(expr2);
			double value2 = (formulaFromTextExpression2 == null) ? DVConstraint.ConvertNumber(expr2) : double.NaN;
			return new DVConstraint(validationType, comparisonOperator, formulaFromTextExpression, formulaFromTextExpression2, value, value2, null);
		}

		// Token: 0x060014E8 RID: 5352 RVA: 0x00038854 File Offset: 0x00036A54
		public static DVConstraint CreateFormulaListConstraint(string listFormula)
		{
			return new DVConstraint(listFormula, null);
		}

		// Token: 0x060014E9 RID: 5353 RVA: 0x0003885D File Offset: 0x00036A5D
		public static DVConstraint CreateExplicitListConstraint(string[] explicitListValues)
		{
			return new DVConstraint(null, explicitListValues);
		}

		// Token: 0x060014EA RID: 5354 RVA: 0x00038868 File Offset: 0x00036A68
		public static DVConstraint CreateTimeConstraint(int comparisonOperator, string expr1, string expr2)
		{
			if (expr1 == null)
			{
				throw new ArgumentException("expr1 must be supplied");
			}
			DVConstraint.OperatorType.ValidateSecondArg(comparisonOperator, expr1);
			string formulaFromTextExpression = DVConstraint.getFormulaFromTextExpression(expr1);
			double value = (formulaFromTextExpression == null) ? DVConstraint.ConvertTime(expr1) : double.NaN;
			string formulaFromTextExpression2 = DVConstraint.getFormulaFromTextExpression(expr2);
			double value2 = (formulaFromTextExpression2 == null) ? DVConstraint.ConvertTime(expr2) : double.NaN;
			return new DVConstraint(5, comparisonOperator, formulaFromTextExpression, formulaFromTextExpression2, value, value2, null);
		}

		// Token: 0x060014EB RID: 5355 RVA: 0x000388D0 File Offset: 0x00036AD0
		public static DVConstraint CreateDateConstraint(int comparisonOperator, string expr1, string expr2, string dateFormat)
		{
			if (expr1 == null)
			{
				throw new ArgumentException("expr1 must be supplied");
			}
			DVConstraint.OperatorType.ValidateSecondArg(comparisonOperator, expr2);
			string formulaFromTextExpression = DVConstraint.getFormulaFromTextExpression(expr1);
			double value = (formulaFromTextExpression == null) ? DVConstraint.ConvertDate(expr1, dateFormat) : double.NaN;
			string formulaFromTextExpression2 = DVConstraint.getFormulaFromTextExpression(expr2);
			double value2 = (formulaFromTextExpression2 == null) ? DVConstraint.ConvertDate(expr2, dateFormat) : double.NaN;
			return new DVConstraint(4, comparisonOperator, formulaFromTextExpression, formulaFromTextExpression2, value, value2, null);
		}

		// Token: 0x060014EC RID: 5356 RVA: 0x00038938 File Offset: 0x00036B38
		private static string getFormulaFromTextExpression(string textExpr)
		{
			if (textExpr == null)
			{
				return null;
			}
			if (textExpr.Length < 1)
			{
				throw new ArgumentException("Empty string is not a valid formula/value expression");
			}
			if (textExpr[0] == '=')
			{
				return textExpr.Substring(1);
			}
			return null;
		}

		// Token: 0x060014ED RID: 5357 RVA: 0x00038968 File Offset: 0x00036B68
		private static double ConvertNumber(string numberStr)
		{
			if (numberStr == null)
			{
				return double.NaN;
			}
			double result;
			try
			{
				result = double.Parse(numberStr);
			}
			catch (FormatException)
			{
				throw new InvalidOperationException("The supplied text '" + numberStr + "' could not be parsed as a number");
			}
			return result;
		}

		// Token: 0x060014EE RID: 5358 RVA: 0x000389B4 File Offset: 0x00036BB4
		private static double ConvertTime(string timeStr)
		{
			if (timeStr == null)
			{
				return double.NaN;
			}
			return DateUtil.ConvertTime(timeStr);
		}

		// Token: 0x060014EF RID: 5359 RVA: 0x000389CC File Offset: 0x00036BCC
		private static double ConvertDate(string dateStr, string dateFormat)
		{
			if (dateStr == null)
			{
				return double.NaN;
			}
			DateTime date;
			if (dateFormat == null)
			{
				date = DateTime.Parse(dateStr);
			}
			else
			{
				try
				{
					date = DateTime.Parse(dateStr);
				}
				catch (FormatException innerException)
				{
					throw new InvalidOperationException(string.Concat(new string[]
					{
						"Failed to parse date '",
						dateStr,
						"' using specified format '",
						dateFormat,
						"'"
					}), innerException);
				}
			}
			return DateUtil.GetExcelDate(date);
		}

		// Token: 0x060014F0 RID: 5360 RVA: 0x00038A48 File Offset: 0x00036C48
		public static DVConstraint CreateCustomFormulaConstraint(string formula)
		{
			if (formula == null)
			{
				throw new ArgumentException("formula must be supplied");
			}
			return new DVConstraint(7, 0, formula, null, double.NaN, double.NaN, null);
		}

		// Token: 0x060014F1 RID: 5361 RVA: 0x00038A74 File Offset: 0x00036C74
		public FormulaPair CreateFormulas(HSSFWorkbook workbook)
		{
			Ptg[] formula;
			Ptg[] formula2;
			if (this.IsListValidationType)
			{
				formula = this.CreateListFormula(workbook);
				formula2 = Ptg.EMPTY_PTG_ARRAY;
			}
			else
			{
				formula = DVConstraint.ConvertDoubleFormula(this._formula1, this._value1, workbook);
				formula2 = DVConstraint.ConvertDoubleFormula(this._formula2, this._value2, workbook);
			}
			return new FormulaPair(formula, formula2);
		}

		// Token: 0x060014F2 RID: 5362 RVA: 0x00038AC8 File Offset: 0x00036CC8
		private Ptg[] CreateListFormula(HSSFWorkbook workbook)
		{
			if (this._explicitListValues == null)
			{
				return HSSFFormulaParser.Parse(this._formula1, workbook, FormulaType.DATAVALIDATION_LIST);
			}
			StringBuilder stringBuilder = new StringBuilder(this._explicitListValues.Length * 16);
			for (int i = 0; i < this._explicitListValues.Length; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append('\0');
				}
				stringBuilder.Append(this._explicitListValues[i]);
			}
			return new Ptg[]
			{
				new StringPtg(stringBuilder.ToString())
			};
		}

		// Token: 0x060014F3 RID: 5363 RVA: 0x00038B40 File Offset: 0x00036D40
		private static Ptg[] ConvertDoubleFormula(string formula, double value, HSSFWorkbook workbook)
		{
			if (formula == null)
			{
				if (double.IsNaN(value))
				{
					return Ptg.EMPTY_PTG_ARRAY;
				}
				return new Ptg[]
				{
					new NumberPtg(value)
				};
			}
			else
			{
				if (!double.IsNaN(value))
				{
					throw new InvalidOperationException("Both formula and value cannot be present");
				}
				return HSSFFormulaParser.Parse(formula, workbook);
			}
		}

		// Token: 0x060014F4 RID: 5364 RVA: 0x00038B8A File Offset: 0x00036D8A
		public int GetValidationType()
		{
			return this._validationType;
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x060014F5 RID: 5365 RVA: 0x00038B92 File Offset: 0x00036D92
		public bool IsListValidationType
		{
			get
			{
				return this._validationType == 3;
			}
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x060014F6 RID: 5366 RVA: 0x00038B9D File Offset: 0x00036D9D
		public bool IsExplicitList
		{
			get
			{
				return this._validationType == 3 && this._explicitListValues != null;
			}
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x060014F7 RID: 5367 RVA: 0x00038BB6 File Offset: 0x00036DB6
		// (set) Token: 0x060014F8 RID: 5368 RVA: 0x00038BBE File Offset: 0x00036DBE
		public int Operator
		{
			get
			{
				return this._operator;
			}
			set
			{
				this._operator = value;
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x060014F9 RID: 5369 RVA: 0x00038BC7 File Offset: 0x00036DC7
		// (set) Token: 0x060014FA RID: 5370 RVA: 0x00038BCF File Offset: 0x00036DCF
		public string[] ExplicitListValues
		{
			get
			{
				return this._explicitListValues;
			}
			set
			{
				if (this._validationType != 3)
				{
					throw new InvalidOperationException("Cannot setExplicitListValues on non-list constraint");
				}
				this._formula1 = null;
				this._explicitListValues = value;
			}
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x060014FB RID: 5371 RVA: 0x00038BF3 File Offset: 0x00036DF3
		// (set) Token: 0x060014FC RID: 5372 RVA: 0x00038BFB File Offset: 0x00036DFB
		public string Formula1
		{
			get
			{
				return this._formula1;
			}
			set
			{
				this._value1 = double.NaN;
				this._explicitListValues = null;
				this._formula1 = value;
			}
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x060014FD RID: 5373 RVA: 0x00038C1A File Offset: 0x00036E1A
		// (set) Token: 0x060014FE RID: 5374 RVA: 0x00038C22 File Offset: 0x00036E22
		public string Formula2
		{
			get
			{
				return this._formula2;
			}
			set
			{
				this._value2 = double.NaN;
				this._formula2 = value;
			}
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x060014FF RID: 5375 RVA: 0x00038C3A File Offset: 0x00036E3A
		// (set) Token: 0x06001500 RID: 5376 RVA: 0x00038C42 File Offset: 0x00036E42
		public double Value1
		{
			get
			{
				return this._value1;
			}
			set
			{
				this._formula1 = null;
				this._value1 = value;
			}
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06001501 RID: 5377 RVA: 0x00038C52 File Offset: 0x00036E52
		// (set) Token: 0x06001502 RID: 5378 RVA: 0x00038C5A File Offset: 0x00036E5A
		public double Value2
		{
			get
			{
				return this._value2;
			}
			set
			{
				this._formula2 = null;
				this._value2 = value;
			}
		}

		// Token: 0x04000942 RID: 2370
		private int _validationType;

		// Token: 0x04000943 RID: 2371
		private int _operator;

		// Token: 0x04000944 RID: 2372
		private string[] _explicitListValues;

		// Token: 0x04000945 RID: 2373
		private string _formula1;

		// Token: 0x04000946 RID: 2374
		private string _formula2;

		// Token: 0x04000947 RID: 2375
		private double _value1;

		// Token: 0x04000948 RID: 2376
		private double _value2;

		// Token: 0x0200023E RID: 574
		public class ValidationType
		{
			// Token: 0x04000949 RID: 2377
			public const int ANY = 0;

			// Token: 0x0400094A RID: 2378
			public const int INTEGER = 1;

			// Token: 0x0400094B RID: 2379
			public const int DECIMAL = 2;

			// Token: 0x0400094C RID: 2380
			public const int LIST = 3;

			// Token: 0x0400094D RID: 2381
			public const int DATE = 4;

			// Token: 0x0400094E RID: 2382
			public const int TIME = 5;

			// Token: 0x0400094F RID: 2383
			public const int TEXT_LENGTH = 6;

			// Token: 0x04000950 RID: 2384
			public const int FORMULA = 7;
		}

		// Token: 0x0200023F RID: 575
		public class OperatorType
		{
			// Token: 0x06001504 RID: 5380 RVA: 0x00038C72 File Offset: 0x00036E72
			private OperatorType()
			{
			}

			// Token: 0x06001505 RID: 5381 RVA: 0x00038C7C File Offset: 0x00036E7C
			internal static void ValidateSecondArg(int comparisonOperator, string paramValue)
			{
				switch (comparisonOperator)
				{
				case 0:
				case 1:
					if (paramValue == null)
					{
						throw new ArgumentException("expr2 must be supplied for 'between' comparisons");
					}
					return;
				default:
					return;
				}
			}

			// Token: 0x04000951 RID: 2385
			public const int BETWEEN = 0;

			// Token: 0x04000952 RID: 2386
			public const int NOT_BETWEEN = 1;

			// Token: 0x04000953 RID: 2387
			public const int EQUAL = 2;

			// Token: 0x04000954 RID: 2388
			public const int NOT_EQUAL = 3;

			// Token: 0x04000955 RID: 2389
			public const int GREATER_THAN = 4;

			// Token: 0x04000956 RID: 2390
			public const int LESS_THAN = 5;

			// Token: 0x04000957 RID: 2391
			public const int GREATER_OR_EQUAL = 6;

			// Token: 0x04000958 RID: 2392
			public const int LESS_OR_EQUAL = 7;

			// Token: 0x04000959 RID: 2393
			public const int IGNORED = 0;
		}
	}
}
