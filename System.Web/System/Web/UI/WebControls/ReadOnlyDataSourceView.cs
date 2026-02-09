using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004AB RID: 1195
	internal sealed class ReadOnlyDataSourceView : DataSourceView
	{
		// Token: 0x06003BDD RID: 15325 RVA: 0x000C263F File Offset: 0x000C083F
		public ReadOnlyDataSourceView(ReadOnlyDataSource owner, string name, IEnumerable dataSource) : base(owner, name)
		{
			this._dataSource = dataSource;
		}

		// Token: 0x06003BDE RID: 15326 RVA: 0x000C2650 File Offset: 0x000C0850
		protected internal override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
		{
			arguments.RaiseUnsupportedCapabilitiesError(this);
			return this._dataSource;
		}

		// Token: 0x0400234E RID: 9038
		private IEnumerable _dataSource;
	}
}
