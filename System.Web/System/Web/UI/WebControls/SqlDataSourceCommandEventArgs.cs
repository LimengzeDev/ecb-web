using System;
using System.ComponentModel;
using System.Data.Common;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004D0 RID: 1232
	public class SqlDataSourceCommandEventArgs : CancelEventArgs
	{
		// Token: 0x06003D86 RID: 15750 RVA: 0x000C630C File Offset: 0x000C450C
		public SqlDataSourceCommandEventArgs(DbCommand command)
		{
			this._command = command;
		}

		// Token: 0x170011F7 RID: 4599
		// (get) Token: 0x06003D87 RID: 15751 RVA: 0x000C631B File Offset: 0x000C451B
		public DbCommand Command
		{
			get
			{
				return this._command;
			}
		}

		// Token: 0x040023BD RID: 9149
		private DbCommand _command;
	}
}
