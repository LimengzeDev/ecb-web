using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004C7 RID: 1223
	public class SiteMapDataSourceView : DataSourceView
	{
		// Token: 0x06003CDD RID: 15581 RVA: 0x000C4D12 File Offset: 0x000C2F12
		public SiteMapDataSourceView(SiteMapDataSource owner, string name, SiteMapNode node) : base(owner, name)
		{
			this._owner = owner;
			this._collection = new SiteMapNodeCollection(node);
		}

		// Token: 0x06003CDE RID: 15582 RVA: 0x000C4D2F File Offset: 0x000C2F2F
		public SiteMapDataSourceView(SiteMapDataSource owner, string name, SiteMapNodeCollection collection) : base(owner, name)
		{
			this._owner = owner;
			this._collection = collection;
		}

		// Token: 0x06003CDF RID: 15583 RVA: 0x000C4D47 File Offset: 0x000C2F47
		protected internal override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
		{
			arguments.RaiseUnsupportedCapabilitiesError(this);
			return this._collection;
		}

		// Token: 0x06003CE0 RID: 15584 RVA: 0x000C4D56 File Offset: 0x000C2F56
		protected override void OnDataSourceViewChanged(EventArgs e)
		{
			this._collection = this._owner.GetPathNodeCollection(base.Name);
			base.OnDataSourceViewChanged(e);
		}

		// Token: 0x06003CE1 RID: 15585 RVA: 0x000B9198 File Offset: 0x000B7398
		public IEnumerable Select(DataSourceSelectArguments arguments)
		{
			return this.ExecuteSelect(arguments);
		}

		// Token: 0x04002396 RID: 9110
		private SiteMapNodeCollection _collection;

		// Token: 0x04002397 RID: 9111
		private SiteMapDataSource _owner;
	}
}
