using System;
using System.Collections.Generic;
using System.Text;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003DD RID: 989
	public class ErrorEval : ValueEval
	{
		// Token: 0x0600271D RID: 10013 RVA: 0x0007D37C File Offset: 0x0007B57C
		public static ErrorEval ValueOf(int errorCode)
		{
			FormulaError key = FormulaError.ForInt(errorCode);
			if (ErrorEval.evals.ContainsKey(key))
			{
				return ErrorEval.evals[key];
			}
			throw new RuntimeException("Unhandled error type  for code " + errorCode);
		}

		// Token: 0x0600271E RID: 10014 RVA: 0x0007D3BE File Offset: 0x0007B5BE
		public static string GetText(int errorCode)
		{
			if (FormulaError.IsValidCode(errorCode))
			{
				return FormulaError.ForInt(errorCode).String;
			}
			return "~non~std~err(" + errorCode + ")~";
		}

		// Token: 0x0600271F RID: 10015 RVA: 0x0007D3E9 File Offset: 0x0007B5E9
		private ErrorEval(FormulaError error)
		{
			this._error = error;
			if (!ErrorEval.evals.ContainsKey(error))
			{
				ErrorEval.evals.Add(error, this);
			}
		}

		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x06002720 RID: 10016 RVA: 0x0007D411 File Offset: 0x0007B611
		public int ErrorCode
		{
			get
			{
				return this._error.LongCode;
			}
		}

		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x06002721 RID: 10017 RVA: 0x0007D41E File Offset: 0x0007B61E
		public string ErrorString
		{
			get
			{
				return this._error.String;
			}
		}

		// Token: 0x06002722 RID: 10018 RVA: 0x0007D42C File Offset: 0x0007B62C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this._error.String);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x040012DF RID: 4831
		private const HSSFErrorConstants EC = null;

		// Token: 0x040012E0 RID: 4832
		private static Dictionary<FormulaError, ErrorEval> evals = new Dictionary<FormulaError, ErrorEval>();

		// Token: 0x040012E1 RID: 4833
		public static readonly ErrorEval NULL_INTERSECTION = new ErrorEval(FormulaError.NULL);

		// Token: 0x040012E2 RID: 4834
		public static readonly ErrorEval DIV_ZERO = new ErrorEval(FormulaError.DIV0);

		// Token: 0x040012E3 RID: 4835
		public static readonly ErrorEval VALUE_INVALID = new ErrorEval(FormulaError.VALUE);

		// Token: 0x040012E4 RID: 4836
		public static readonly ErrorEval REF_INVALID = new ErrorEval(FormulaError.REF);

		// Token: 0x040012E5 RID: 4837
		public static readonly ErrorEval NAME_INVALID = new ErrorEval(FormulaError.NAME);

		// Token: 0x040012E6 RID: 4838
		public static readonly ErrorEval NUM_ERROR = new ErrorEval(FormulaError.NUM);

		// Token: 0x040012E7 RID: 4839
		public static readonly ErrorEval NA = new ErrorEval(FormulaError.NA);

		// Token: 0x040012E8 RID: 4840
		public static ErrorEval FUNCTION_NOT_IMPLEMENTED = new ErrorEval(FormulaError.FUNCTION_NOT_IMPLEMENTED);

		// Token: 0x040012E9 RID: 4841
		public static ErrorEval CIRCULAR_REF_ERROR = new ErrorEval(FormulaError.CIRCULAR_REF);

		// Token: 0x040012EA RID: 4842
		private FormulaError _error;
	}
}
