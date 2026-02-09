using System;
using System.Data.Common;

namespace System.Data.Sql
{
	// Token: 0x0200014C RID: 332
	internal sealed class SqlGenericUtil
	{
		// Token: 0x06001364 RID: 4964 RVA: 0x0009B998 File Offset: 0x0009AD98
		private SqlGenericUtil()
		{
		}

		// Token: 0x06001365 RID: 4965 RVA: 0x0009B9AC File Offset: 0x0009ADAC
		internal static Exception NullCommandText()
		{
			return ADP.Argument(Res.GetString("Sql_NullCommandText"));
		}

		// Token: 0x06001366 RID: 4966 RVA: 0x0009B9C8 File Offset: 0x0009ADC8
		internal static Exception MismatchedMetaDataDirectionArrayLengths()
		{
			return ADP.Argument(Res.GetString("Sql_MismatchedMetaDataDirectionArrayLengths"));
		}
	}
}
