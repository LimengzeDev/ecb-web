using System;
using System.Data.Common;

namespace System.Data.SqlClient
{
	// Token: 0x020001F1 RID: 497
	public sealed class SqlRowUpdatedEventArgs : RowUpdatedEventArgs
	{
		// Token: 0x06001F18 RID: 7960 RVA: 0x000D9388 File Offset: 0x000D8788
		public SqlRowUpdatedEventArgs(DataRow row, IDbCommand command, StatementType statementType, DataTableMapping tableMapping) : base(row, command, statementType, tableMapping)
		{
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06001F19 RID: 7961 RVA: 0x000D93A0 File Offset: 0x000D87A0
		public new SqlCommand Command
		{
			get
			{
				return (SqlCommand)base.Command;
			}
		}
	}
}
