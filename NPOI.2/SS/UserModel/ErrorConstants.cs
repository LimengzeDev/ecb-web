using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200005B RID: 91
	public class ErrorConstants
	{
		// Token: 0x060002C6 RID: 710 RVA: 0x000078E8 File Offset: 0x00005AE8
		protected ErrorConstants()
		{
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x000078F0 File Offset: 0x00005AF0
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

		// Token: 0x060002C8 RID: 712 RVA: 0x00007974 File Offset: 0x00005B74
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

		// Token: 0x04000153 RID: 339
		public const int ERROR_NULL = 0;

		// Token: 0x04000154 RID: 340
		public const int ERROR_DIV_0 = 7;

		// Token: 0x04000155 RID: 341
		public const int ERROR_VALUE = 15;

		// Token: 0x04000156 RID: 342
		public const int ERROR_REF = 23;

		// Token: 0x04000157 RID: 343
		public const int ERROR_NAME = 29;

		// Token: 0x04000158 RID: 344
		public const int ERROR_NUM = 36;

		// Token: 0x04000159 RID: 345
		public const int ERROR_NA = 42;
	}
}
