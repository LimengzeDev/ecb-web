using System;
using System.Web.Http;

namespace System.Net.Http.Formatting
{
	// Token: 0x02000044 RID: 68
	internal static class StringComparisonHelper
	{
		// Token: 0x06000234 RID: 564 RVA: 0x000097C7 File Offset: 0x000079C7
		public static bool IsDefined(StringComparison value)
		{
			return value == StringComparison.CurrentCulture || value == StringComparison.CurrentCultureIgnoreCase || value == StringComparison.InvariantCulture || value == StringComparison.InvariantCultureIgnoreCase || value == StringComparison.Ordinal || value == StringComparison.OrdinalIgnoreCase;
		}

		// Token: 0x06000235 RID: 565 RVA: 0x000097E2 File Offset: 0x000079E2
		public static void Validate(StringComparison value, string parameterName)
		{
			if (!StringComparisonHelper.IsDefined(value))
			{
				throw Error.InvalidEnumArgument(parameterName, (int)value, StringComparisonHelper._stringComparisonType);
			}
		}

		// Token: 0x040000B2 RID: 178
		private static readonly Type _stringComparisonType = typeof(StringComparison);
	}
}
