using System;
using System.Globalization;
using System.Text;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.SS.Formula;
using NPOI.SS.Formula.PTG;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200010C RID: 268
	public class DVConstraint : IDataValidationConstraint
	{
		// Token: 0x060006A8 RID: 1704 RVA: 0x0001775A File Offset: 0x0001595A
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

		// Token: 0x060006A9 RID: 1705 RVA: 0x00017797 File Offset: 0x00015997
		private DVConstraint(string listFormula, string[] excplicitListValues) : this(3, 0, listFormula, null, double.NaN, double.NaN, excplicitListValues)
		{
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x000177B8 File Offset: 0x000159B8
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
				OperatorType.ValidateSecondArg(comparisonOperator, expr2);
				goto IL_6B;
			}
			throw new ArgumentException("Validation Type (" + validationType + ") not supported with this method");
			IL_6B:
			string formulaFromTextExpression = DVConstraint.GetFormulaFromTextExpression(expr1);
			double value = (formulaFromTextExpression == null) ? DVConstraint.ConvertNumber(expr1) : double.NaN;
			string formulaFromTextExpression2 = DVConstraint.GetFormulaFromTextExpression(expr2);
			double value2 = (formulaFromTextExpression2 == null) ? DVConstraint.ConvertNumber(expr2) : double.NaN;
			return new DVConstraint(validationType, comparisonOperator, formulaFromTextExpression, formulaFromTextExpression2, value, value2, null);
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x00017874 File Offset: 0x00015A74
		public static DVConstraint CreateFormulaListConstraint(string listFormula)
		{
			return new DVConstraint(listFormula, null);
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x0001787D File Offset: 0x00015A7D
		public static DVConstraint CreateExplicitListConstraint(string[] explicitListValues)
		{
			return new DVConstraint(null, explicitListValues);
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00017888 File Offset: 0x00015A88
		public static DVConstraint CreateTimeConstraint(int comparisonOperator, string expr1, string expr2)
		{
			if (expr1 == null)
			{
				throw new ArgumentException("expr1 must be supplied");
			}
			OperatorType.ValidateSecondArg(comparisonOperator, expr1);
			string formulaFromTextExpression = DVConstraint.GetFormulaFromTextExpression(expr1);
			double value = (formulaFromTextExpression == null) ? DVConstraint.ConvertTime(expr1) : double.NaN;
			string formulaFromTextExpression2 = DVConstraint.GetFormulaFromTextExpression(expr2);
			double value2 = (formulaFromTextExpression2 == null) ? DVConstraint.ConvertTime(expr2) : double.NaN;
			return new DVConstraint(5, comparisonOperator, formulaFromTextExpression, formulaFromTextExpression2, value, value2, null);
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x000178F0 File Offset: 0x00015AF0
		public static DVConstraint CreateDateConstraint(int comparisonOperator, string expr1, string expr2, string dateFormat)
		{
			if (expr1 == null)
			{
				throw new ArgumentException("expr1 must be supplied");
			}
			OperatorType.ValidateSecondArg(comparisonOperator, expr2);
			SimpleDateFormat dateFormat2 = (dateFormat == null) ? null : new SimpleDateFormat(dateFormat);
			string formulaFromTextExpression = DVConstraint.GetFormulaFromTextExpression(expr1);
			double value = (formulaFromTextExpression == null) ? DVConstraint.ConvertDate(expr1, dateFormat2) : double.NaN;
			string formulaFromTextExpression2 = DVConstraint.GetFormulaFromTextExpression(expr2);
			double value2 = (formulaFromTextExpression2 == null) ? DVConstraint.ConvertDate(expr2, dateFormat2) : double.NaN;
			return new DVConstraint(4, comparisonOperator, formulaFromTextExpression, formulaFromTextExpression2, value, value2, null);
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x00017967 File Offset: 0x00015B67
		private static string GetFormulaFromTextExpression(string textExpr)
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

		// Token: 0x060006B0 RID: 1712 RVA: 0x00017998 File Offset: 0x00015B98
		private static double ConvertNumber(string numberStr)
		{
			if (numberStr == null)
			{
				return double.NaN;
			}
			double result;
			try
			{
				result = double.Parse(numberStr, CultureInfo.CurrentCulture);
			}
			catch (FormatException)
			{
				throw new InvalidOperationException("The supplied text '" + numberStr + "' could not be parsed as a number");
			}
			return result;
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x000179E8 File Offset: 0x00015BE8
		private static double ConvertTime(string timeStr)
		{
			if (timeStr == null)
			{
				return double.NaN;
			}
			return DateUtil.ConvertTime(timeStr);
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x00017A00 File Offset: 0x00015C00
		private static double ConvertDate(string dateStr, SimpleDateFormat dateFormat)
		{
			if (dateStr == null)
			{
				return double.NaN;
			}
			DateTime date;
			if (dateFormat == null)
			{
				date = DateUtil.ParseYYYYMMDDDate(dateStr);
			}
			else
			{
				try
				{
					date = DateTime.Parse(dateStr, CultureInfo.CurrentCulture);
				}
				catch (FormatException innerException)
				{
					throw new InvalidOperationException(string.Concat(new object[]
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

		// Token: 0x060006B3 RID: 1715 RVA: 0x00017A80 File Offset: 0x00015C80
		public static DVConstraint CreateCustomFormulaConstraint(string formula)
		{
			if (formula == null)
			{
				throw new ArgumentException("formula must be supplied");
			}
			return new DVConstraint(7, 0, formula, null, double.NaN, double.NaN, null);
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x00017AAC File Offset: 0x00015CAC
		public int GetValidationType()
		{
			return this._validationType;
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x00017AB4 File Offset: 0x00015CB4
		public bool IsListValidationType
		{
			get
			{
				return this._validationType == 3;
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x00017ABF File Offset: 0x00015CBF
		public bool IsExplicitList
		{
			get
			{
				return this._validationType == 3 && this._explicitListValues != null;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x00017AD8 File Offset: 0x00015CD8
		// (set) Token: 0x060006B8 RID: 1720 RVA: 0x00017AE0 File Offset: 0x00015CE0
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

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060006B9 RID: 1721 RVA: 0x00017AE9 File Offset: 0x00015CE9
		// (set) Token: 0x060006BA RID: 1722 RVA: 0x00017AF1 File Offset: 0x00015CF1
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

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x00017B15 File Offset: 0x00015D15
		// (set) Token: 0x060006BC RID: 1724 RVA: 0x00017B1D File Offset: 0x00015D1D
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

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x00017B3C File Offset: 0x00015D3C
		// (set) Token: 0x060006BE RID: 1726 RVA: 0x00017B44 File Offset: 0x00015D44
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

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x00017B5C File Offset: 0x00015D5C
		// (set) Token: 0x060006C0 RID: 1728 RVA: 0x00017B64 File Offset: 0x00015D64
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

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x00017B74 File Offset: 0x00015D74
		// (set) Token: 0x060006C2 RID: 1730 RVA: 0x00017B7C File Offset: 0x00015D7C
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

		// Token: 0x060006C3 RID: 1731 RVA: 0x00017B8C File Offset: 0x00015D8C
		public DVConstraint.FormulaPair CreateFormulas(HSSFSheet sheet)
		{
			Ptg[] formula;
			Ptg[] formula2;
			if (this.IsListValidationType)
			{
				formula = this.CreateListFormula(sheet);
				formula2 = Ptg.EMPTY_PTG_ARRAY;
			}
			else
			{
				formula = DVConstraint.ConvertDoubleFormula(this._formula1, this._value1, sheet);
				formula2 = DVConstraint.ConvertDoubleFormula(this._formula2, this._value2, sheet);
			}
			return new DVConstraint.FormulaPair(formula, formula2);
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x00017BE0 File Offset: 0x00015DE0
		private Ptg[] CreateListFormula(HSSFSheet sheet)
		{
			if (this._explicitListValues == null)
			{
				IWorkbook workbook = sheet.Workbook;
				return HSSFFormulaParser.Parse(this._formula1, (HSSFWorkbook)workbook, FormulaType.DataValidationList, workbook.GetSheetIndex(sheet));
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

		// Token: 0x060006C5 RID: 1733 RVA: 0x00017C6C File Offset: 0x00015E6C
		private static Ptg[] ConvertDoubleFormula(string formula, double value, HSSFSheet sheet)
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
				IWorkbook workbook = sheet.Workbook;
				return HSSFFormulaParser.Parse(formula, (HSSFWorkbook)workbook, FormulaType.Cell, workbook.GetSheetIndex(sheet));
			}
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00017CCC File Offset: 0x00015ECC
		internal static DVConstraint CreateDVConstraint(DVRecord dvRecord, IFormulaRenderingWorkbook book)
		{
			switch (dvRecord.DataType)
			{
			case 0:
				return new DVConstraint(0, dvRecord.ConditionOperator, null, null, double.NaN, double.NaN, null);
			case 1:
			case 2:
			case 4:
			case 5:
			case 6:
			{
				DVConstraint.FormulaValuePair formulaValuePair = DVConstraint.toFormulaString(dvRecord.Formula1, book);
				DVConstraint.FormulaValuePair formulaValuePair2 = DVConstraint.toFormulaString(dvRecord.Formula2, book);
				return new DVConstraint(dvRecord.DataType, dvRecord.ConditionOperator, formulaValuePair.formula(), formulaValuePair2.formula(), formulaValuePair.Value, formulaValuePair2.Value, null);
			}
			case 3:
			{
				if (dvRecord.ListExplicitFormula)
				{
					string text = DVConstraint.toFormulaString(dvRecord.Formula1, book).AsString();
					if (text.StartsWith("\""))
					{
						text = text.Substring(1);
					}
					if (text.EndsWith("\""))
					{
						text = text.Substring(0, text.Length - 1);
					}
					string[] explicitListValues = text.Split("\0".ToCharArray());
					return DVConstraint.CreateExplicitListConstraint(explicitListValues);
				}
				string listFormula = DVConstraint.toFormulaString(dvRecord.Formula1, book).AsString();
				return DVConstraint.CreateFormulaListConstraint(listFormula);
			}
			case 7:
				return DVConstraint.CreateCustomFormulaConstraint(DVConstraint.toFormulaString(dvRecord.Formula1, book).AsString());
			default:
				throw new InvalidOperationException(string.Format("validationType={0}", dvRecord.DataType));
			}
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x00017E24 File Offset: 0x00016024
		private static DVConstraint.FormulaValuePair toFormulaString(Ptg[] ptgs, IFormulaRenderingWorkbook book)
		{
			DVConstraint.FormulaValuePair formulaValuePair = new DVConstraint.FormulaValuePair();
			if (ptgs != null && ptgs.Length > 0)
			{
				string text = FormulaRenderer.ToFormulaString(book, ptgs);
				if (ptgs.Length == 1 && ptgs[0].GetType() == typeof(NumberPtg))
				{
					formulaValuePair._value = text;
				}
				else
				{
					formulaValuePair._formula = text;
				}
			}
			return formulaValuePair;
		}

		// Token: 0x0400048A RID: 1162
		private int _validationType;

		// Token: 0x0400048B RID: 1163
		private int _operator;

		// Token: 0x0400048C RID: 1164
		private string[] _explicitListValues;

		// Token: 0x0400048D RID: 1165
		private string _formula1;

		// Token: 0x0400048E RID: 1166
		private string _formula2;

		// Token: 0x0400048F RID: 1167
		private double _value1;

		// Token: 0x04000490 RID: 1168
		private double _value2;

		// Token: 0x0200010D RID: 269
		public class FormulaPair
		{
			// Token: 0x060006C8 RID: 1736 RVA: 0x00017E78 File Offset: 0x00016078
			public FormulaPair(Ptg[] formula1, Ptg[] formula2)
			{
				this._formula1 = formula1;
				this._formula2 = formula2;
			}

			// Token: 0x170001F4 RID: 500
			// (get) Token: 0x060006C9 RID: 1737 RVA: 0x00017E8E File Offset: 0x0001608E
			public Ptg[] Formula1
			{
				get
				{
					return this._formula1;
				}
			}

			// Token: 0x170001F5 RID: 501
			// (get) Token: 0x060006CA RID: 1738 RVA: 0x00017E96 File Offset: 0x00016096
			public Ptg[] Formula2
			{
				get
				{
					return this._formula2;
				}
			}

			// Token: 0x04000491 RID: 1169
			private Ptg[] _formula1;

			// Token: 0x04000492 RID: 1170
			private Ptg[] _formula2;
		}

		// Token: 0x0200010E RID: 270
		private class FormulaValuePair
		{
			// Token: 0x060006CB RID: 1739 RVA: 0x00017E9E File Offset: 0x0001609E
			public string formula()
			{
				return this._formula;
			}

			// Token: 0x170001F6 RID: 502
			// (get) Token: 0x060006CC RID: 1740 RVA: 0x00017EA6 File Offset: 0x000160A6
			public double Value
			{
				get
				{
					if (this._value == null)
					{
						return double.NaN;
					}
					return double.Parse(this._value);
				}
			}

			// Token: 0x060006CD RID: 1741 RVA: 0x00017EC5 File Offset: 0x000160C5
			public string AsString()
			{
				if (this._formula != null)
				{
					return this._formula;
				}
				if (this._value != null)
				{
					return this._value;
				}
				return null;
			}

			// Token: 0x04000493 RID: 1171
			internal string _formula;

			// Token: 0x04000494 RID: 1172
			internal string _value;
		}
	}
}
