using System;
using System.Data.Common;

namespace System.Data.Odbc
{
	// Token: 0x020002AE RID: 686
	public sealed class OdbcRowUpdatedEventArgs : RowUpdatedEventArgs
	{
		// Token: 0x060029BE RID: 10686 RVA: 0x00115EC0 File Offset: 0x001152C0
		public OdbcRowUpdatedEventArgs(DataRow row, IDbCommand command, StatementType statementType, DataTableMapping tableMapping) : base(row, command, statementType, tableMapping)
		{
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x060029BF RID: 10687 RVA: 0x00115ED8 File Offset: 0x001152D8
		public new OdbcCommand Command
		{
			get
			{
				return (OdbcCommand)base.Command;
			}
		}
	}
}
