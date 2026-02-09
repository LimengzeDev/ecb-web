using System;
using System.Text;
using NPOI.HSSF.UserModel;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x0200008F RID: 143
	public class ErrorEval : ValueEval
	{
		// Token: 0x06000419 RID: 1049 RVA: 0x0000A174 File Offset: 0x00008374
		public static ErrorEval ValueOf(int errorCode)
		{
			if (errorCode <= 7)
			{
				if (errorCode <= -30)
				{
					if (errorCode == -60)
					{
						return ErrorEval.CIRCULAR_REF_ERROR;
					}
					if (errorCode == -30)
					{
						return ErrorEval.FUNCTION_NOT_IMPLEMENTED;
					}
				}
				else
				{
					if (errorCode == 0)
					{
						return ErrorEval.NULL_INTERSECTION;
					}
					if (errorCode == 7)
					{
						return ErrorEval.DIV_ZERO;
					}
				}
			}
			else if (errorCode <= 23)
			{
				if (errorCode == 15)
				{
					return ErrorEval.VALUE_INVALID;
				}
				if (errorCode == 23)
				{
					return ErrorEval.REF_INVALID;
				}
			}
			else
			{
				if (errorCode == 29)
				{
					return ErrorEval.NAME_INVALID;
				}
				if (errorCode == 36)
				{
					return ErrorEval.NUM_ERROR;
				}
				if (errorCode == 42)
				{
					return ErrorEval.NA;
				}
			}
			throw new Exception("Unexpected error code (" + errorCode + ")");
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0000A214 File Offset: 0x00008414
		public static string GetText(int errorCode)
		{
			if (HSSFErrorConstants.IsValidCode(errorCode))
			{
				return HSSFErrorConstants.GetText(errorCode);
			}
			if (errorCode == -60)
			{
				return "~CIRCULAR~REF~";
			}
			if (errorCode != -30)
			{
				return "~non~std~err(" + errorCode + ")~";
			}
			return "~FUNCTION~NOT~IMPLEMENTED~";
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0000A25F File Offset: 0x0000845F
		private ErrorEval(int errorCode)
		{
			this._errorCode = errorCode;
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x0000A26E File Offset: 0x0000846E
		public int ErrorCode
		{
			get
			{
				return this._errorCode;
			}
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0000A278 File Offset: 0x00008478
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(ErrorEval.GetText(this._errorCode));
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x040001D3 RID: 467
		private const HSSFErrorConstants EC = null;

		// Token: 0x040001D4 RID: 468
		private const int CIRCULAR_REF_ERROR_CODE = -60;

		// Token: 0x040001D5 RID: 469
		private const int FUNCTION_NOT_IMPLEMENTED_CODE = -30;

		// Token: 0x040001D6 RID: 470
		public static ErrorEval NULL_INTERSECTION = new ErrorEval(0);

		// Token: 0x040001D7 RID: 471
		public static ErrorEval DIV_ZERO = new ErrorEval(7);

		// Token: 0x040001D8 RID: 472
		public static ErrorEval VALUE_INVALID = new ErrorEval(15);

		// Token: 0x040001D9 RID: 473
		public static ErrorEval REF_INVALID = new ErrorEval(23);

		// Token: 0x040001DA RID: 474
		public static ErrorEval NAME_INVALID = new ErrorEval(29);

		// Token: 0x040001DB RID: 475
		public static ErrorEval NUM_ERROR = new ErrorEval(36);

		// Token: 0x040001DC RID: 476
		public static ErrorEval NA = new ErrorEval(42);

		// Token: 0x040001DD RID: 477
		public static ErrorEval FUNCTION_NOT_IMPLEMENTED = new ErrorEval(-30);

		// Token: 0x040001DE RID: 478
		public static ErrorEval CIRCULAR_REF_ERROR = new ErrorEval(-60);

		// Token: 0x040001DF RID: 479
		private int _errorCode;
	}
}
