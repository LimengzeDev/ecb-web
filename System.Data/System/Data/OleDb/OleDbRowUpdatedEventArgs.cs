using System;
using System.Data.Common;

namespace System.Data.OleDb
{
	// Token: 0x02000260 RID: 608
	public sealed class OleDbRowUpdatedEventArgs : RowUpdatedEventArgs
	{
		// Token: 0x0600265E RID: 9822 RVA: 0x00105148 File Offset: 0x00104548
		public OleDbRowUpdatedEventArgs(DataRow dataRow, IDbCommand command, StatementType statementType, DataTableMapping tableMapping) : base(dataRow, command, statementType, tableMapping)
		{
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x0600265F RID: 9823 RVA: 0x00105160 File Offset: 0x00104560
		public new OleDbCommand Command
		{
			get
			{
				return (OleDbCommand)base.Command;
			}
		}
	}
}
