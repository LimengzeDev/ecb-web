using System;
using System.Data.Common;

namespace System.Data.SqlClient
{
	// Token: 0x020001F3 RID: 499
	public sealed class SqlRowUpdatingEventArgs : RowUpdatingEventArgs
	{
		// Token: 0x06001F1E RID: 7966 RVA: 0x000D93B8 File Offset: 0x000D87B8
		public SqlRowUpdatingEventArgs(DataRow row, IDbCommand command, StatementType statementType, DataTableMapping tableMapping) : base(row, command, statementType, tableMapping)
		{
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06001F1F RID: 7967 RVA: 0x000D93D0 File Offset: 0x000D87D0
		// (set) Token: 0x06001F20 RID: 7968 RVA: 0x000D93E8 File Offset: 0x000D87E8
		public new SqlCommand Command
		{
			get
			{
				return base.Command as SqlCommand;
			}
			set
			{
				base.Command = value;
			}
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06001F21 RID: 7969 RVA: 0x000D93FC File Offset: 0x000D87FC
		// (set) Token: 0x06001F22 RID: 7970 RVA: 0x000D9410 File Offset: 0x000D8810
		protected override IDbCommand BaseCommand
		{
			get
			{
				return base.BaseCommand;
			}
			set
			{
				base.BaseCommand = (value as SqlCommand);
			}
		}
	}
}
