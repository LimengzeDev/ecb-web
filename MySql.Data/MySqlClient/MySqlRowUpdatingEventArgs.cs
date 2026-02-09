using System;
using System.Data;
using System.Data.Common;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200005D RID: 93
	public sealed class MySqlRowUpdatingEventArgs : RowUpdatingEventArgs
	{
		// Token: 0x0600050F RID: 1295 RVA: 0x0001F066 File Offset: 0x0001E066
		public MySqlRowUpdatingEventArgs(DataRow row, IDbCommand command, StatementType statementType, DataTableMapping tableMapping) : base(row, command, statementType, tableMapping)
		{
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000510 RID: 1296 RVA: 0x0001F073 File Offset: 0x0001E073
		// (set) Token: 0x06000511 RID: 1297 RVA: 0x0001F080 File Offset: 0x0001E080
		public new MySqlCommand Command
		{
			get
			{
				return (MySqlCommand)base.Command;
			}
			set
			{
				base.Command = value;
			}
		}
	}
}
