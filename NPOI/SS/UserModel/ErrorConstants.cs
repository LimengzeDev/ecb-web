using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000532 RID: 1330
	public class ErrorConstants
	{
		// Token: 0x06002D36 RID: 11574 RVA: 0x0008FF22 File Offset: 0x0008E122
		protected ErrorConstants()
		{
		}

		// Token: 0x06002D37 RID: 11575 RVA: 0x0008FF2C File Offset: 0x0008E12C
		public static string GetText(int errorCode)
		{
			if (errorCode <= 15)
			{
				if (errorCode == 0)
				{
					return "#NULL!";
				}
				if (errorCode == 7)
				{
					return "#DIV/0!";
				}
				if (errorCode == 15)
				{
					return "#VALUE!";
				}
			}
			else if (errorCode <= 29)
			{
				if (errorCode == 23)
				{
					return "#REF!";
				}
				if (errorCode == 29)
				{
					return "#NAME?";
				}
			}
			else
			{
				if (errorCode == 36)
				{
					return "#NUM!";
				}
				if (errorCode == 42)
				{
					return "#N/A";
				}
			}
			throw new ArgumentException("Bad error code (" + errorCode + ")");
		}

		// Token: 0x06002D38 RID: 11576 RVA: 0x0008FFB0 File Offset: 0x0008E1B0
		public static bool IsValidCode(int errorCode)
		{
			if (errorCode <= 15)
			{
				if (errorCode != 0 && errorCode != 7 && errorCode != 15)
				{
					return false;
				}
			}
			else if (errorCode <= 29)
			{
				if (errorCode != 23 && errorCode != 29)
				{
					return false;
				}
			}
			else if (errorCode != 36 && errorCode != 42)
			{
				return false;
			}
			return true;
		}

		// Token: 0x0400154F RID: 5455
		public const int ERROR_NULL = 0;

		// Token: 0x04001550 RID: 5456
		public const int ERROR_DIV_0 = 7;

		// Token: 0x04001551 RID: 5457
		public const int ERROR_VALUE = 15;

		// Token: 0x04001552 RID: 5458
		public const int ERROR_REF = 23;

		// Token: 0x04001553 RID: 5459
		public const int ERROR_NAME = 29;

		// Token: 0x04001554 RID: 5460
		public const int ERROR_NUM = 36;

		// Token: 0x04001555 RID: 5461
		public const int ERROR_NA = 42;
	}
}
