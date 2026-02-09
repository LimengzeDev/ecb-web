using System;
using System.Data.Common;
using System.Text;

namespace System.Data.SqlClient
{
	// Token: 0x02000204 RID: 516
	internal static class SqlServerEscapeHelper
	{
		// Token: 0x060020FE RID: 8446 RVA: 0x000DF9BC File Offset: 0x000DEDBC
		internal static string EscapeIdentifier(string name)
		{
			return "[" + name.Replace("]", "]]") + "]";
		}

		// Token: 0x060020FF RID: 8447 RVA: 0x000DF9E8 File Offset: 0x000DEDE8
		internal static void EscapeIdentifier(StringBuilder builder, string name)
		{
			builder.Append("[");
			builder.Append(name.Replace("]", "]]"));
			builder.Append("]");
		}

		// Token: 0x06002100 RID: 8448 RVA: 0x000DFA24 File Offset: 0x000DEE24
		internal static string EscapeStringAsLiteral(string input)
		{
			return input.Replace("'", "''");
		}

		// Token: 0x06002101 RID: 8449 RVA: 0x000DFA44 File Offset: 0x000DEE44
		internal static string MakeStringLiteral(string input)
		{
			if (ADP.IsEmpty(input))
			{
				return "''";
			}
			return "'" + SqlServerEscapeHelper.EscapeStringAsLiteral(input) + "'";
		}
	}
}
