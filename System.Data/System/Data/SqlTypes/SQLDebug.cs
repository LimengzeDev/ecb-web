using System;
using System.Diagnostics;

namespace System.Data.SqlTypes
{
	// Token: 0x02000188 RID: 392
	internal sealed class SQLDebug
	{
		// Token: 0x06001795 RID: 6037 RVA: 0x000A9D04 File Offset: 0x000A9104
		private SQLDebug()
		{
		}

		// Token: 0x06001796 RID: 6038 RVA: 0x000A9D18 File Offset: 0x000A9118
		[Conditional("DEBUG")]
		internal static void Check(bool condition)
		{
		}

		// Token: 0x06001797 RID: 6039 RVA: 0x000A9D28 File Offset: 0x000A9128
		[Conditional("DEBUG")]
		internal static void Check(bool condition, string conditionString, string message)
		{
		}

		// Token: 0x06001798 RID: 6040 RVA: 0x000A9D38 File Offset: 0x000A9138
		[Conditional("DEBUG")]
		internal static void Check(bool condition, string conditionString)
		{
		}
	}
}
