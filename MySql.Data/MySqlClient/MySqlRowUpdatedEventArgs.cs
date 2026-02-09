using System;
using System.Data;
using System.Data.Common;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200005E RID: 94
	public sealed class MySqlRowUpdatedEventArgs : RowUpdatedEventArgs
	{
		// Token: 0x06000512 RID: 1298 RVA: 0x0001F089 File Offset: 0x0001E089
		public MySqlRowUpdatedEventArgs(DataRow row, IDbCommand command, StatementType statementType, DataTableMapping tableMapping) : base(row, command, statementType, tableMapping)
		{
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x0001F096 File Offset: 0x0001E096
		public new MySqlCommand Command
		{
			get
			{
				return (MySqlCommand)base.Command;
			}
		}
	}
}
