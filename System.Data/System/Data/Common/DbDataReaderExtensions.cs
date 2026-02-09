using System;
using System.Collections.ObjectModel;

namespace System.Data.Common
{
	// Token: 0x020002E1 RID: 737
	public static class DbDataReaderExtensions
	{
		// Token: 0x06002E48 RID: 11848 RVA: 0x001276E8 File Offset: 0x00126AE8
		public static ReadOnlyCollection<DbColumn> GetColumnSchema(this DbDataReader reader)
		{
			if (reader.CanGetColumnSchema())
			{
				return ((IDbColumnSchemaGenerator)reader).GetColumnSchema();
			}
			throw new NotSupportedException();
		}

		// Token: 0x06002E49 RID: 11849 RVA: 0x00127710 File Offset: 0x00126B10
		public static bool CanGetColumnSchema(this DbDataReader reader)
		{
			return reader is IDbColumnSchemaGenerator;
		}
	}
}
