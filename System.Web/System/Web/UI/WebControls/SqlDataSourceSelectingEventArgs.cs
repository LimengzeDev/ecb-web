using System;
using System.Data.Common;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004D6 RID: 1238
	public class SqlDataSourceSelectingEventArgs : SqlDataSourceCommandEventArgs
	{
		// Token: 0x06003D92 RID: 15762 RVA: 0x000C633A File Offset: 0x000C453A
		public SqlDataSourceSelectingEventArgs(DbCommand command, DataSourceSelectArguments arguments) : base(command)
		{
			this._arguments = arguments;
		}

		// Token: 0x170011F9 RID: 4601
		// (get) Token: 0x06003D93 RID: 15763 RVA: 0x000C634A File Offset: 0x000C454A
		public DataSourceSelectArguments Arguments
		{
			get
			{
				return this._arguments;
			}
		}

		// Token: 0x040023C5 RID: 9157
		private DataSourceSelectArguments _arguments;
	}
}
