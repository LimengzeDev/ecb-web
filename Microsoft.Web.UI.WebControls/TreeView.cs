using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.Web.UI.WebControls.Design;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000032 RID: 50
	[Designer(typeof(TreeViewDesigner))]
	[ParseChildren(false)]
	[ControlBuilder(typeof(TreeViewControlBuilder))]
	[ToolboxBitmap(typeof(TreeView))]
	public class TreeView : BasePostBackControl
	{
		// Token: 0x1400000E RID: 14
		// (add) Token: 0x060002E5 RID: 741 RVA: 0x0000DA0C File Offset: 0x0000CA0C
		// (remove) Token: 0x060002E6 RID: 742 RVA: 0x0000DA30 File Offset: 0x0000CA30
		[ResDescription("TreeExpand")]
		public event ClickEventHandler Expand;

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x060002E7 RID: 743 RVA: 0x0000DA54 File Offset: 0x0000CA54
		// (remove) Token: 0x060002E8 RID: 744 RVA: 0x0000DA78 File Offset: 0x0000CA78
		[ResDescription("TreeCollapse")]
		public event ClickEventHandler Collapse;

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x060002E9 RID: 745 RVA: 0x0000DA9C File Offset: 0x0000CA9C
		// (remove) Token: 0x060002EA RID: 746 RVA: 0x0000DAC0 File Offset: 0x0000CAC0
		[ResDescription("TreeCheck")]
		public event ClickEventHandler Check;

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x060002EB RID: 747 RVA: 0x0000DAE4 File Offset: 0x0000CAE4
		// (remove) Token: 0x060002EC RID: 748 RVA: 0x0000DB08 File Offset: 0x0000CB08
		[ResDescription("TreeSelectedIndexChanged")]
		public event SelectEventHandler SelectedIndexChange;

		// Token: 0x060002ED RID: 749 RVA: 0x0000DB2C File Offset: 0x0000CB2C
		public TreeView()
		{
			this._TreeNodeTypes = new TreeNodeTypeCollection(this);
			this._Nodes = new TreeNodeCollection(this);
			this._bFocused = false;
			this._bCreated = false;
			this._HoverStyle = new CssCollection();
			this._DefaultStyle = new CssCollection();
			this._SelectedStyle = new CssCollection();
			this._scrollTop = (this._scrollLeft = -1);
			this._parentTop = (this._parentLeft = -1);
			this._eventList = new ArrayList();
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000DBB4 File Offset: 0x0000CBB4
		protected virtual void OnExpand(TreeViewClickEventArgs e)
		{
			if (this.Expand != null)
			{
				this.Expand(this, e);
			}
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000DBD8 File Offset: 0x0000CBD8
		protected virtual void OnCollapse(TreeViewClickEventArgs e)
		{
			if (this.Collapse != null)
			{
				this.Collapse(this, e);
			}
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0000DBFC File Offset: 0x0000CBFC
		protected virtual void OnCheck(TreeViewClickEventArgs e)
		{
			if (this.Check != null)
			{
				this.Check(this, e);
			}
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0000DC20 File Offset: 0x0000CC20
		protected internal virtual void DoSelectedIndexChange(TreeViewSelectEventArgs e)
		{
			TreeNode nodeFromIndex = this.GetNodeFromIndex(e.OldNode);
			if (nodeFromIndex != null)
			{
				nodeFromIndex.Selected = false;
			}
			nodeFromIndex = this.GetNodeFromIndex(e.NewNode);
			if (nodeFromIndex != null)
			{
				nodeFromIndex.Selected = true;
				this.SelectedNodeIndex = e.NewNode;
			}
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000DC68 File Offset: 0x0000CC68
		protected internal virtual void OnSelectedIndexChange(TreeViewSelectEventArgs e)
		{
			if (this.SelectedIndexChange != null)
			{
				this.SelectedIndexChange(this, e);
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x0000DC8C File Offset: 0x0000CC8C
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x0000DCA0 File Offset: 0x0000CCA0
		[ResDescription("ParentHoverStyle")]
		[Category("Styles")]
		[DefaultValue(typeof(CssCollection), "")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public CssCollection HoverStyle
		{
			get
			{
				return this._HoverStyle;
			}
			set
			{
				this._HoverStyle = value;
				if (base.IsTrackingViewState)
				{
					((IStateManager)this._HoverStyle).TrackViewState();
					this._HoverStyle.Dirty = true;
				}
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x0000DCD4 File Offset: 0x0000CCD4
		// (set) Token: 0x060002F6 RID: 758 RVA: 0x0000DCE8 File Offset: 0x0000CCE8
		[PersistenceMode(PersistenceMode.Attribute)]
		[DefaultValue(typeof(CssCollection), "")]
		[ResDescription("ParentDefaultStyle")]
		[Category("Styles")]
		public CssCollection DefaultStyle
		{
			get
			{
				return this._DefaultStyle;
			}
			set
			{
				this._DefaultStyle = value;
				if (base.IsTrackingViewState)
				{
					((IStateManager)this._DefaultStyle).TrackViewState();
					this._DefaultStyle.Dirty = true;
				}
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x0000DD1C File Offset: 0x0000CD1C
		// (set) Token: 0x060002F8 RID: 760 RVA: 0x0000DD30 File Offset: 0x0000CD30
		[ResDescription("ParentSelectedStyle")]
		[Category("Styles")]
		[DefaultValue(typeof(CssCollection), "")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public CssCollection SelectedStyle
		{
			get
			{
				return this._SelectedStyle;
			}
			set
			{
				this._SelectedStyle = value;
				if (base.IsTrackingViewState)
				{
					((IStateManager)this._SelectedStyle).TrackViewState();
					this._SelectedStyle.Dirty = true;
				}
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x0000DD64 File Offset: 0x0000CD64
		// (set) Token: 0x060002FA RID: 762 RVA: 0x0000DD94 File Offset: 0x0000CD94
		[PersistenceMode(PersistenceMode.Attribute)]
		[Category("Appearance")]
		[DefaultValue("")]
		[ResDescription("TreeImageUrl")]
		[Editor(typeof(ImageUrlEditor), typeof(UITypeEditor))]
		public string ImageUrl
		{
			get
			{
				object obj = this.ViewState["ImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ImageUrl"] = value;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060002FB RID: 763 RVA: 0x0000DDB4 File Offset: 0x0000CDB4
		// (set) Token: 0x060002FC RID: 764 RVA: 0x0000DDE4 File Offset: 0x0000CDE4
		[ResDescription("TreeSelectedImageUrl")]
		[Category("Appearance")]
		[DefaultValue("")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[Editor(typeof(ImageUrlEditor), typeof(UITypeEditor))]
		public string SelectedImageUrl
		{
			get
			{
				object obj = this.ViewState["SelectedImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["SelectedImageUrl"] = value;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060002FD RID: 765 RVA: 0x0000DE04 File Offset: 0x0000CE04
		// (set) Token: 0x060002FE RID: 766 RVA: 0x0000DE34 File Offset: 0x0000CE34
		[PersistenceMode(PersistenceMode.Attribute)]
		[Category("Appearance")]
		[Editor(typeof(ImageUrlEditor), typeof(UITypeEditor))]
		[ResDescription("TreeExpandedImageUrl")]
		[DefaultValue("")]
		public string ExpandedImageUrl
		{
			get
			{
				object obj = this.ViewState["ExpandedImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ExpandedImageUrl"] = value;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060002FF RID: 767 RVA: 0x0000DE54 File Offset: 0x0000CE54
		// (set) Token: 0x06000300 RID: 768 RVA: 0x0000DE84 File Offset: 0x0000CE84
		[Category("Behavior")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("TreeTarget")]
		[DefaultValue("")]
		public string Target
		{
			get
			{
				object obj = this.ViewState["Target"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["Target"] = value;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000301 RID: 769 RVA: 0x0000DEA4 File Offset: 0x0000CEA4
		// (set) Token: 0x06000302 RID: 770 RVA: 0x0000DED4 File Offset: 0x0000CED4
		[DefaultValue("")]
		[Category("Data")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[Editor(typeof(NodeTypeEditor), typeof(UITypeEditor))]
		[ResDescription("TreeChildType")]
		public string ChildType
		{
			get
			{
				object obj = this.ViewState["ChildType"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ChildType"] = value;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000303 RID: 771 RVA: 0x0000DEF4 File Offset: 0x0000CEF4
		// (set) Token: 0x06000304 RID: 772 RVA: 0x0000DF24 File Offset: 0x0000CF24
		[Category("Data")]
		[ResDescription("TreeNodeSrc")]
		[DefaultValue("")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public string TreeNodeSrc
		{
			get
			{
				object obj = this.ViewState["TreeNodeSrc"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["TreeNodeSrc"] = value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000305 RID: 773 RVA: 0x0000DF44 File Offset: 0x0000CF44
		// (set) Token: 0x06000306 RID: 774 RVA: 0x0000DF74 File Offset: 0x0000CF74
		[DefaultValue("")]
		[Category("Data")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("TreeNodeXsltSrc")]
		public string TreeNodeXsltSrc
		{
			get
			{
				object obj = this.ViewState["TreeNodeXsltSrc"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["TreeNodeXsltSrc"] = value;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0000DF94 File Offset: 0x0000CF94
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		[ResDescription("TreeNodeTypes")]
		[DefaultValue(null)]
		[Category("Data")]
		public TreeNodeTypeCollection TreeNodeTypes
		{
			get
			{
				return this._TreeNodeTypes;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000308 RID: 776 RVA: 0x0000DFA8 File Offset: 0x0000CFA8
		[MergableProperty(false)]
		[Category("Data")]
		[ResDescription("TreeNodes")]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		[DefaultValue(null)]
		public TreeNodeCollection Nodes
		{
			get
			{
				return this._Nodes;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0000DFBC File Offset: 0x0000CFBC
		// (set) Token: 0x0600030A RID: 778 RVA: 0x0000DFE8 File Offset: 0x0000CFE8
		[DefaultValue(false)]
		[ResDescription("AutoPostBack")]
		[Category("Behavior")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public bool AutoPostBack
		{
			get
			{
				object obj = this.ViewState["AutoPostBack"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["AutoPostBack"] = value;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600030B RID: 779 RVA: 0x0000E00C File Offset: 0x0000D00C
		// (set) Token: 0x0600030C RID: 780 RVA: 0x0000E038 File Offset: 0x0000D038
		[DefaultValue(true)]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("TreeShowLines")]
		[Category("Appearance")]
		public bool ShowLines
		{
			get
			{
				object obj = this.ViewState["ShowLines"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["ShowLines"] = value;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600030D RID: 781 RVA: 0x0000E05C File Offset: 0x0000D05C
		// (set) Token: 0x0600030E RID: 782 RVA: 0x0000E088 File Offset: 0x0000D088
		[ResDescription("TreeToolTip")]
		[Category("Appearance")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[DefaultValue(true)]
		public bool ShowToolTip
		{
			get
			{
				object obj = this.ViewState["ShowToolTip"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["ShowToolTip"] = value;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600030F RID: 783 RVA: 0x0000E0AC File Offset: 0x0000D0AC
		// (set) Token: 0x06000310 RID: 784 RVA: 0x0000E0D8 File Offset: 0x0000D0D8
		[ResDescription("TreeShowPlus")]
		[Category("Appearance")]
		[DefaultValue(true)]
		[PersistenceMode(PersistenceMode.Attribute)]
		public bool ShowPlus
		{
			get
			{
				object obj = this.ViewState["ShowPlus"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["ShowPlus"] = value;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000311 RID: 785 RVA: 0x0000E0FC File Offset: 0x0000D0FC
		// (set) Token: 0x06000312 RID: 786 RVA: 0x0000E130 File Offset: 0x0000D130
		[Category("Behavior")]
		[DefaultValue(false)]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("TreeSelectExpands")]
		public bool SelectExpands
		{
			get
			{
				object obj = this.ViewState["SelectExpands"];
				if (obj != null)
				{
					return (bool)obj;
				}
				return !this.ShowPlus;
			}
			set
			{
				this.ViewState["SelectExpands"] = value;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000313 RID: 787 RVA: 0x0000E154 File Offset: 0x0000D154
		// (set) Token: 0x06000314 RID: 788 RVA: 0x0000E180 File Offset: 0x0000D180
		[Category("Behavior")]
		[ResDescription("TreeAutoSelect")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[DefaultValue(false)]
		public bool AutoSelect
		{
			get
			{
				object obj = this.ViewState["AutoSelect"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["AutoSelect"] = value;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000315 RID: 789 RVA: 0x0000E1A4 File Offset: 0x0000D1A4
		// (set) Token: 0x06000316 RID: 790 RVA: 0x0000E1D0 File Offset: 0x0000D1D0
		[ResDescription("TreeIndent")]
		[Category("Appearance")]
		[DefaultValue(19)]
		[PersistenceMode(PersistenceMode.Attribute)]
		public int Indent
		{
			get
			{
				object obj = this.ViewState["Indent"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 19;
			}
			set
			{
				this.ViewState["Indent"] = value;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000317 RID: 791 RVA: 0x0000E1F4 File Offset: 0x0000D1F4
		// (set) Token: 0x06000318 RID: 792 RVA: 0x0000E228 File Offset: 0x0000D228
		[DefaultValue("")]
		[Category("Data")]
		[ResDescription("TreeSystemImagesPath")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public string SystemImagesPath
		{
			get
			{
				object obj = this.ViewState["SystemImagesPath"];
				if (obj != null)
				{
					return (string)obj;
				}
				return base.AddPathToFilename("treeimages/");
			}
			set
			{
				string text = value;
				if (text.Length > 0 && text[text.Length - 1] != '/')
				{
					text += '/';
				}
				this.ViewState["SystemImagesPath"] = text;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000319 RID: 793 RVA: 0x0000E274 File Offset: 0x0000D274
		// (set) Token: 0x0600031A RID: 794 RVA: 0x0000E2A4 File Offset: 0x0000D2A4
		[Category("Data")]
		[ResDescription("TreeNodeTypeSrc")]
		[DefaultValue("")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public string TreeNodeTypeSrc
		{
			get
			{
				object obj = this.ViewState["TreeNodeTypeSrc"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["TreeNodeTypeSrc"] = value;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600031B RID: 795 RVA: 0x0000E2C4 File Offset: 0x0000D2C4
		// (set) Token: 0x0600031C RID: 796 RVA: 0x0000E308 File Offset: 0x0000D308
		[ResDescription("TreeSelectedNodeIndex")]
		[DefaultValue("")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[Category("Data")]
		public string SelectedNodeIndex
		{
			get
			{
				object obj = this.ViewState["SelectedNodeIndex"];
				if (obj != null)
				{
					return (string)obj;
				}
				if (this.Nodes.Count <= 0)
				{
					return string.Empty;
				}
				return "0";
			}
			set
			{
				if (!this.IsValidIndex(value))
				{
					throw new Exception(string.Format(Util.GetStringResource("TreeInvalidIndexFormat"), value));
				}
				TreeNode nodeFromIndex = this.GetNodeFromIndex(value);
				if (this._bCreated && value != null && !(value == string.Empty) && (nodeFromIndex == null || !nodeFromIndex.IsVisible))
				{
					throw new Exception(string.Format(Util.GetStringResource("TreeInvisibleSelectedNode"), value));
				}
				if (value != (string)this.ViewState["SelectedNodeIndex"])
				{
					this.ViewState["SelectedNodeIndex"] = value;
					return;
				}
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600031D RID: 797 RVA: 0x0000E3A4 File Offset: 0x0000D3A4
		// (set) Token: 0x0600031E RID: 798 RVA: 0x0000E3D4 File Offset: 0x0000D3D4
		internal string HoverNodeIndex
		{
			get
			{
				object obj = this.ViewState["HoverNodeIndex"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if ((string)this.ViewState["HoverNodeIndex"] != value)
				{
					this.ViewState["HoverNodeIndex"] = value;
				}
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600031F RID: 799 RVA: 0x0000E410 File Offset: 0x0000D410
		// (set) Token: 0x06000320 RID: 800 RVA: 0x0000E43C File Offset: 0x0000D43C
		[DefaultValue(0)]
		[PersistenceMode(PersistenceMode.Attribute)]
		[Category("Behavior")]
		[ResDescription("TreeExpandLevel")]
		public int ExpandLevel
		{
			get
			{
				object obj = this.ViewState["ExpandLevel"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 0;
			}
			set
			{
				this.ViewState["ExpandLevel"] = value;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000321 RID: 801 RVA: 0x0000E460 File Offset: 0x0000D460
		internal bool IsInitialized
		{
			get
			{
				return base.IsTrackingViewState;
			}
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0000E474 File Offset: 0x0000D474
		protected override void AddParsedSubObject(object obj)
		{
			if (obj is TreeNode)
			{
				this._Nodes.Add((TreeNode)obj);
				return;
			}
			if (obj is TreeNodeType)
			{
				this._TreeNodeTypes.Add((TreeNodeType)obj);
			}
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0000E4B4 File Offset: 0x0000D4B4
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Controls.Clear();
			if (!this.Page.IsPostBack)
			{
				this.ReadTreeNodeTypeXmlSrc();
				this.ReadTreeNodeXmlSrc();
				foreach (object obj in this.Nodes)
				{
					TreeNode treeNode = (TreeNode)obj;
					treeNode.OnInit();
				}
			}
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0000E544 File Offset: 0x0000D544
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this._bCreated = true;
			if ((this.SelectedNodeIndex == "" || this.SelectedNodeIndex == string.Empty) && this.Nodes.Count > 0)
			{
				this.SelectedNodeIndex = "0";
			}
			TreeNode nodeFromIndex = this.GetNodeFromIndex(this.SelectedNodeIndex);
			if (nodeFromIndex != null)
			{
				nodeFromIndex.Selected = true;
			}
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0000E5B4 File Offset: 0x0000D5B4
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		// Token: 0x06000326 RID: 806 RVA: 0x0000E5C8 File Offset: 0x0000D5C8
		private bool IsValidIndex(string strIndex)
		{
			if (strIndex == null || strIndex == string.Empty)
			{
				return true;
			}
			Regex regex = new Regex("[^0-9.]");
			return !regex.IsMatch(strIndex) && strIndex[0] != '.' && strIndex.IndexOf("..") == -1;
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0000E61C File Offset: 0x0000D61C
		public TreeNode GetNodeFromIndex(string strIndex)
		{
			if (strIndex == null || strIndex.Length == 0)
			{
				return null;
			}
			string[] array = strIndex.Split(new char[]
			{
				'.'
			});
			int i = 0;
			TreeNodeCollection nodes = this.Nodes;
			int num;
			while (i < array.GetLength(0) - 1)
			{
				num = Convert.ToInt32(array[i]);
				if (num >= nodes.Count)
				{
					return null;
				}
				nodes = nodes[num].Nodes;
				i++;
			}
			num = Convert.ToInt32(array[i]);
			if (num >= nodes.Count)
			{
				return null;
			}
			return nodes[num];
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0000E6A4 File Offset: 0x0000D6A4
		protected override bool ProcessData(string strData)
		{
			if (strData == null || strData == string.Empty)
			{
				return false;
			}
			string[] array = strData.Split(new char[]
			{
				'|'
			});
			if (array[0] == "1")
			{
				this._bFocused = true;
			}
			this.HoverNodeIndex = array[1];
			if (array[2] != string.Empty)
			{
				try
				{
					this._scrollTop = Convert.ToInt32(array[2]);
				}
				catch
				{
				}
			}
			if (array[3] != string.Empty)
			{
				try
				{
					this._scrollLeft = Convert.ToInt32(array[3]);
				}
				catch
				{
				}
			}
			if (array[4] != string.Empty)
			{
				try
				{
					this._parentTop = Convert.ToInt32(array[4]);
				}
				catch
				{
				}
			}
			if (array[5] != string.Empty)
			{
				try
				{
					this._parentLeft = Convert.ToInt32(array[5]);
				}
				catch
				{
				}
			}
			return array[6] != null && array[6] != string.Empty && this.ProcessEvents(array[6]);
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0000E804 File Offset: 0x0000D804
		protected override void RaisePostBackEvent(string eventArg)
		{
			this.ProcessEvents(eventArg);
			this.RaisePostDataChangedEvent();
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0000E820 File Offset: 0x0000D820
		protected bool ProcessEvents(string eventArg)
		{
			if (eventArg == null || eventArg == string.Empty || eventArg == " ")
			{
				return false;
			}
			string[] array = eventArg.Split(new char[]
			{
				';'
			});
			foreach (string text in array)
			{
				string[] array3 = text.Split(new char[]
				{
					','
				});
				if (array3[0].Length > 0)
				{
					if (array3[0].Equals("onselectedindexchange") && array3.GetLength(0) == 3)
					{
						TreeViewSelectEventArgs treeViewSelectEventArgs = new TreeViewSelectEventArgs(array3[1], array3[2]);
						TreeNode nodeFromIndex = this.GetNodeFromIndex(array3[2]);
						if (nodeFromIndex != null)
						{
							nodeFromIndex.LowerPostBackEvent(array3[0]);
						}
						this.DoSelectedIndexChange(treeViewSelectEventArgs);
						this._eventList.Add("s");
						this._eventList.Add(treeViewSelectEventArgs);
					}
					else if ((array3[0].Equals("onexpand") || array3[0].Equals("oncollapse") || array3[0].Equals("oncheck")) && array3.GetLength(0) == 2)
					{
						TreeViewClickEventArgs value = new TreeViewClickEventArgs(array3[1]);
						if (array3[0].Equals("onexpand"))
						{
							this._eventList.Add("e");
						}
						else if (array3[0].Equals("oncollapse"))
						{
							this._eventList.Add("c");
						}
						else
						{
							this._eventList.Add("k");
						}
						this._eventList.Add(value);
						TreeNode nodeFromIndex = this.GetNodeFromIndex(array3[1]);
						if (nodeFromIndex != null)
						{
							nodeFromIndex.LowerPostBackEvent(array3[0]);
						}
					}
				}
			}
			return this._eventList.Count > 0;
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0000E9E8 File Offset: 0x0000D9E8
		protected override void RaisePostDataChangedEvent()
		{
			for (int i = 0; i < this._eventList.Count; i += 2)
			{
				string a = (string)this._eventList[i];
				if (a == "s")
				{
					this.OnSelectedIndexChange((TreeViewSelectEventArgs)this._eventList[i + 1]);
				}
				else if (a == "e")
				{
					this.OnExpand((TreeViewClickEventArgs)this._eventList[i + 1]);
				}
				else if (a == "c")
				{
					this.OnCollapse((TreeViewClickEventArgs)this._eventList[i + 1]);
				}
				else
				{
					this.OnCheck((TreeViewClickEventArgs)this._eventList[i + 1]);
				}
			}
			this._eventList.Clear();
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0000EAC0 File Offset: 0x0000DAC0
		internal TreeView ReadXmlSrc(string TreeNodeSrc, string TreeNodeXsltSrc, string strOuter)
		{
			bool flag = false;
			if (TreeNodeSrc != string.Empty)
			{
				XmlTextReader xmlTextReader;
				try
				{
					xmlTextReader = this.GetXmlReaderFromUri(TreeNodeSrc, TreeNodeXsltSrc);
					flag = xmlTextReader.Read();
				}
				catch
				{
					xmlTextReader = this.GetXmlReaderFromString(TreeNodeSrc, TreeNodeXsltSrc);
					if (xmlTextReader != null)
					{
						flag = xmlTextReader.Read();
					}
				}
				if (xmlTextReader != null && flag)
				{
					if (!xmlTextReader.IsStartElement(strOuter))
					{
						throw new Exception(string.Format(Util.GetStringResource("TreeMissingOuterContainer"), TreeNodeSrc, TreeNodeXsltSrc));
					}
					string text = xmlTextReader.ReadInnerXml();
					text = string.Concat(new string[]
					{
						"<%@ Register TagPrefix='_TreeViewPrefix' Assembly='",
						typeof(TreeView).Assembly.ToString(),
						"' Namespace='Microsoft.Web.UI.WebControls' %><%@ import Namespace='Microsoft.Web.UI.WebControls' %><_TreeViewPrefix:TREEVIEW runat='server'>",
						text,
						"</_TreeViewPrefix:TREEVIEW>"
					});
					Control control = this.Page.ParseControl(text);
					return (TreeView)control.Controls[0];
				}
			}
			return null;
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0000EBC4 File Offset: 0x0000DBC4
		internal XmlTextReader GetXmlReaderFromUri(string TreeNodeSrc, string TreeNodeXsltSrc)
		{
			Uri uri = new Uri(this.Page.Request.Url, TreeNodeSrc);
			if (TreeNodeXsltSrc != string.Empty)
			{
				XPathDocument xmldoc = new XPathDocument(uri.AbsoluteUri);
				return this.GetXmlReaderFromXPathDoc(xmldoc, TreeNodeXsltSrc);
			}
			return new XmlTextReader(uri.AbsoluteUri);
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0000EC18 File Offset: 0x0000DC18
		internal XmlTextReader GetXmlReaderFromString(string TreeNodeSrc, string TreeNodeXsltSrc)
		{
			StringReader stringReader = new StringReader(TreeNodeSrc);
			if (TreeNodeXsltSrc != string.Empty)
			{
				XPathDocument xmldoc = new XPathDocument(stringReader);
				return this.GetXmlReaderFromXPathDoc(xmldoc, TreeNodeXsltSrc);
			}
			return new XmlTextReader(stringReader);
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0000EC50 File Offset: 0x0000DC50
		internal XmlTextReader GetXmlReaderFromXPathDoc(XPathDocument xmldoc, string TreeNodeXsltSrc)
		{
			XslTransform xslTransform = new XslTransform();
			Uri uri = new Uri(this.Page.Request.Url, TreeNodeXsltSrc);
			xslTransform.Load(uri.AbsoluteUri);
			MemoryStream memoryStream = new MemoryStream();
			xslTransform.Transform(((IXPathNavigable)xmldoc).CreateNavigator(), null, memoryStream);
			memoryStream.Position = 0L;
			return new XmlTextReader(memoryStream);
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0000ECA8 File Offset: 0x0000DCA8
		internal void ReadTreeNodeTypeXmlSrc()
		{
			TreeView treeView = this.ReadXmlSrc(this.TreeNodeTypeSrc, string.Empty, "TREENODETYPES");
			if (treeView != null)
			{
				TreeNodeTypeCollection treeNodeTypeCollection = new TreeNodeTypeCollection(this);
				((IStateManager)treeNodeTypeCollection).TrackViewState();
				treeNodeTypeCollection.Clear();
				if (treeView.TreeNodeTypes != null)
				{
					for (int i = 0; i < treeView.TreeNodeTypes.Count; i++)
					{
						treeNodeTypeCollection.Add(treeView.TreeNodeTypes[i]);
						treeView.TreeNodeTypes[i].SetViewStateDirty();
					}
				}
				this._TreeNodeTypes = treeNodeTypeCollection;
			}
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0000ED2C File Offset: 0x0000DD2C
		protected override void OnPreRender(EventArgs e)
		{
			if ((this.SelectedNodeIndex == "" || this.SelectedNodeIndex == string.Empty) && this.Nodes.Count > 0)
			{
				this.SelectedNodeIndex = "0";
			}
			else
			{
				this.SelectedNodeIndex = this.SelectedNodeIndex;
			}
			if (!this.IsValidIndex(this.HoverNodeIndex))
			{
				throw new Exception(string.Format(Util.GetStringResource("TreeInvalidIndexFormat"), this.HoverNodeIndex));
			}
			base.OnPreRender(e);
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0000EDB4 File Offset: 0x0000DDB4
		protected override void RenderUpLevelPath(HtmlTextWriter output)
		{
			output.Write("<?XML:NAMESPACE PREFIX=TVNS />\n<?IMPORT NAMESPACE=TVNS IMPLEMENTATION=\"" + base.AddPathToFilename("treeview.htc") + "\" />");
			output.WriteLine();
			this.AddAttributesToRender(output);
			string cssText = this.DefaultStyle.CssText;
			if (cssText != string.Empty)
			{
				output.AddAttribute("defaultStyle", cssText);
			}
			cssText = this.HoverStyle.CssText;
			if (cssText != string.Empty)
			{
				output.AddAttribute("hoverStyle", cssText);
			}
			cssText = this.SelectedStyle.CssText;
			if (cssText != string.Empty)
			{
				output.AddAttribute("selectedStyle", cssText);
			}
			if (this.ImageUrl != string.Empty)
			{
				output.AddAttribute("imageUrl", this.ImageUrl);
			}
			if (this.SelectedImageUrl != string.Empty)
			{
				output.AddAttribute("selectedImageUrl", this.SelectedImageUrl);
			}
			if (this.ExpandedImageUrl != string.Empty)
			{
				output.AddAttribute("expandedImageUrl", this.ExpandedImageUrl);
			}
			if (this.ChildType != string.Empty)
			{
				output.AddAttribute("childType", this.ChildType);
			}
			if (this.Target != string.Empty)
			{
				output.AddAttribute("target", this.Target);
			}
			output.AddAttribute("selectedNodeIndex", this.SelectedNodeIndex);
			output.AddAttribute("HelperID", this.HelperID);
			output.AddAttribute("systemImagesPath", this.SystemImagesPath);
			if (this.HoverNodeIndex != string.Empty)
			{
				output.AddAttribute("HoverNodeIndex", this.HoverNodeIndex);
			}
			if (!this.ShowLines)
			{
				output.AddAttribute("showLines", "false");
				output.AddAttribute("indent", this.Indent.ToString());
			}
			if (!this.ShowPlus)
			{
				output.AddAttribute("showPlus", "false");
			}
			if (!this.ShowToolTip)
			{
				output.AddAttribute("showToolTip", "false");
			}
			if (this.SelectExpands)
			{
				output.AddAttribute("selectExpands", "true");
			}
			if (this.AutoSelect)
			{
				output.AddAttribute("autoSelect", "true");
			}
			if (this._bFocused)
			{
				output.AddAttribute("Focused", "true");
			}
			if (this._scrollTop >= 0)
			{
				output.AddAttribute("__scrollTop", this._scrollTop.ToString());
			}
			if (this._scrollLeft >= 0)
			{
				output.AddAttribute("__scrollLeft", this._scrollLeft.ToString());
			}
			if (this._bFocused)
			{
				if (this._parentTop >= 0)
				{
					output.AddAttribute("__parentTop", this._parentTop.ToString());
				}
				if (this._parentLeft >= 0)
				{
					output.AddAttribute("__parentLeft", this._parentLeft.ToString());
				}
			}
			if (this.Page != null)
			{
				output.AddAttribute("onexpand", "javascript: if (this.clickedNodeIndex != null) this.queueEvent('onexpand', this.clickedNodeIndex)");
				output.AddAttribute("oncollapse", "javascript: if (this.clickedNodeIndex != null) this.queueEvent('oncollapse', this.clickedNodeIndex)");
				output.AddAttribute("oncheck", "javascript: if (this.clickedNodeIndex != null) this.queueEvent('oncheck', this.clickedNodeIndex)");
				output.AddAttribute("onselectedindexchange", "javascript: if (event.oldTreeNodeIndex != event.newTreeNodeIndex) this.queueEvent('onselectedindexchange', event.oldTreeNodeIndex + ',' + event.newTreeNodeIndex)");
				if (this.AutoPostBack)
				{
					string text = this.Page.GetPostBackEventReference(this, "");
					text = text.Replace("'", "\\'");
					text = "javascript: window.setTimeout('" + text + "', 0, 'JavaScript')";
					output.AddAttribute("onfirequeuedevents", text);
				}
			}
			output.RenderBeginTag("tvns:treeview");
			base.RenderUpLevelPath(output);
			output.RenderEndTag();
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0000F13C File Offset: 0x0000E13C
		protected override void RenderDownLevelPath(HtmlTextWriter output)
		{
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(output);
			base.ControlStyle.AddAttributesToRender(htmlTextWriter);
			this.AddAttributesToRender(htmlTextWriter);
			htmlTextWriter.RenderBeginTag("DIV");
			output.AddAttribute("CELLSPACING", "0");
			output.AddAttribute("CELLPADDING", "0");
			output.AddAttribute("BORDER", "0");
			output.RenderBeginTag("TABLE");
			base.RenderDownLevelPath(output);
			output.RenderEndTag();
			htmlTextWriter.RenderEndTag();
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0000F1BC File Offset: 0x0000E1BC
		protected override void RenderDesignerPath(HtmlTextWriter output)
		{
			this.RenderDownLevelPath(output);
		}

		// Token: 0x06000335 RID: 821 RVA: 0x0000F1D0 File Offset: 0x0000E1D0
		private void ReadTreeNodeXmlSrc()
		{
			if (this.TreeNodeSrc != string.Empty)
			{
				TreeView treeView = this.ReadXmlSrc(this.TreeNodeSrc, this.TreeNodeXsltSrc, "TREENODES");
				if (treeView != null)
				{
					TreeNodeCollection nodes = treeView.Nodes;
					this.CopyXmlNodesIntoTree(nodes, this);
				}
			}
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0000F21C File Offset: 0x0000E21C
		internal void CopyXmlNodesIntoTree(TreeNodeCollection col, object dest)
		{
			TreeNodeCollection treeNodeCollection = (dest is TreeView) ? ((TreeView)dest)._Nodes : ((TreeNode)dest)._Nodes;
			treeNodeCollection.Clear();
			if (col != null)
			{
				while (col.Count > 0)
				{
					TreeNode item = col[0];
					col.RemoveAt(0);
					treeNodeCollection.Add(item);
				}
			}
			treeNodeCollection.SetViewStateDirty();
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0000F27C File Offset: 0x0000E27C
		private TreeNodeCollection GetNodeCollection(object obj)
		{
			if (obj is TreeView)
			{
				return ((TreeView)obj).Nodes;
			}
			if (obj is TreeNode)
			{
				return ((TreeNode)obj).Nodes;
			}
			throw new Exception(Util.GetStringResource("TreeInvalidObject"));
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0000F2C0 File Offset: 0x0000E2C0
		internal object GetStateVar(string att)
		{
			if (att.EndsWith("Style"))
			{
				Type typeFromHandle = typeof(TreeView);
				BindingFlags invokeAttr = BindingFlags.GetProperty;
				Binder binder = null;
				object[] args = new object[0];
				return typeFromHandle.InvokeMember(att, invokeAttr, binder, this, args);
			}
			return this.ViewState[att];
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0000F308 File Offset: 0x0000E308
		protected override void RenderContents(HtmlTextWriter output)
		{
			if (this.IsUpLevelBrowser)
			{
				foreach (object obj in this.TreeNodeTypes)
				{
					TreeNodeType treeNodeType = (TreeNodeType)obj;
					treeNodeType.Render(output, RenderPathID.UpLevelPath);
				}
			}
			foreach (object obj2 in this.Nodes)
			{
				TreeNode treeNode = (TreeNode)obj2;
				treeNode.Render(output, this.RenderPath);
			}
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0000F3D0 File Offset: 0x0000E3D0
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				object[] array = (object[])savedState;
				base.LoadViewState(array[0]);
				((IStateManager)this.DefaultStyle).LoadViewState(array[1]);
				((IStateManager)this.HoverStyle).LoadViewState(array[2]);
				((IStateManager)this.SelectedStyle).LoadViewState(array[3]);
				((IStateManager)this.TreeNodeTypes).LoadViewState(array[4]);
				((IStateManager)this.Nodes).LoadViewState(array[5]);
			}
			this._bCreated = true;
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000F440 File Offset: 0x0000E440
		protected override object SaveViewState()
		{
			object[] array = new object[]
			{
				base.SaveViewState(),
				((IStateManager)this.DefaultStyle).SaveViewState(),
				((IStateManager)this.HoverStyle).SaveViewState(),
				((IStateManager)this.SelectedStyle).SaveViewState(),
				((IStateManager)this.TreeNodeTypes).SaveViewState(),
				((IStateManager)this.Nodes).SaveViewState()
			};
			foreach (object obj in array)
			{
				if (obj != null)
				{
					return array;
				}
			}
			return null;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0000F4C8 File Offset: 0x0000E4C8
		protected override void TrackViewState()
		{
			base.TrackViewState();
			((IStateManager)this.Nodes).TrackViewState();
			((IStateManager)this.TreeNodeTypes).TrackViewState();
			((IStateManager)this.DefaultStyle).TrackViewState();
			((IStateManager)this.HoverStyle).TrackViewState();
			((IStateManager)this.SelectedStyle).TrackViewState();
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600033D RID: 829 RVA: 0x0000F514 File Offset: 0x0000E514
		// (set) Token: 0x0600033E RID: 830 RVA: 0x0000F528 File Offset: 0x0000E528
		[Browsable(false)]
		public override Color ForeColor
		{
			get
			{
				return base.ForeColor;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600033F RID: 831 RVA: 0x0000F53C File Offset: 0x0000E53C
		[Browsable(false)]
		public override FontInfo Font
		{
			get
			{
				return base.Font;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000340 RID: 832 RVA: 0x0000F550 File Offset: 0x0000E550
		// (set) Token: 0x06000341 RID: 833 RVA: 0x0000F564 File Offset: 0x0000E564
		[Browsable(false)]
		public override string ToolTip
		{
			get
			{
				return base.ToolTip;
			}
			set
			{
				base.ToolTip = value;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000342 RID: 834 RVA: 0x0000F578 File Offset: 0x0000E578
		internal bool AlwaysCalcValues
		{
			get
			{
				return base.IsDesignMode;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000343 RID: 835 RVA: 0x0000F58C File Offset: 0x0000E58C
		internal bool IsUpLevel
		{
			get
			{
				return this.IsUpLevelBrowser;
			}
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0000F5A0 File Offset: 0x0000E5A0
		public override void DataBind()
		{
			if (this.TreeNodeTypeSrc != string.Empty)
			{
				this.ReadTreeNodeTypeXmlSrc();
			}
			if (this.TreeNodeSrc != string.Empty)
			{
				this.ReadTreeNodeXmlSrc();
				foreach (object obj in this.Nodes)
				{
					TreeNode treeNode = (TreeNode)obj;
					treeNode.OnInit();
				}
			}
		}

		// Token: 0x0400007E RID: 126
		private TreeNodeTypeCollection _TreeNodeTypes;

		// Token: 0x0400007F RID: 127
		private TreeNodeCollection _Nodes;

		// Token: 0x04000080 RID: 128
		private bool _bFocused;

		// Token: 0x04000081 RID: 129
		private int _scrollTop;

		// Token: 0x04000082 RID: 130
		private int _scrollLeft;

		// Token: 0x04000083 RID: 131
		private int _parentTop;

		// Token: 0x04000084 RID: 132
		private int _parentLeft;

		// Token: 0x04000085 RID: 133
		private CssCollection _HoverStyle;

		// Token: 0x04000086 RID: 134
		private CssCollection _DefaultStyle;

		// Token: 0x04000087 RID: 135
		private CssCollection _SelectedStyle;

		// Token: 0x04000088 RID: 136
		private bool _bCreated;

		// Token: 0x04000089 RID: 137
		internal ArrayList _eventList;
	}
}
