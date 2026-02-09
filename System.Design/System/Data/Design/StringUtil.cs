using System;

namespace System.Data.Design
{
	// Token: 0x02000266 RID: 614
	internal sealed class StringUtil
	{
		// Token: 0x060017A3 RID: 6051 RVA: 0x0000362F File Offset: 0x0000182F
		private StringUtil()
		{
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x00081C68 File Offset: 0x0007FE68
		internal static bool Empty(string str)
		{
			return str == null || 0 >= str.Length;
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x00081C7B File Offset: 0x0007FE7B
		internal static bool EmptyOrSpace(string str)
		{
			return str == null || 0 >= str.Trim().Length;
		}

		// Token: 0x060017A6 RID: 6054 RVA: 0x00081C93 File Offset: 0x0007FE93
		internal static bool EqualValue(string str1, string str2)
		{
			return StringUtil.EqualValue(str1, str2, false);
		}

		// Token: 0x060017A7 RID: 6055 RVA: 0x00081CA0 File Offset: 0x0007FEA0
		internal static bool EqualValue(string str1, string str2, bool caseInsensitive)
		{
			if (str1 != null && str2 != null)
			{
				StringComparison comparisonType = caseInsensitive ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
				return string.Equals(str1, str2, comparisonType);
			}
			return str1 == str2;
		}

		// Token: 0x060017A8 RID: 6056 RVA: 0x00081CCB File Offset: 0x0007FECB
		internal static bool NotEmpty(string str)
		{
			return !StringUtil.Empty(str);
		}

		// Token: 0x060017A9 RID: 6057 RVA: 0x00081CD6 File Offset: 0x0007FED6
		public static bool NotEmptyAfterTrim(string str)
		{
			return !StringUtil.EmptyOrSpace(str);
		}
	}
}
