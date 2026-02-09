using System;
using System.Text;
using NPOI.HSSF.UserModel;

namespace NPOI.HSSF.Record.Constant
{
	// Token: 0x0200036B RID: 875
	public class ErrorConstant
	{
		// Token: 0x0600205F RID: 8287 RVA: 0x0005DE9C File Offset: 0x0005C09C
		private ErrorConstant(int errorCode)
		{
			this._errorCode = errorCode;
		}

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x06002060 RID: 8288 RVA: 0x0005DEAB File Offset: 0x0005C0AB
		public int ErrorCode
		{
			get
			{
				return this._errorCode;
			}
		}

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x06002061 RID: 8289 RVA: 0x0005DEB3 File Offset: 0x0005C0B3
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

		// Token: 0x06002062 RID: 8290 RVA: 0x0005DEE8 File Offset: 0x0005C0E8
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

		// Token: 0x06002063 RID: 8291 RVA: 0x0005DF64 File Offset: 0x0005C164
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.Text);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x04000F8D RID: 3981
		private static ErrorConstant NULL = new ErrorConstant(0);

		// Token: 0x04000F8E RID: 3982
		private static ErrorConstant DIV_0 = new ErrorConstant(7);

		// Token: 0x04000F8F RID: 3983
		private static ErrorConstant VALUE = new ErrorConstant(15);

		// Token: 0x04000F90 RID: 3984
		private static ErrorConstant REF = new ErrorConstant(23);

		// Token: 0x04000F91 RID: 3985
		private static ErrorConstant NAME = new ErrorConstant(29);

		// Token: 0x04000F92 RID: 3986
		private static ErrorConstant NUM = new ErrorConstant(36);

		// Token: 0x04000F93 RID: 3987
		private static ErrorConstant NA = new ErrorConstant(42);

		// Token: 0x04000F94 RID: 3988
		private int _errorCode;
	}
}
