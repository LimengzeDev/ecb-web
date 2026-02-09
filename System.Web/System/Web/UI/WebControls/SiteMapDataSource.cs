using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004C6 RID: 1222
	[Designer("System.Web.UI.Design.WebControls.SiteMapDataSourceDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ParseChildren(true)]
	[PersistChildren(false)]
	[ToolboxBitmap(typeof(SiteMapDataSource))]
	[WebSysDescription("SiteMapDataSource_Description")]
	[WebSysDisplayName("SiteMapDataSource_DisplayName")]
	public class SiteMapDataSource : HierarchicalDataSourceControl, IDataSource, IListSource
	{
		// Token: 0x170011BC RID: 4540
		// (get) Token: 0x06003CC0 RID: 15552 RVA: 0x000C4740 File Offset: 0x000C2940
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("SiteMapDataSource_ContainsListCollection")]
		public virtual bool ContainsListCollection
		{
			get
			{
				return ListSourceHelper.ContainsListCollection(this);
			}
		}

		// Token: 0x170011BD RID: 4541
		// (get) Token: 0x06003CC1 RID: 15553 RVA: 0x000C4748 File Offset: 0x000C2948
		// (set) Token: 0x06003CC2 RID: 15554 RVA: 0x000C47D7 File Offset: 0x000C29D7
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("SiteMapDataSource_Provider")]
		public SiteMapProvider Provider
		{
			get
			{
				if (this._provider != null)
				{
					return this._provider;
				}
				if (string.IsNullOrEmpty(this.SiteMapProvider))
				{
					this._provider = SiteMap.Provider;
					if (this._provider == null)
					{
						throw new HttpException(SR.GetString("SiteMapDataSource_DefaultProviderNotFound"));
					}
				}
				else
				{
					this._provider = SiteMap.Providers[this.SiteMapProvider];
					if (this._provider == null)
					{
						throw new HttpException(SR.GetString("SiteMapDataSource_ProviderNotFound", new object[]
						{
							this.SiteMapProvider
						}));
					}
				}
				return this._provider;
			}
			set
			{
				if (this._provider != value)
				{
					this._provider = value;
					this.OnDataSourceChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x170011BE RID: 4542
		// (get) Token: 0x06003CC3 RID: 15555 RVA: 0x000C47F4 File Offset: 0x000C29F4
		// (set) Token: 0x06003CC4 RID: 15556 RVA: 0x000C481D File Offset: 0x000C2A1D
		[DefaultValue(true)]
		[WebCategory("Behavior")]
		[WebSysDescription("SiteMapDataSource_ShowStartingNode")]
		public virtual bool ShowStartingNode
		{
			get
			{
				object obj = this.ViewState["ShowStartingNode"];
				return obj == null || (bool)obj;
			}
			set
			{
				if (value != this.ShowStartingNode)
				{
					this.ViewState["ShowStartingNode"] = value;
					this.OnDataSourceChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x170011BF RID: 4543
		// (get) Token: 0x06003CC5 RID: 15557 RVA: 0x000C484C File Offset: 0x000C2A4C
		// (set) Token: 0x06003CC6 RID: 15558 RVA: 0x000C4879 File Offset: 0x000C2A79
		[DefaultValue("")]
		[WebCategory("Behavior")]
		[WebSysDescription("SiteMapDataSource_SiteMapProvider")]
		public virtual string SiteMapProvider
		{
			get
			{
				string text = this.ViewState["SiteMapProvider"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				if (value != this.SiteMapProvider)
				{
					this._provider = null;
					this.ViewState["SiteMapProvider"] = value;
					this.OnDataSourceChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x170011C0 RID: 4544
		// (get) Token: 0x06003CC7 RID: 15559 RVA: 0x000C48AC File Offset: 0x000C2AAC
		// (set) Token: 0x06003CC8 RID: 15560 RVA: 0x000C48D5 File Offset: 0x000C2AD5
		[DefaultValue(0)]
		[WebCategory("Behavior")]
		[WebSysDescription("SiteMapDataSource_StartingNodeOffset")]
		public virtual int StartingNodeOffset
		{
			get
			{
				object obj = this.ViewState["StartingNodeOffset"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				if (value != this.StartingNodeOffset)
				{
					this.ViewState["StartingNodeOffset"] = value;
					this.OnDataSourceChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x170011C1 RID: 4545
		// (get) Token: 0x06003CC9 RID: 15561 RVA: 0x000C4904 File Offset: 0x000C2B04
		// (set) Token: 0x06003CCA RID: 15562 RVA: 0x000C492D File Offset: 0x000C2B2D
		[DefaultValue(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("SiteMapDataSource_StartFromCurrentNode")]
		public virtual bool StartFromCurrentNode
		{
			get
			{
				object obj = this.ViewState["StartFromCurrentNode "];
				return obj != null && (bool)obj;
			}
			set
			{
				if (value != this.StartFromCurrentNode)
				{
					this.ViewState["StartFromCurrentNode "] = value;
					this.OnDataSourceChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x170011C2 RID: 4546
		// (get) Token: 0x06003CCB RID: 15563 RVA: 0x000C495C File Offset: 0x000C2B5C
		// (set) Token: 0x06003CCC RID: 15564 RVA: 0x000C4989 File Offset: 0x000C2B89
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebCategory("Behavior")]
		[WebSysDescription("SiteMapDataSource_StartingNodeUrl")]
		public virtual string StartingNodeUrl
		{
			get
			{
				string text = this.ViewState["StartingNodeUrl"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				if (value != this.StartingNodeUrl)
				{
					this.ViewState["StartingNodeUrl"] = value;
					this.OnDataSourceChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x06003CCD RID: 15565 RVA: 0x000C49B8 File Offset: 0x000C2BB8
		private SiteMapNodeCollection GetNodes()
		{
			int num = this.StartingNodeOffset;
			if (!string.IsNullOrEmpty(this.StartingNodeUrl) && this.StartFromCurrentNode)
			{
				throw new InvalidOperationException(SR.GetString("SiteMapDataSource_StartingNodeUrlAndStartFromcurrentNode_Defined"));
			}
			SiteMapNode siteMapNode;
			if (this.StartFromCurrentNode)
			{
				siteMapNode = this.Provider.CurrentNode;
			}
			else if (!string.IsNullOrEmpty(this.StartingNodeUrl))
			{
				siteMapNode = this.Provider.FindSiteMapNode(this.MakeUrlAbsolute(this.StartingNodeUrl));
				if (siteMapNode == null)
				{
					throw new ArgumentException(SR.GetString("SiteMapPath_CannotFindUrl", new object[]
					{
						this.StartingNodeUrl
					}));
				}
			}
			else
			{
				siteMapNode = this.Provider.RootNode;
			}
			if (siteMapNode == null)
			{
				return null;
			}
			if (num <= 0)
			{
				if (num != 0)
				{
					this.Provider.HintNeighborhoodNodes(siteMapNode, Math.Abs(num), 0);
					SiteMapNode parentNode = siteMapNode.ParentNode;
					while (num < 0 && parentNode != null)
					{
						siteMapNode = siteMapNode.ParentNode;
						parentNode = siteMapNode.ParentNode;
						num++;
					}
				}
				return this.GetNodes(siteMapNode);
			}
			SiteMapNode currentNodeAndHintAncestorNodes = this.Provider.GetCurrentNodeAndHintAncestorNodes(-1);
			if (currentNodeAndHintAncestorNodes == null || !currentNodeAndHintAncestorNodes.IsDescendantOf(siteMapNode) || currentNodeAndHintAncestorNodes.Equals(siteMapNode))
			{
				return null;
			}
			SiteMapNode siteMapNode2 = currentNodeAndHintAncestorNodes;
			for (int i = 0; i < num; i++)
			{
				siteMapNode2 = siteMapNode2.ParentNode;
				if (siteMapNode2 == null || siteMapNode2.Equals(siteMapNode))
				{
					return this.GetNodes(currentNodeAndHintAncestorNodes);
				}
			}
			SiteMapNode siteMapNode3 = currentNodeAndHintAncestorNodes;
			while (siteMapNode2 != null && !siteMapNode2.Equals(siteMapNode))
			{
				siteMapNode3 = siteMapNode3.ParentNode;
				siteMapNode2 = siteMapNode2.ParentNode;
			}
			return this.GetNodes(siteMapNode3);
		}

		// Token: 0x06003CCE RID: 15566 RVA: 0x000C4B22 File Offset: 0x000C2D22
		private SiteMapNodeCollection GetNodes(SiteMapNode node)
		{
			if (this.ShowStartingNode)
			{
				return new SiteMapNodeCollection(node);
			}
			return node.ChildNodes;
		}

		// Token: 0x06003CCF RID: 15567 RVA: 0x000C4B39 File Offset: 0x000C2D39
		protected override HierarchicalDataSourceView GetHierarchicalView(string viewPath)
		{
			if (this.Provider == null)
			{
				throw new HttpException(SR.GetString("SiteMapDataSource_ProviderNotFound", new object[]
				{
					this.SiteMapProvider
				}));
			}
			return this.GetTreeView(viewPath);
		}

		// Token: 0x06003CD0 RID: 15568 RVA: 0x000C4B69 File Offset: 0x000C2D69
		public virtual IList GetList()
		{
			return ListSourceHelper.GetList(this);
		}

		// Token: 0x06003CD1 RID: 15569 RVA: 0x000C4B74 File Offset: 0x000C2D74
		internal SiteMapNodeCollection GetPathNodeCollection(string viewPath)
		{
			SiteMapNodeCollection siteMapNodeCollection = null;
			if (string.IsNullOrEmpty(viewPath))
			{
				siteMapNodeCollection = this.GetNodes();
			}
			else
			{
				SiteMapNode siteMapNode = this.Provider.FindSiteMapNodeFromKey(viewPath);
				if (siteMapNode != null)
				{
					siteMapNodeCollection = siteMapNode.ChildNodes;
				}
			}
			if (siteMapNodeCollection == null)
			{
				siteMapNodeCollection = SiteMapNodeCollection.Empty;
			}
			return siteMapNodeCollection;
		}

		// Token: 0x06003CD2 RID: 15570 RVA: 0x000C4BB8 File Offset: 0x000C2DB8
		private HierarchicalDataSourceView GetTreeView(string viewPath)
		{
			if (string.IsNullOrEmpty(viewPath))
			{
				SiteMapNodeCollection nodes = this.GetNodes();
				if (nodes != null)
				{
					return nodes.GetHierarchicalDataSourceView();
				}
			}
			else
			{
				SiteMapNode siteMapNode = this.Provider.FindSiteMapNodeFromKey(viewPath);
				if (siteMapNode != null)
				{
					return siteMapNode.ChildNodes.GetHierarchicalDataSourceView();
				}
			}
			return SiteMapNodeCollection.Empty.GetHierarchicalDataSourceView();
		}

		// Token: 0x06003CD3 RID: 15571 RVA: 0x000C4C08 File Offset: 0x000C2E08
		public virtual DataSourceView GetView(string viewName)
		{
			if (this.Provider == null)
			{
				throw new HttpException(SR.GetString("SiteMapDataSource_ProviderNotFound", new object[]
				{
					this.SiteMapProvider
				}));
			}
			if (this._dataSourceView == null)
			{
				this._dataSourceView = SiteMapNodeCollection.ReadOnly(this.GetPathNodeCollection(viewName)).GetDataSourceView(this, string.Empty);
			}
			return this._dataSourceView;
		}

		// Token: 0x06003CD4 RID: 15572 RVA: 0x000C4C67 File Offset: 0x000C2E67
		public virtual ICollection GetViewNames()
		{
			if (this._viewNames == null)
			{
				this._viewNames = new string[]
				{
					"DefaultView"
				};
			}
			return this._viewNames;
		}

		// Token: 0x06003CD5 RID: 15573 RVA: 0x000C4C8C File Offset: 0x000C2E8C
		private string MakeUrlAbsolute(string url)
		{
			if (url.Length == 0 || !UrlPath.IsRelativeUrl(url))
			{
				return url;
			}
			string appRelativeTemplateSourceDirectory = base.AppRelativeTemplateSourceDirectory;
			if (appRelativeTemplateSourceDirectory.Length == 0)
			{
				return url;
			}
			return UrlPath.Combine(appRelativeTemplateSourceDirectory, url);
		}

		// Token: 0x140000E8 RID: 232
		// (add) Token: 0x06003CD6 RID: 15574 RVA: 0x000C4CC3 File Offset: 0x000C2EC3
		// (remove) Token: 0x06003CD7 RID: 15575 RVA: 0x000C4CCC File Offset: 0x000C2ECC
		event EventHandler IDataSource.DataSourceChanged
		{
			add
			{
				((IHierarchicalDataSource)this).DataSourceChanged += value;
			}
			remove
			{
				((IHierarchicalDataSource)this).DataSourceChanged -= value;
			}
		}

		// Token: 0x06003CD8 RID: 15576 RVA: 0x000C4CD5 File Offset: 0x000C2ED5
		DataSourceView IDataSource.GetView(string viewName)
		{
			return this.GetView(viewName);
		}

		// Token: 0x06003CD9 RID: 15577 RVA: 0x000C4CDE File Offset: 0x000C2EDE
		ICollection IDataSource.GetViewNames()
		{
			return this.GetViewNames();
		}

		// Token: 0x170011C3 RID: 4547
		// (get) Token: 0x06003CDA RID: 15578 RVA: 0x000C4CE6 File Offset: 0x000C2EE6
		bool IListSource.ContainsListCollection
		{
			get
			{
				return !base.DesignMode && this.ContainsListCollection;
			}
		}

		// Token: 0x06003CDB RID: 15579 RVA: 0x000C4CF8 File Offset: 0x000C2EF8
		IList IListSource.GetList()
		{
			if (base.DesignMode)
			{
				return null;
			}
			return this.GetList();
		}

		// Token: 0x04002392 RID: 9106
		private const string DefaultViewName = "DefaultView";

		// Token: 0x04002393 RID: 9107
		private ICollection _viewNames;

		// Token: 0x04002394 RID: 9108
		private SiteMapDataSourceView _dataSourceView;

		// Token: 0x04002395 RID: 9109
		private SiteMapProvider _provider;
	}
}
