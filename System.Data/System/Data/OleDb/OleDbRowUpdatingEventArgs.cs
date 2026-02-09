using System;
using System.Data.Common;

namespace System.Data.OleDb
{
	// Token: 0x02000262 RID: 610
	public sealed class OleDbRowUpdatingEventArgs : RowUpdatingEventArgs
	{
		// Token: 0x06002664 RID: 9828 RVA: 0x00105178 File Offset: 0x00104578
		public OleDbRowUpdatingEventArgs(DataRow dataRow, IDbCommand command, StatementType statementType, DataTableMapping tableMapping) : base(dataRow, command, statementType, tableMapping)
		{
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06002665 RID: 9829 RVA: 0x00105190 File Offset: 0x00104590
		// (set) Token: 0x06002666 RID: 9830 RVA: 0x001051A8 File Offset: 0x001045A8
		public new OleDbCommand Command
		{
			get
			{
				return base.Command as OleDbCommand;
			}
			set
			{
				base.Command = value;
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06002667 RID: 9831 RVA: 0x001051BC File Offset: 0x001045BC
		// (set) Token: 0x06002668 RID: 9832 RVA: 0x001051D0 File Offset: 0x001045D0
		protected override IDbCommand BaseCommand
		{
			get
			{
				return base.BaseCommand;
			}
			set
			{
				base.BaseCommand = (value as OleDbCommand);
			}
		}
	}
}
