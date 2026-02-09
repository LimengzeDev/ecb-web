using System;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200001A RID: 26
	public class HSSFErrorConstants
	{
		// Token: 0x060000E6 RID: 230 RVA: 0x000038FA File Offset: 0x00001AFA
		private HSSFErrorConstants()
		{
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00003904 File Offset: 0x00001B04
		public static string GetText(int errorCode)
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
			if (errorCode == 23)
			{
				return "#REF!";
			}
			if (errorCode == 29)
			{
				return "#NAME?";
			}
			if (errorCode == 36)
			{
				return "#NUM!";
			}
			if (errorCode == 42)
			{
				return "#N/A";
			}
			throw new ArgumentException("Bad error code (" + errorCode + ")");
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00003975 File Offset: 0x00001B75
		public static bool IsValidCode(int errorCode)
		{
			return errorCode == 0 || errorCode == 7 || errorCode == 15 || errorCode == 23 || errorCode == 29 || errorCode == 36 || errorCode == 42;
		}

		// Token: 0x0400009B RID: 155
		public const int ERROR_NULL = 0;

		// Token: 0x0400009C RID: 156
		public const int ERROR_DIV_0 = 7;

		// Token: 0x0400009D RID: 157
		public const int ERROR_VALUE = 15;

		// Token: 0x0400009E RID: 158
		public const int ERROR_REF = 23;

		// Token: 0x0400009F RID: 159
		public const int ERROR_NAME = 29;

		// Token: 0x040000A0 RID: 160
		public const int ERROR_NUM = 36;

		// Token: 0x040000A1 RID: 161
		public const int ERROR_NA = 42;
	}
}
