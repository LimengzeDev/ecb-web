using System;
using System.Text;
using NPOI.HSSF.UserModel;

namespace NPOI.SS.Formula.Constant
{
	// Token: 0x02000236 RID: 566
	[Obsolete("Use FormulaError instead where possible")]
	public class ErrorConstant
	{
		// Token: 0x0600145E RID: 5214 RVA: 0x0004B38A File Offset: 0x0004958A
		private ErrorConstant(int errorCode)
		{
			this._errorCode = errorCode;
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x0600145F RID: 5215 RVA: 0x0004B399 File Offset: 0x00049599
		public int ErrorCode
		{
			get
			{
				return this._errorCode;
			}
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06001460 RID: 5216 RVA: 0x0004B3A1 File Offset: 0x000495A1
		public string Text
		{
			get
			{
				if (HSSFErrorConstants.IsValidCode(this._errorCode))
				{
					return HSSFErrorConstants.GetText(this._errorCode);
				}
				return "unknown error code (" + this._errorCode + ")";
			}
		}

		// Token: 0x06001461 RID: 5217 RVA: 0x0004B3D8 File Offset: 0x000495D8
		public static ErrorConstant ValueOf(int errorCode)
		{
			if (errorCode == 0)
			{
				return ErrorConstant.NULL;
			}
			if (errorCode == 7)
			{
				return ErrorConstant.DIV_0;
			}
			if (errorCode == 15)
			{
				return ErrorConstant.VALUE;
			}
			if (errorCode == 23)
			{
				return ErrorConstant.REF;
			}
			if (errorCode == 29)
			{
				return ErrorConstant.NAME;
			}
			if (errorCode == 36)
			{
				return ErrorConstant.NUM;
			}
			if (errorCode == 42)
			{
				return ErrorConstant.NA;
			}
			Console.Error.WriteLine("Warning - Unexpected error code (" + errorCode + ")");
			return new ErrorConstant(errorCode);
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x0004B454 File Offset: 0x00049654
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.Text);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x04000B83 RID: 2947
		private static readonly ErrorConstant NULL = new ErrorConstant(0);

		// Token: 0x04000B84 RID: 2948
		private static readonly ErrorConstant DIV_0 = new ErrorConstant(7);

		// Token: 0x04000B85 RID: 2949
		private static readonly ErrorConstant VALUE = new ErrorConstant(15);

		// Token: 0x04000B86 RID: 2950
		private static readonly ErrorConstant REF = new ErrorConstant(23);

		// Token: 0x04000B87 RID: 2951
		private static readonly ErrorConstant NAME = new ErrorConstant(29);

		// Token: 0x04000B88 RID: 2952
		private static readonly ErrorConstant NUM = new ErrorConstant(36);

		// Token: 0x04000B89 RID: 2953
		private static readonly ErrorConstant NA = new ErrorConstant(42);

		// Token: 0x04000B8A RID: 2954
		private int _errorCode;
	}
}
