using System;
using Microsoft.SqlServer.Server;

namespace System.Data.SqlClient
{
	// Token: 0x020001A0 RID: 416
	internal sealed class AssemblyCache
	{
		// Token: 0x06001848 RID: 6216 RVA: 0x000AD6F4 File Offset: 0x000ACAF4
		private AssemblyCache()
		{
		}

		// Token: 0x06001849 RID: 6217 RVA: 0x000AD708 File Offset: 0x000ACB08
		internal static int GetLength(object inst)
		{
			return SerializationHelperSql9.SizeInBytes(inst);
		}

		// Token: 0x0600184A RID: 6218 RVA: 0x000AD71C File Offset: 0x000ACB1C
		internal static SqlUdtInfo GetInfoFromType(Type t)
		{
			Type type = t;
			SqlUdtInfo sqlUdtInfo;
			for (;;)
			{
				sqlUdtInfo = SqlUdtInfo.TryGetFromType(t);
				if (sqlUdtInfo != null)
				{
					break;
				}
				t = t.BaseType;
				if (!(t != null))
				{
					goto Block_2;
				}
			}
			return sqlUdtInfo;
			Block_2:
			throw SQL.UDTInvalidSqlType(type.AssemblyQualifiedName);
		}
	}
}
