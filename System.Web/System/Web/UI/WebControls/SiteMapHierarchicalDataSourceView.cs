using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004C8 RID: 1224
	public class SiteMapHierarchicalDataSourceView : HierarchicalDataSourceView
	{
		// Token: 0x06003CE2 RID: 15586 RVA: 0x000C4D76 File Offset: 0x000C2F76
		public SiteMapHierarchicalDataSourceView(SiteMapNode node)
		{
			this._collection = new SiteMapNodeCollection(node);
		}

		// Token: 0x06003CE3 RID: 15587 RVA: 0x000C4D8A File Offset: 0x000C2F8A
		public SiteMapHierarchicalDataSourceView(SiteMapNodeCollection collection)
		{
			this._collection = collection;
		}

		// Token: 0x06003CE4 RID: 15588 RVA: 0x000C4D99 File Offset: 0x000C2F99
		public override IHierarchicalEnumerable Select()
		{
			return this._collection;
		}

		// Token: 0x04002398 RID: 9112
		private SiteMapNodeCollection _collection;
	}
}
