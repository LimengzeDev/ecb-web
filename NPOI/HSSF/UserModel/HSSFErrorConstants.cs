using System;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020002D5 RID: 725
	public class HSSFErrorConstants
	{
		// Token: 0x06001C1F RID: 7199 RVA: 0x00063008 File Offset: 0x00061208
		private HSSFErrorConstants()
		{
		}

		// Token: 0x06001C20 RID: 7200 RVA: 0x00063010 File Offset: 0x00061210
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

		// Token: 0x06001C21 RID: 7201 RVA: 0x00063081 File Offset: 0x00061281
		public static bool IsValidCode(int errorCode)
		{
			return errorCode == 0 || errorCode == 7 || errorCode == 15 || errorCode == 23 || errorCode == 29 || errorCode == 36 || errorCode == 42;
		}

		// Token: 0x0400101C RID: 4124
		public const int ERROR_NULL = 0;

		// Token: 0x0400101D RID: 4125
		public const int ERROR_DIV_0 = 7;

		// Token: 0x0400101E RID: 4126
		public const int ERROR_VALUE = 15;

		// Token: 0x0400101F RID: 4127
		public const int ERROR_REF = 23;

		// Token: 0x04001020 RID: 4128
		public const int ERROR_NAME = 29;

		// Token: 0x04001021 RID: 4129
		public const int ERROR_NUM = 36;

		// Token: 0x04001022 RID: 4130
		public const int ERROR_NA = 42;
	}
}
