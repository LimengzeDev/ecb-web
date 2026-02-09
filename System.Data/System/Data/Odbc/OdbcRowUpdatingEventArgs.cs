using System;
using System.Data.Common;

namespace System.Data.Odbc
{
	// Token: 0x020002AD RID: 685
	public sealed class OdbcRowUpdatingEventArgs : RowUpdatingEventArgs
	{
		// Token: 0x060029B9 RID: 10681 RVA: 0x00115E4C File Offset: 0x0011524C
		public OdbcRowUpdatingEventArgs(DataRow row, IDbCommand command, StatementType statementType, DataTableMapping tableMapping) : base(row, command, statementType, tableMapping)
		{
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x060029BA RID: 10682 RVA: 0x00115E64 File Offset: 0x00115264
		// (set) Token: 0x060029BB RID: 10683 RVA: 0x00115E7C File Offset: 0x0011527C
		public new OdbcCommand Command
		{
			get
			{
				return base.Command as OdbcCommand;
			}
			set
			{
				base.Command = value;
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x060029BC RID: 10684 RVA: 0x00115E90 File Offset: 0x00115290
		// (set) Token: 0x060029BD RID: 10685 RVA: 0x00115EA4 File Offset: 0x001152A4
		protected override IDbCommand BaseCommand
		{
			get
			{
				return base.BaseCommand;
			}
			set
			{
				base.BaseCommand = (value as OdbcCommand);
			}
		}
	}
}
