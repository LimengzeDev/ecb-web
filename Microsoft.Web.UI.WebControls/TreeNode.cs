using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Web.UI;
using Microsoft.Web.UI.WebControls.Design;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000037 RID: 55
	[ControlBuilder(typeof(TreeNodeControlBuilder))]
	[ParseChildren(false)]
	[ToolboxItem(false)]
	public class TreeNode : TreeBase, IParserAccessor
	{
		// Token: 0x06000371 RID: 881 RVA: 0x0000FEF0 File Offset: 0x0000EEF0
		void IParserAccessor.AddParsedSubObject(object obj)
		{
			if (obj is TreeNode)
			{
				this._Nodes.Add((TreeNode)obj);
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000372 RID: 882 RVA: 0x0000FF18 File Offset: 0x0000EF18
		internal string InheritedType
		{
			get
			{
				if (this._strInheritedType == null || (this.ParentTreeView != null && this.ParentTreeView.AlwaysCalcValues))
				{
					if (this.Parent is TreeNode)
					{
						TreeNode treeNode = (TreeNode)this.Parent;
						if (treeNode.ChildType != string.Empty)
						{
							this._strInheritedType = treeNode.ChildType;
						}
						else
						{
							TreeNodeType nodeTypeObject = treeNode.NodeTypeObject;
							if (nodeTypeObject != null && nodeTypeObject.ChildType != string.Empty)
							{
								this._strInheritedType = nodeTypeObject.ChildType;
							}
							else
							{
								this._strInheritedType = treeNode.InheritedType;
							}
						}
					}
					else
					{
						this._strInheritedType = ((TreeView)this.Parent).ChildType;
					}
				}
				return this._strInheritedType;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000373 RID: 883 RVA: 0x0000FFD8 File Offset: 0x0000EFD8
		private TreeNodeType NodeTypeObject
		{
			get
			{
				if (this._NodeTypeIndex == -1)
				{
					string text;
					if (this.Type != string.Empty)
					{
						text = this.Type;
					}
					else
					{
						if (!(this.InheritedType != string.Empty))
						{
							return null;
						}
						text = this.InheritedType;
					}
					text = text.ToLower();
					int num = 0;
					int count = this.ParentTreeView.TreeNodeTypes.Count;
					while (num < count && this._NodeTypeIndex == -1)
					{
						if (this.ParentTreeView.TreeNodeTypes[num].Type.ToLower() == text)
						{
							this._NodeTypeIndex = num;
						}
						num++;
					}
					if (this._NodeTypeIndex == -1)
					{
						return null;
					}
				}
				return this.ParentTreeView.TreeNodeTypes[this._NodeTypeIndex];
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000374 RID: 884 RVA: 0x000100A4 File Offset: 0x0000F0A4
		// (set) Token: 0x06000375 RID: 885 RVA: 0x000100E4 File Offset: 0x0000F0E4
		[ResDescription("TreeExpandable")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[Category("Behavior")]
		[DefaultValue(ExpandableValue.Auto)]
		public ExpandableValue Expandable
		{
			get
			{
				object obj = base.ViewState["Expandable"];
				if (obj != null)
				{
					return (ExpandableValue)obj;
				}
				if (!(this.TreeNodeSrc == string.Empty))
				{
					return ExpandableValue.CheckOnce;
				}
				return ExpandableValue.Auto;
			}
			set
			{
				base.ViewState["Expandable"] = value;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00010108 File Offset: 0x0000F108
		// (set) Token: 0x06000377 RID: 887 RVA: 0x00010134 File Offset: 0x0000F134
		private bool CheckedExpandable
		{
			get
			{
				object obj = base.ViewState["CheckedExpandable"];
				return obj != null && (bool)obj;
			}
			set
			{
				base.ViewState["CheckedExpandable"] = value;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000378 RID: 888 RVA: 0x00010158 File Offset: 0x0000F158
		// (set) Token: 0x06000379 RID: 889 RVA: 0x00010188 File Offset: 0x0000F188
		[DefaultValue("")]
		[Editor(typeof(NodeTypeEditor), typeof(UITypeEditor))]
		[Category("Data")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("TreeType")]
		public string Type
		{
			get
			{
				object obj = base.ViewState["Type"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["Type"] = value;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600037A RID: 890 RVA: 0x000101A8 File Offset: 0x0000F1A8
		// (set) Token: 0x0600037B RID: 891 RVA: 0x000101D8 File Offset: 0x0000F1D8
		[ResDescription("ItemText")]
		[Category("Appearance")]
		[DefaultValue("")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600037C RID: 892 RVA: 0x000101F8 File Offset: 0x0000F1F8
		// (set) Token: 0x0600037D RID: 893 RVA: 0x00010228 File Offset: 0x0000F228
		[PersistenceMode(PersistenceMode.Attribute)]
		[Category("Behavior")]
		[ResDescription("TreeNavigateUrl")]
		[DefaultValue("")]
		public string NavigateUrl
		{
			get
			{
				object obj = base.ViewState["NavigateUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["NavigateUrl"] = value;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600037E RID: 894 RVA: 0x00010248 File Offset: 0x0000F248
		// (set) Token: 0x0600037F RID: 895 RVA: 0x00010288 File Offset: 0x0000F288
		[DefaultValue(false)]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("TreeExpanded")]
		[Category("Appearance")]
		public bool Expanded
		{
			get
			{
				object obj = base.ViewState["Expanded"];
				if (obj == null)
				{
					return this.ParentTreeView.ExpandLevel > this.Level;
				}
				return (bool)obj;
			}
			set
			{
				base.ViewState["Expanded"] = value;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000380 RID: 896 RVA: 0x000102AC File Offset: 0x0000F2AC
		internal bool IsVisible
		{
			get
			{
				TreeNode treeNode = this;
				while (treeNode.Parent is TreeNode)
				{
					treeNode = (TreeNode)treeNode.Parent;
					if (!treeNode.Expanded)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000381 RID: 897 RVA: 0x000102E4 File Offset: 0x0000F2E4
		// (set) Token: 0x06000382 RID: 898 RVA: 0x00010310 File Offset: 0x0000F310
		[Category("Appearance")]
		[DefaultValue(false)]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("TreeChecked")]
		public bool Checked
		{
			get
			{
				object obj = base.ViewState["Checked"];
				return obj != null && (bool)obj;
			}
			set
			{
				base.ViewState["Checked"] = value;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000383 RID: 899 RVA: 0x00010334 File Offset: 0x0000F334
		// (set) Token: 0x06000384 RID: 900 RVA: 0x00010364 File Offset: 0x0000F364
		[Category("Data")]
		[DefaultValue("")]
		[ResDescription("NodeData")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public string NodeData
		{
			get
			{
				object obj = base.ViewState["NodeData"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				base.ViewState["NodeData"] = value;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000385 RID: 901 RVA: 0x00010384 File Offset: 0x0000F384
		// (set) Token: 0x06000386 RID: 902 RVA: 0x000103B0 File Offset: 0x0000F3B0
		internal bool Selected
		{
			get
			{
				object obj = base.ViewState["Selected"];
				return obj != null && (bool)obj;
			}
			set
			{
				base.ViewState["Selected"] = value;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000387 RID: 903 RVA: 0x000103D4 File Offset: 0x0000F3D4
		// (set) Token: 0x06000388 RID: 904 RVA: 0x00010404 File Offset: 0x0000F404
		[PersistenceMode(PersistenceMode.Attribute)]
		[Category("Data")]
		[ResDescription("TreeNodeSrc")]
		[DefaultValue("")]
		public string TreeNodeSrc
		{
			get
			{
				object obj = base.ViewState["TreeNodeSrc"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["TreeNodeSrc"] = value;
				this._bBound = false;
				this.CheckedExpandable = false;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000389 RID: 905 RVA: 0x00010430 File Offset: 0x0000F430
		// (set) Token: 0x0600038A RID: 906 RVA: 0x00010460 File Offset: 0x0000F460
		[Category("Data")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("TreeNodeXsltSrc")]
		[DefaultValue("")]
		public string TreeNodeXsltSrc
		{
			get
			{
				object obj = base.ViewState["TreeNodeXsltSrc"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["TreeNodeXsltSrc"] = value;
				this._bBound = false;
				this.CheckedExpandable = false;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600038B RID: 907 RVA: 0x0001048C File Offset: 0x0000F48C
		// (set) Token: 0x0600038C RID: 908 RVA: 0x000104D8 File Offset: 0x0000F4D8
		protected internal TreeView ParentTreeView
		{
			get
			{
				if (this._treeview == null)
				{
					TreeNode treeNode = this;
					while (treeNode.Parent is TreeNode)
					{
						treeNode = (TreeNode)treeNode.Parent;
					}
					this._treeview = (TreeView)treeNode.Parent;
				}
				return this._treeview;
			}
			set
			{
				this._treeview = value;
				foreach (object obj in this.Nodes)
				{
					TreeNode treeNode = (TreeNode)obj;
					treeNode.ParentTreeView = value;
				}
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600038D RID: 909 RVA: 0x00010544 File Offset: 0x0000F544
		protected int Level
		{
			get
			{
				if (this._level == -1)
				{
					object parent = this.Parent;
					while (parent is TreeNode)
					{
						parent = ((TreeNode)parent).Parent;
						this._level++;
					}
					return ++this._level;
				}
				return this._level;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600038E RID: 910 RVA: 0x000105A0 File Offset: 0x0000F5A0
		internal int SibIndex
		{
			get
			{
				if (this.Parent == null)
				{
					return -1;
				}
				if (this.Parent is TreeNode)
				{
					return ((TreeNode)this.Parent).Nodes.IndexOf(this);
				}
				return ((TreeView)this.Parent).Nodes.IndexOf(this);
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600038F RID: 911 RVA: 0x000105F4 File Offset: 0x0000F5F4
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		[Category("Data")]
		[MergableProperty(false)]
		[Browsable(false)]
		[ResDescription("TreeNodes")]
		public virtual TreeNodeCollection Nodes
		{
			get
			{
				return this._Nodes;
			}
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00010608 File Offset: 0x0000F608
		public TreeNode()
		{
			this._level = -1;
			this._treeview = null;
			this._strInheritedType = null;
			this._NodeTypeIndex = -1;
			this._bBound = false;
			this._Nodes = new TreeNodeCollection(this);
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0001064C File Offset: 0x0000F64C
		protected virtual bool OnSelectedIndexChange(EventArgs e)
		{
			return true;
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0001065C File Offset: 0x0000F65C
		protected virtual bool OnExpand(EventArgs e)
		{
			if (!this.Expanded && this.CanExpand())
			{
				this.Expanded = true;
				object obj = this.FindNodeAttribute("Expandable");
				if (obj == null)
				{
					obj = this.Expandable;
				}
				if ((ExpandableValue)obj == ExpandableValue.CheckOnce)
				{
					this.CheckedExpandable = true;
				}
				if (!this._bBound)
				{
					this.ReadXmlSrc();
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000393 RID: 915 RVA: 0x000106C0 File Offset: 0x0000F6C0
		protected virtual bool OnCollapse(EventArgs e)
		{
			if (this.Expanded)
			{
				this.Expanded = false;
				if (!this.ParentTreeView.IsUpLevel)
				{
					string nodeIndex = this.GetNodeIndex();
					string selectedNodeIndex = this.ParentTreeView.SelectedNodeIndex;
					if (selectedNodeIndex.StartsWith(nodeIndex) && selectedNodeIndex != nodeIndex)
					{
						TreeViewSelectEventArgs treeViewSelectEventArgs = new TreeViewSelectEventArgs(selectedNodeIndex, nodeIndex);
						this.ParentTreeView.DoSelectedIndexChange(treeViewSelectEventArgs);
						this.ParentTreeView._eventList.Add("s");
						this.ParentTreeView._eventList.Add(treeViewSelectEventArgs);
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00010750 File Offset: 0x0000F750
		protected virtual bool OnCheck(EventArgs e)
		{
			this.Checked = !this.Checked;
			return true;
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00010770 File Offset: 0x0000F770
		internal void OnInit()
		{
			if (this.Expanded)
			{
				this.Databind();
			}
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0001078C File Offset: 0x0000F78C
		private bool ProcessEvent(string eventArg)
		{
			int num = eventArg.IndexOf(',');
			if (num < 0)
			{
				num = eventArg.Length;
			}
			string text = eventArg.Substring(0, num);
			EventArgs e = new EventArgs();
			if (text.Equals("onexpand"))
			{
				return this.OnExpand(e);
			}
			if (text.Equals("oncollapse"))
			{
				return this.OnCollapse(e);
			}
			if (text.Equals("onselectedindexchange"))
			{
				return this.OnSelectedIndexChange(e);
			}
			return text.Equals("oncheck") && this.OnCheck(e);
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00010814 File Offset: 0x0000F814
		internal virtual void LowerPostBackEvent(string eventArg)
		{
			this.ProcessEvent(eventArg);
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0001082C File Offset: 0x0000F82C
		protected internal override void SetViewStateDirty()
		{
			base.SetViewStateDirty();
			this.Nodes.SetViewStateDirty();
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0001084C File Offset: 0x0000F84C
		public override object Clone()
		{
			TreeNode treeNode = (TreeNode)base.Clone();
			treeNode._strInheritedType = this._strInheritedType;
			treeNode._NodeTypeIndex = -1;
			treeNode._Nodes = (TreeNodeCollection)this._Nodes.Clone();
			treeNode._Nodes.Parent = treeNode;
			if (treeNode._Nodes.Count > 0)
			{
				foreach (object obj in treeNode._Nodes)
				{
					TreeNode treeNode2 = (TreeNode)obj;
					treeNode2._Parent = treeNode;
				}
			}
			return treeNode;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00010904 File Offset: 0x0000F904
		protected override void RenderUpLevelPath(HtmlTextWriter output)
		{
			if (this.Type != string.Empty)
			{
				output.AddAttribute("Type", this.Type);
			}
			if (this.Expandable == ExpandableValue.CheckOnce)
			{
				output.AddAttribute("Expandable", "checkOnce");
			}
			else if (this.Expandable == ExpandableValue.Always)
			{
				output.AddAttribute("Expandable", "always");
			}
			if (this.CheckedExpandable)
			{
				output.AddAttribute("checkedExpandable", "true");
			}
			object obj = base.ViewState["Expanded"];
			if (this.Expanded || (obj != null && !(bool)obj))
			{
				output.AddAttribute("Expanded", this.Expanded.ToString());
			}
			if (this.Selected)
			{
				output.AddAttribute("Selected", "true");
			}
			if (this.NavigateUrl != string.Empty)
			{
				output.AddAttribute("NavigateUrl", this.NavigateUrl);
			}
			if (this.Checked)
			{
				output.AddAttribute("Checked", "true");
			}
			if (this.NodeData != string.Empty)
			{
				output.AddAttribute("NodeData", this.NodeData);
			}
			this.AddAttributesToRender(output);
			output.RenderBeginTag("tvns:treenode");
			if (this.Text != string.Empty)
			{
				output.Write(this.Text);
			}
			base.RenderUpLevelPath(output);
			foreach (object obj2 in this.Nodes)
			{
				TreeNode treeNode = (TreeNode)obj2;
				treeNode.Render(output, RenderPathID.UpLevelPath);
			}
			output.RenderEndTag();
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00010ACC File Offset: 0x0000FACC
		protected TreeNode GetPreviousSibling()
		{
			TreeNodeCollection nodes;
			if (this.Parent is TreeNode)
			{
				nodes = ((TreeNode)this.Parent).Nodes;
			}
			else
			{
				nodes = ((TreeView)this.Parent).Nodes;
			}
			int num = nodes.IndexOf(this) - 1;
			if (num >= 0)
			{
				return nodes[num];
			}
			return null;
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00010B24 File Offset: 0x0000FB24
		public string GetNodeIndex()
		{
			string text = "";
			object obj = this;
			while (obj is TreeNode)
			{
				if (((TreeNode)obj).SibIndex == -1)
				{
					return string.Empty;
				}
				if (text.Length == 0)
				{
					text = ((TreeNode)obj).SibIndex.ToString();
				}
				else
				{
					text = ((TreeNode)obj).SibIndex.ToString() + "." + text;
				}
				obj = ((TreeNode)obj).Parent;
			}
			return text;
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00010BA4 File Offset: 0x0000FBA4
		protected char CalcJunction()
		{
			if (this.Parent is TreeView && this.GetPreviousSibling() == null)
			{
				string text = this.GetNodeIndex();
				int num = text.LastIndexOf('.');
				int num2 = Convert.ToInt32(text.Substring(num + 1)) + 1;
				text = text.Substring(0, num + 1) + num2.ToString();
				if (this.ParentTreeView.GetNodeFromIndex(text) != null)
				{
					return 'F';
				}
				return 'R';
			}
			else
			{
				TreeNodeCollection nodes;
				if (this.Parent is TreeView)
				{
					nodes = ((TreeView)this.Parent).Nodes;
				}
				else
				{
					nodes = ((TreeNode)this.Parent).Nodes;
				}
				int num3 = nodes.IndexOf(this) + 1;
				if (num3 < nodes.Count)
				{
					return 'T';
				}
				return 'L';
			}
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00010C60 File Offset: 0x0000FC60
		protected override void RenderDesignerPath(HtmlTextWriter output)
		{
			this.RenderDownLevelPath(output);
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00010C74 File Offset: 0x0000FC74
		protected override void RenderDownLevelPath(HtmlTextWriter output)
		{
			string text = "";
			char c = this.CalcJunction();
			output.Write("<TR><TD valign='middle'>");
			output.Write("&nbsp;");
			object parent = this.Parent;
			if (this.ParentTreeView.ShowLines)
			{
				int num = 0;
				string text2 = string.Empty;
				while (parent is TreeNode)
				{
					TreeNode treeNode = (TreeNode)parent;
					TreeNodeCollection nodeCollection = this.GetNodeCollection(treeNode.Parent);
					int num2 = nodeCollection.IndexOf(treeNode) + 1;
					if (num2 < nodeCollection.Count)
					{
						if (num > 0)
						{
							text2 = string.Concat(new object[]
							{
								"<IMG align='top' border='0' width='",
								num * this.ParentTreeView.Indent,
								"px' height='1px' SRC='",
								this.ParentTreeView.SystemImagesPath,
								"white.gif'>",
								text2
							});
							num = 0;
						}
						text2 = "<IMG align='top' border='0' SRC='" + this.ParentTreeView.SystemImagesPath + "I.gif'>" + text2;
					}
					else
					{
						num++;
					}
					parent = treeNode.Parent;
				}
				if (num > 0)
				{
					text2 = string.Concat(new object[]
					{
						"<IMG align='top' border='0' width='",
						num * this.ParentTreeView.Indent,
						"px' height='1px' SRC='",
						this.ParentTreeView.SystemImagesPath,
						"white.gif'>",
						text2
					});
				}
				output.Write(text2);
			}
			else if (c != 'R' && c != 'F')
			{
				int num3 = 0;
				while (parent is TreeNode && ((TreeNode)parent).Parent != null)
				{
					num3 += this.ParentTreeView.Indent;
					parent = ((TreeNode)parent).Parent;
				}
				output.Write(string.Concat(new object[]
				{
					"<IMG align='top' border='0' SRC='",
					this.ParentTreeView.SystemImagesPath,
					"white.gif' WIDTH=",
					num3,
					" HEIGHT=1>"
				}));
			}
			bool flag = false;
			object obj = this.FindNodeAttribute("Expandable");
			if (obj == null)
			{
				obj = this.Expandable;
			}
			if (this.Nodes.Count > 0 || (ExpandableValue)obj == ExpandableValue.Always || ((ExpandableValue)obj == ExpandableValue.CheckOnce && !this.CheckedExpandable))
			{
				flag = true;
			}
			string text3;
			if (this.ParentTreeView.ShowLines || this.ParentTreeView.ShowPlus)
			{
				if (this.ParentTreeView.ShowLines)
				{
					char c2 = c;
					if (c2 != 'F')
					{
						if (c2 != 'L')
						{
							switch (c2)
							{
							case 'R':
								text = "R";
								break;
							case 'T':
								text = "T";
								break;
							}
						}
						else
						{
							text = "L";
						}
					}
					else
					{
						text = "F";
					}
				}
				else
				{
					text = "";
				}
				text = "'" + this.ParentTreeView.SystemImagesPath + text;
				if (flag && this.ParentTreeView.ShowPlus)
				{
					if (this.Expanded)
					{
						text += "minus.gif'>";
					}
					else
					{
						text += "plus.gif'>";
					}
					if (this.ParentTreeView.Page != null)
					{
						text3 = "javascript:" + this.ParentTreeView.Page.GetPostBackEventReference(this.ParentTreeView, (this.Expanded ? "oncollapse," : "onexpand,") + this.GetNodeIndex());
					}
					else
					{
						text3 = string.Empty;
					}
					output.AddAttribute(HtmlTextWriterAttribute.Href, text3);
					output.RenderBeginTag(HtmlTextWriterTag.A);
				}
				else if (this.ParentTreeView.ShowLines)
				{
					text += ".gif'>";
				}
				else
				{
					text = "'" + this.ParentTreeView.SystemImagesPath + "white.gif'>";
				}
				output.Write("<IMG align='top' border='0' class='icon' SRC=" + text);
				if (flag && this.ParentTreeView.ShowPlus)
				{
					output.RenderEndTag();
				}
			}
			obj = this.FindNodeAttribute("CheckBox");
			if (obj != null && (bool)obj)
			{
				string postBackEventReference = this.ParentTreeView.Page.GetPostBackEventReference(this.ParentTreeView, "oncheck," + this.GetNodeIndex());
				output.Write(string.Concat(new string[]
				{
					"<INPUT style='display:inline' align=middle type=checkbox ",
					this.Checked ? " checked " : " ",
					"onclick=\"",
					postBackEventReference,
					"\" />"
				}));
			}
			obj = this.FindNodeAttribute("NavigateUrl");
			if (obj != null && (!this.ParentTreeView.SelectExpands || !flag || this.Expanded))
			{
				text3 = (string)obj;
				obj = this.FindNodeAttribute("Target");
				if (obj != null)
				{
					output.AddAttribute(HtmlTextWriterAttribute.Target, (string)obj);
				}
			}
			else if (this.ParentTreeView.Page != null)
			{
				if (!this.Selected)
				{
					text3 = "javascript:" + this.ParentTreeView.Page.GetPostBackEventReference(this.ParentTreeView, "onselectedindexchange," + this.ParentTreeView.SelectedNodeIndex + "," + this.GetNodeIndex());
					if (flag && this.ParentTreeView.SelectExpands)
					{
						text3 = string.Concat(new string[]
						{
							text3.Substring(0, text3.Length - 2),
							";",
							this.Expanded ? "oncollapse," : "onexpand,",
							this.GetNodeIndex(),
							"')"
						});
					}
				}
				else if (flag && this.ParentTreeView.SelectExpands)
				{
					text3 = "javascript:" + this.ParentTreeView.Page.GetPostBackEventReference(this.ParentTreeView, (this.Expanded ? "oncollapse," : "onexpand,") + this.GetNodeIndex());
				}
				else
				{
					text3 = string.Empty;
				}
			}
			else
			{
				text3 = string.Empty;
			}
			if (text3 != string.Empty)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Href, text3);
				output.RenderBeginTag(HtmlTextWriterTag.A);
			}
			obj = null;
			if (this.Selected)
			{
				obj = this.FindNodeAttribute("SelectedImageUrl");
			}
			if (obj == null)
			{
				if (flag && this.Expanded)
				{
					obj = this.FindNodeAttribute("ExpandedImageUrl");
				}
				if (obj == null)
				{
					obj = this.FindNodeAttribute("ImageUrl");
				}
			}
			if (obj != null)
			{
				output.Write("<IMG align='top' border='0' class='icon' SRC='" + (string)obj + "'>");
			}
			CssCollection cssCollection = new CssCollection("display:inline; font-size:10pt; font-face:Times; color: black; text-decoration:none; cursor: hand; overflow:hidden;");
			object obj2 = this.FindNodeAttribute("DefaultStyle");
			if (obj2 != null)
			{
				cssCollection.Merge((CssCollection)obj2, true);
			}
			if (this.Selected)
			{
				CssCollection cssCollection2 = new CssCollection("color: #00FFFF; background-color: #08246B;");
				obj2 = this.FindNodeAttribute("SelectedStyle");
				if (obj2 != null)
				{
					cssCollection2.Merge((CssCollection)obj2, true);
				}
				cssCollection.Merge(cssCollection2, true);
			}
			cssCollection.AddAttributesToRender(output);
			cssCollection.RenderBeginFontTag(output);
			cssCollection.RenderBeginModalTags(output);
			if (this.Text != null && this.Text != string.Empty)
			{
				output.Write("&nbsp;" + this.Text);
			}
			cssCollection.RenderEndModalTags(output);
			cssCollection.RenderEndFontTag(output);
			if (text3 != string.Empty)
			{
				output.RenderEndTag();
			}
			output.Write("</TD></TR>\n");
			if (this.Expanded)
			{
				foreach (object obj3 in this.Nodes)
				{
					TreeNode treeNode2 = (TreeNode)obj3;
					treeNode2.Render(output, RenderPathID.DownLevelPath);
				}
			}
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00011458 File Offset: 0x00010458
		protected object GetNodeTypeAttribute(string att)
		{
			if (this.NodeTypeObject != null)
			{
				return this.NodeTypeObject.GetStateVar(att);
			}
			return null;
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0001147C File Offset: 0x0001047C
		public object FindNodeAttribute(string strAtt)
		{
			object obj = base.GetStateVar(strAtt);
			if (obj != null && (!(obj is CssCollection) || !(((CssCollection)obj).CssText == string.Empty)))
			{
				return obj;
			}
			obj = this.GetNodeTypeAttribute(strAtt);
			if (obj != null && (!(obj is CssCollection) || !(((CssCollection)obj).CssText == string.Empty)))
			{
				return obj;
			}
			return this.ParentTreeView.GetStateVar(strAtt);
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x000114F0 File Offset: 0x000104F0
		private bool CanExpand()
		{
			object obj = this.FindNodeAttribute("Expandable");
			if (obj == null)
			{
				obj = this.Expandable;
			}
			return (ExpandableValue)obj == ExpandableValue.Always || ((ExpandableValue)obj == ExpandableValue.CheckOnce && !this.CheckedExpandable) || this.Nodes.Count > 0;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00011548 File Offset: 0x00010548
		internal void ReadXmlSrc()
		{
			if (this.TreeNodeSrc != string.Empty)
			{
				TreeView treeView = this.ParentTreeView.ReadXmlSrc(this.TreeNodeSrc, this.TreeNodeXsltSrc, "TREENODES");
				if (treeView != null)
				{
					TreeNodeCollection nodes = treeView.Nodes;
					this.ParentTreeView.CopyXmlNodesIntoTree(nodes, this);
				}
				this._bBound = true;
			}
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x000115A4 File Offset: 0x000105A4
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

		// Token: 0x060003A5 RID: 933 RVA: 0x000115E8 File Offset: 0x000105E8
		protected override void TrackViewState()
		{
			base.TrackViewState();
			((IStateManager)this.Nodes).TrackViewState();
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00011608 File Offset: 0x00010608
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				object[] array = (object[])savedState;
				base.LoadViewState(array[0]);
				((IStateManager)this.Nodes).LoadViewState(array[1]);
			}
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00011638 File Offset: 0x00010638
		protected override object SaveViewState()
		{
			object[] array = new object[]
			{
				base.SaveViewState(),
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

		// Token: 0x060003A8 RID: 936 RVA: 0x00011688 File Offset: 0x00010688
		public void Remove()
		{
			TreeNodeCollection siblingNodeCollection = this.GetSiblingNodeCollection();
			if (siblingNodeCollection != null)
			{
				siblingNodeCollection.Remove(this);
			}
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x000116A8 File Offset: 0x000106A8
		public TreeNodeCollection GetSiblingNodeCollection()
		{
			if (this.Parent is TreeView || this.Parent is TreeNode)
			{
				return this.GetNodeCollection(this.Parent);
			}
			return null;
		}

		// Token: 0x060003AA RID: 938 RVA: 0x000116E0 File Offset: 0x000106E0
		public void Databind()
		{
			if (this.TreeNodeSrc != string.Empty)
			{
				this.ReadXmlSrc();
				foreach (object obj in this.Nodes)
				{
					TreeNode treeNode = (TreeNode)obj;
					treeNode.OnInit();
				}
			}
		}

		// Token: 0x04000092 RID: 146
		private int _level;

		// Token: 0x04000093 RID: 147
		private TreeView _treeview;

		// Token: 0x04000094 RID: 148
		private string _strInheritedType;

		// Token: 0x04000095 RID: 149
		private int _NodeTypeIndex;

		// Token: 0x04000096 RID: 150
		internal TreeNodeCollection _Nodes;

		// Token: 0x04000097 RID: 151
		private bool _bBound;
	}
}
